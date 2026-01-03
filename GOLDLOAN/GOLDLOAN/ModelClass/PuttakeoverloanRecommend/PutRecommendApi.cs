
using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.DateFormat;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.PuttakeoverloanRecommend
{
    public class PutRecommendApi : BaseApi
    {
        private PutRecommendData _data;
        public PutRecommendData Data { get; set; }
        ResponseData _responseData = new ResponseData();


        public ResponseData putrecommend(DbContext[] db)
        {
            return statusupdate(db);
        }

        
        public ResponseData statusupdate(DbContext[] db)
        {
            try
            {
                Console.WriteLine("enter into takeoverloan statusupdate Api");
                ModelContext Glcontext = (ModelContext) db[0];
                var recommendstatus = Glcontext.TakeoverloanMsts.Where(x => x.LoanNo == Data.Loanno && x.StatusId == 1).SingleOrDefault();
                var takeoverminio = Glcontext.TakeoverUploads.Where(x => x.LoanNumber == recommendstatus.CustId && x.StatusId == 1).OrderByDescending(x=>x.RequestDate).FirstOrDefault();
                if (recommendstatus!= null)
                {
                    if(Data.flag==1)
                    {


                        recommendstatus.StatusId = 2;
                        takeoverminio.StatusId = 2;
                        recommendstatus.RecomendId = _cache.UserId;
                        recommendstatus.RecomendDt = DateFunctions.sysdatewithtime(Glcontext);


                    }
                    else if(Data.flag==2)
                    {
                        recommendstatus.StatusId = 9;
                        if (takeoverminio != null) 
                        {
                            takeoverminio.StatusId = 9;
                        }
                       
                        recommendstatus.ReturnReason = Data.reason;
                        recommendstatus.RecomendId = _cache.UserId;
                        recommendstatus.RecomendDt = DateFunctions.sysdatewithtime(Glcontext);

                    }


                    Glcontext.SaveChanges();
                }
                else
                {
                    Console.WriteLine(" recommendstatus doesn't update");
                    _responseData.responseCode = 404;
                    var JsonString1 = JsonSerializer.Serialize(" Can't Recommend, because data is not available");
                    _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString1);
                    return _responseData;
                }



                Console.WriteLine(" status successfully updated");
                _responseData.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(new{status=Data.flag== 1 ? "Recommended successfully":"Rejected successfully" });
                _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _responseData;
            }
            catch (Exception ex)
            {
                var message = new { status = "Something went wrong" };
                Console.WriteLine(ex.Message);
                _responseData.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(message);
                _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _responseData;
            }
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = putrecommend(db);
            return Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PutRecommendData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {

            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;

        }

    }
}
