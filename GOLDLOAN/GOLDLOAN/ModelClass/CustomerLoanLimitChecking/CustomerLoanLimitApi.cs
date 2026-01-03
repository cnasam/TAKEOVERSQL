using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.AmountChecking;
using GOLDLOAN.ModelClass.DateFormat;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.CustomerLoanLimitChecking
{
    public class CustomerLoanLimitApi : BaseApi
    {
        public CustomerLoanLimitData Data { get; set; }

        ResponseData _response = new ResponseData();

        public ResponseData CustomerLoan(DbContext[] db)
        {
            return CustomerLoanLimit(db);
        }
        public ResponseData CustomerLoanLimit(DbContext[] db)
        {
            try
            {
                ModelContext glcontext = (ModelContext)db[0];
                var liststatus = new List<int> { 1, 2 };
                var customerrequest = glcontext.TakeoverloanMsts.Where(x => x.BranchId == _cache.BranchId && x.CustId == Data.custid && x.TraDt.Date == DateFunctions.sysdatewithouttime(glcontext) && liststatus.Contains((int)x.StatusId)).Count();

                if (customerrequest != 0)
                {
                    Console.WriteLine("Loan is already taken");
                    _response.responseCode = 404;
                    var JsonStrings = JsonSerializer.Serialize(new { status = "Loan Is Already Taken" });
                    _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                    return _response;
                }
                else 
                {
                    var pledge189count = glcontext.PledgeMs189s.Where(x => x.CustId == Data.custid && x.Fdate.Date <= DateFunctions.sysdatewithouttime(glcontext) && x.Tdate.Value.Date >= DateFunctions.sysdatewithouttime(glcontext)).Count();
                    if (pledge189count == 1)
                    {
                        Console.WriteLine("This customer id is under scrutiny");
                        _response.responseCode = 404;
                        var JsonStrings = JsonSerializer.Serialize(new {  status = "This customer id is under scrutiny" });
                        _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                        return _response;
                    }

                }




                //else
                //{

                //    _response.responseCode = 200;
                //    var JsonStrings = JsonSerializer.Serialize(new { status = "Success" });
                //    _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                //    return _response;
                //}


                Console.WriteLine("Success");
                _response.responseCode = 200;
                var JsonString1 = JsonSerializer.Serialize(new {  status = "Success" });
                _response.data = JsonSerializer.Deserialize<dynamic>(JsonString1);
                return _response;



            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _response.responseCode = 400;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Something went wrong" });
                _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return _response;
            }

        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = CustomerLoan(db);
            return Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<CustomerLoanLimitData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}

