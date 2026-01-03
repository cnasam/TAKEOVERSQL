
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using GOLDLOAN.ModelClass.DateFormat;
using GOLDLOAN.GLModel;

namespace GOLDLOAN.ModelClass.GetTakeOverLoanRecomand
{
    public class GetRecommendApi : BaseApi
    {
        private GetRecommendData _data;
        public GetRecommendData Data { get; set; }
         ResponseData _responseData = new ResponseData();

        public ResponseData loanrecomand(DbContext[] db)
        {
            return Takeover(db);
        }
        public ResponseData Takeover(DbContext[] db)
        {
            try
            {
                Console.WriteLine("Get takeOver loan recommend page details");
                ModelContext Glcontext = (ModelContext)db[0];
                var goldloan = (from take in Glcontext.TakeoverloanMsts
                                join over in Glcontext.Customers on take.CustId equals over.CustId
                                join master in Glcontext.BranchMasters on take.BranchId equals master.BranchId
                                join confirmation in Glcontext.TakeoverConfirmationDtls on take.LoanNo equals confirmation.Loanno
                                join takeoverdtl in Glcontext.TakeoverloanDtls on take.LoanNo equals takeoverdtl.LoanNo
                                where take.RecomendDt == null && take.StatusId == 1 && take.BranchId == Data.BranchId && take.TraDt.Date == DateFunctions.sysdatewithouttime(Glcontext).Date

                                select new
                                {
                                    loanno = take.LoanNo,
                                    custid = take.CustId,
                                    customername = RemoveSpecialCharacter.removeSpecialCharname(take.CustName == null ? "NIL" : take.CustName),
                                    bankname = RemoveSpecialCharacter.removeSpecialCharname(take.BankName == null ? "NIL" : take.BankName),
                                    ifsccode = take.IfscCode,
                                    tradate = take.TraDt,
                                    request = DateFunctions.trimIP(take.RequestId == null ? "NIL" : take.RequestId),
                                    RequestEmployee = Glcontext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(take.RequestId)).Select(x => x.EmpName).SingleOrDefault(),
                                    beneficiaryaccount = take.BenenficiaryAccount,
                                    beneficiaryname = RemoveSpecialCharacter.removeSpecialCharname(take.BeneficiaryName == null ? "NIL" : take.BeneficiaryName),
                                    takeoveramount = take.TakeoverAmt,

                                    fatherhus = RemoveSpecialCharacter.removeSpecialCharname(over.FatHus == null ? "NIL" : over.FatHus),
                                    housename = RemoveSpecialCharacter.removeSpecialCharname(over.HouseName == null ? "NIL" : over.HouseName),
                                    locality = RemoveSpecialCharacter.removeSpecialCharname(over.Locality == null ? "NIL" : over.Locality),

                                    branchmaster = RemoveSpecialCharacter.removeSpecialCharname(master.BranchName == null ? "NIL" : master.BranchName),

                                    bankAmout = confirmation.Transfer,
                                    cash = confirmation.Cash,
                                    banktransfer = takeoverdtl.BankName,
                                    bankaddress = takeoverdtl.BankAddress

                                }).ToList();
                












                Console.WriteLine("Successfully Recommended");
                _responseData.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(goldloan);
                _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _responseData;
            }
            catch (Exception ex)
            {
                var message = new { status = "Something went wrong"  };
                Console.WriteLine(ex.Message);
                _responseData.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(message);
                _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _responseData;
            }
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = loanrecomand(db);
            return Response;    
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<GetRecommendData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }




}



