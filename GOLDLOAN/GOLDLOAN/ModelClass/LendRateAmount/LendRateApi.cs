using GOLDLOAN.GLModel;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using GOLDLOAN.ModelClass.DateFormat;
using GOLDLOAN.ModelClass.PostTakeOverLoanRequest;
namespace GOLDLOAN.ModelClass.LendRateAmount
{
    public class LendRateApi : BaseApi
    {
        public LendRateData Data { get; set; }
        ResponseData responseData = new ResponseData();

        public ResponseData LendRateChecking(DbContext[] db)
        {
            return LendRate(db);
        }
        public ResponseData LendRate(DbContext[] db)
        {
            try
            {
                ModelContext glcontext = (ModelContext)db[0];
                //var lendrate1 = glcontext.PledgeSchemes.Where(x => /*x.FromDt.Value.Date >=*/ DateFunctions.sysdatewithouttime(glcontext)>= x.FromDt.Value.Date && DateFunctions.sysdatewithouttime(glcontext) <=x.ToDt.Value.Date&& x.BranchId>0 && x.SchemeNm!="LD").Select(x => x.LndRate).Max();
                var lendrate = (from lend in glcontext.PledgeSchemes
                                where /*lend.BranchId > 0 && lend.SchemeNm != "LD"*/ 
                                DateFunctions.sysdatewithouttime(glcontext)>= lend.FromDt.Value.Date && DateFunctions.sysdatewithouttime(glcontext) <= lend.ToDt.Value.Date
                                select lend.LndRate).Max();
                var amount = Convert.ToDecimal(String.Format("{0:0.##}", lendrate * Data.GoldWeight));
                Console.WriteLine("Success");
                responseData.responseCode = 200;
                var JsonStrings = JsonSerializer.Serialize(new { Goldamount= amount });
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return responseData;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                responseData.responseCode = 400;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Something went wrong" });
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return responseData;
            }
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = LendRateChecking(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<LendRateData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }


    }
}
