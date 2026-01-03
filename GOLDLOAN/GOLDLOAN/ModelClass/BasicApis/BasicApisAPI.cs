
using GOLDLOAN.GLModel;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.BasicApis
{
    public class BasicApisAPI:BaseApi 
    {
        public BasicApisData Data { get; set; }
        ResponseData responseData = new ResponseData();


        public ResponseData Get(DbContext[] db)
        {
            return basicApiFunction(db);
        }

        public ResponseData basicApiFunction(DbContext[] db)
        {
            try
            {
                ModelContext GlModelContext =(ModelContext) db[0];

                if (Data.Flag == 1) // Get ModeOfTransfer
                {

                    Console.WriteLine("ModeOfTransfer");
                    var modeOfTransfer = GlModelContext.ModeOfTransfers.Select(x=>x.TransferMode).ToList();

                    Console.WriteLine("Success");
                    responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(modeOfTransfer);
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;

                }

                 if (Data.Flag == 2) // ModeOfTransport
                {
                    Console.WriteLine("Mode Of Transport");

                    var modeOfTransport = GlModelContext.ModeOfTransposts.Select(x=>x.Transpost).ToList();

                    Console.WriteLine("Success");
                    responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(modeOfTransport);
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;
                }

                 if (Data.Flag == 3) // Select the vehicle
                {
                    Console.WriteLine("Select your vehicle");

                    var vehicleMode = GlModelContext.VehicleNames.Select(x=>x.SelectVehicle).ToList();
                    Console.WriteLine("Success");
                    responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(vehicleMode);
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;
                }

                 if (Data.Flag == 4) // Loan Amount Transfer Bank Name
                {
                    Console.WriteLine("Loan Amount Transfer Bank Name");

                    var bankDetails = GlModelContext.NeftBankMsts.Where(x => x.IfscCode == Data.IfscCode).Select(x => new
                    {
                        BankName = x.Bankname,
                        ifsccode = x.IfscCode,
                        branch = x.Branch,
                        centre = x.Centre,
                        district = x.District,
                        state = x.State,
                        abbr = x.Abbr,
                    }).SingleOrDefault();
                    if(bankDetails == null)
                    {
                        Console.WriteLine("Invalid IFSC");
                        responseData.responseCode = 200;
                        var JsonStrings1 = JsonSerializer.Serialize(new { status = "Invalid IFSC" });
                        responseData.data = JsonSerializer.Deserialize<dynamic>(JsonStrings1);
                        return responseData;


                    }

                    Console.WriteLine("Success");
                    responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(bankDetails);
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;
                }


                Console.WriteLine("wrong flag");
                responseData.responseCode = 400;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Wrong Flag"});
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return responseData;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: Basic Api Class");

                Console.WriteLine(ex.Message);
                responseData.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(new { status = "Something went wrong"});
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return responseData;
            }
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = basicApiFunction(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<BasicApisData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
