using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.GetModeofTransfer;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.GlLogout
{
    public class GlLogoutApi : BaseApi
    {
        public GlLoanData Data { get; set; }

        ResponseData responseData = new ResponseData();
        public ResponseData logout(DbContext[] db)
        {
            return Get(db);
        }
        public ResponseData Get(DbContext[] db)
        {
            try
            {
                Console.WriteLine($"{DateTime.Now.ToString("YYYY/MM/dd HH:mm:ss:fff")}, /LogOutApi/GoldLoan");
                _cache.LogoutStatus = true;
                responseData.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(new { status = "success" });
                responseData.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                //_Response.data = JsonSerializer.Serialize(new { status = "success" });
                return responseData;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                responseData.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { status = "something went wrong" });
                responseData.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                // _Response.data = JsonSerializer.Serialize(new { Status = "something went wrong" });
                return responseData;
            }
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
           ResponseData Response = Get(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {

            // Data.DeviceID = base._cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize(new { DeviceID = base._cache.DeviceId, Jwt = JwtToken });
            // Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {

            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }
    }
}
