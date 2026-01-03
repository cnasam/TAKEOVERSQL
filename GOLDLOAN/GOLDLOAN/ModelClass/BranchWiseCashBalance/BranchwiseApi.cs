using Microsoft.EntityFrameworkCore;
using GOLDLOAN.GLModel;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.BranchWiseCashBalance
{
    public class BranchwiseApi : BaseApi
    {
        public BranchWiseData Data { get; set; }
        ResponseData response = new ResponseData();
        public ResponseData BranchApi(DbContext[] db)
        {
            return BranchWiseData(db);
        }

        public ResponseData BranchWiseData(DbContext[] db)
        {
            try
            {
                ModelContext modelcontext = (ModelContext)db[0];

                var balanceamount = (decimal)modelcontext.ViewCashBalanceMabens.Where(x => x.BranchId == _cache.BranchId).
                     Select(x => x.Balance).SingleOrDefault();


                
                response.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(new { status = Convert.ToString(balanceamount) });
                response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return response;




            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                response.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(new { status = "Something went wrong" });
                response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return response;
            }
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = BranchApi(db);
            return Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<BranchWiseData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }

    }
}
