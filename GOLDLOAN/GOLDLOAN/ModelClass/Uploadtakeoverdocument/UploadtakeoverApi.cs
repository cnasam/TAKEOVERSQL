using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.DateFormat;
using GOLDLOAN.ModelClass.PostTakeOverLoanRequest;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace GOLDLOAN.ModelClass.Uploadtakeoverdocument
{
    public class UploadtakeoverApi : BaseApi
    {
        public UploadtakeoverData Data { get; set; }
        ResponseData _response=new ResponseData();

        public ResponseData takeoverupload(DbContext[] db)
        {
            return uploadtominio(db);
        }

        public ResponseData uploadtominio(DbContext[] db)
        {

            try
            {
                ModelContext Glmodelcontext = (ModelContext)db[0];
               // var details = Glmodelcontext.TakeoverloanMsts.Where(x => x.LoanNo == Data.loannumber).Select(x => x.StatusId).FirstOrDefault();

                var uploadtominio = new TakeoverUpload
                {
                    ReferanceId = LoanNo.UpdateReference(Glmodelcontext).ToString(),
                    LoanNumber = Data.loannumber,
                    BucketName = Data.bucketname,
                    Path = Data.path,
                    EnterUser = Convert.ToInt32( _cache.UserId),
                    DocumentName = Data.documentname,
                    StatusId =Data.amount>0 ? 2 : 1,// Request
                    BranchId = (short)_cache.BranchId,
                    RequestDate = DateFormat.DateFunctions.sysdatewithtime(Glmodelcontext),
                };

                Glmodelcontext.TakeoverUploads.Add(uploadtominio);
                Glmodelcontext.SaveChanges();

                Console.WriteLine("Uploaded Successfully");
                _response.responseCode = 200;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Success" });
                _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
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
            ResponseData Response = takeoverupload(db);
            return Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<UploadtakeoverData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
