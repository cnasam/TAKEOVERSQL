using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.Uploadtakeoverdocument;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.Gettakeoverdocument
{
    public class GettakeoverdocumentApi : BaseApi
    {
        public GettakeoverdocumentData Data { get; set; }
        ResponseData response = new ResponseData();

        public ResponseData takeoverdocument(DbContext[] db)
        {
            return miniotakeoverdocument(db);
        }

        public ResponseData miniotakeoverdocument(DbContext[] db)
        {
            try
            {
                ModelContext Glmodelcontext = (ModelContext)db[0];

                if (Data.flag == 1)  //Request list
                {
                    var takeoverupload = Glmodelcontext.TakeoverUploads.Where(x => x.LoanNumber == Data.customerid && x.StatusId == 1)
                                  .Select(x => new
                                  {
                                      Path = x.Path,
                                      documentname = x.DocumentName,
                                      bucketname = x.BucketName,
                                      tradt=x.RequestDate
                                  }).OrderByDescending(x=>x.tradt).FirstOrDefault();

                    if (takeoverupload == null)
                    {
                        Console.WriteLine("There is no data for this customer ID");
                        response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(new { status = "There is no data for this customer ID" });
                        response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return response;
                    }

                    Console.WriteLine("Success");
                    response.responseCode = 200;
                    var Jsonstrings = JsonSerializer.Serialize(takeoverupload);
                    response.data = JsonSerializer.Deserialize<dynamic>(Jsonstrings);
                    return response;
                }

                if (Data.flag == 2)  //Recommend list
                {
                    var takeoverupload = Glmodelcontext.TakeoverUploads.Where(x => x.LoanNumber == Data.customerid && x.StatusId == 2)
                                  .Select(x => new
                                  {
                                      Path = x.Path,
                                      documentname = x.DocumentName,
                                      bucketname = x.BucketName,
                                      tradt = x.RequestDate
                                  }).OrderByDescending(x => x.tradt).FirstOrDefault();

                    if (takeoverupload == null)
                    {
                        Console.WriteLine("There is no data for this customer ID");
                        response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(new { status = "There is no data for this customer ID" });
                        response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return response;
                    }

                    Console.WriteLine("Success");
                    response.responseCode = 200;
                    var Jsonstrings = JsonSerializer.Serialize(takeoverupload);
                    response.data = JsonSerializer.Deserialize<dynamic>(Jsonstrings);
                    return response;
                }

                Console.WriteLine("Success");
                response.responseCode = 404;
                var Jsonstring2 = JsonSerializer.Serialize(new { status="Wrong flag"});
                response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                return response;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { status = "Something went wrong" });
                response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return response;

            }
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = takeoverdocument(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<GettakeoverdocumentData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
