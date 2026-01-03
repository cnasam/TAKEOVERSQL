using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.DateFormat;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.AmountChecking
{
    public class AmountcheckingApi : BaseApi
    {
        public AmoutcheckingData Data { get; set; }
        ResponseData responseData = new ResponseData();

        public ResponseData GetAmount(DbContext[] db)
        {
            return Amountapi(db);
        }

        public ResponseData Amountapi(DbContext[] db)
        {
            try
            {
                //9,99,000//
                ModelContext Glmodelcontext = (ModelContext)db[0];

                var sysDate = DateFunctions.sysdatewithouttime(Glmodelcontext);
                DateTime datevalue = (Convert.ToDateTime(sysDate.ToString()));

                string day = "01";
                string month = datevalue.Month.ToString();
                string year = datevalue.Year.ToString();
               // string finalDate = day + '-' + month + '-' + year; //when code running

                string finalDate = month + '/' + day + '/' + year; //when publish live
                var firstdayofmonth = DateTime.Parse(finalDate);

                var totalamount = Glmodelcontext.GeneralParameters.Where(x => x.FirmId == 2 && x.ParmtrId == /*205*/262 && x.ModuleId == 7)
                                              .Select(x => x.ParmtrValue).SingleOrDefault();
                Console.WriteLine("after total month");


                var Loannumbers = Glmodelcontext.ViewRefidCustCashes.Where(x => x.CustId == Data.customerId).Select(x => x.LoanNo).ToList();
                //var totaltransactionamount = Glmodelcontext.TransactionAlls.Where(x => Loannumbers.Contains(x.RefId) && x.TraDt.Value.Date >= Convert.ToDateTime(firstdayofmonth).Date && x.TraDt.Value.Date <= sysDate.Date && x.AccountNo == 33000).Select(x => x.Amount).Sum();

                var totaltransactionamount = Glmodelcontext.CashTransactionAlls.Where(x => Loannumbers.Contains(x.RefId) && x.TraDt.Value.Date >= Convert.ToDateTime(firstdayofmonth).Date && x.TraDt.Value.Date <= sysDate.Date && x.AccountNo == 33000 && !(x.Descr.StartsWith("WRONG") || x.Descr.StartsWith("REV"))).Select(x => x.Amount).Sum();




                /*  var totaltransactionamount = (from transaction in Glmodelcontext.TransactionAlls
                                                join customerloan in Glmodelcontext.ViewRefidCustCashes
                                                on transaction.RefId equals customerloan.LoanNo
                                                where transaction.FirmId == 2
                                                && transaction.TraDt == DateTime.Parse(finalDate)
                                                && transaction.AccountNo == 33000
                                                select transaction.Amount
                                                                ).Sum();*/


                Console.WriteLine($"transaction amounts = {totalamount}: :{totaltransactionamount}");
                responseData.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(new { loanamount = totalamount, transactionamount = totaltransactionamount });
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return responseData;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                responseData.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(new { status = "Something went wrong" });
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return responseData;
            }
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = GetAmount(db);
            return Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<AmoutcheckingData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
