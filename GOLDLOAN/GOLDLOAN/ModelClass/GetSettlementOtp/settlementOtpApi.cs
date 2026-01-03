using GOLDLOAN.GLModel;

using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.GetSettlementOtp
{
    public class settlementOtpApi : BaseApi
    {
        public settlementOtpData Data { get; set; }
        ResponseData _responseData = new ResponseData();

        public ResponseData settlement(DbContext[] db) 
        {

           return  settlementOtp(db);   
                
        }
        public ResponseData settlementOtp(DbContext[] db)
        {
            try
            {
                Console.WriteLine("SettlementOtpStartingPoint");
                ModelContext GlContext = (ModelContext)db[0];

                var data = (from status in GlContext.PledgeStatuses
                            join master in GlContext.PledgeMasters on status.PledgeNo equals master.PledgeNo
                            where master.FirmId == _cache.FirmId && master.BranchId == _cache.BranchId && status.InventoryId != null && status.InventoryId.Length == 16 && status.StatusId == 0 && GlContext.GlSettlementDetails.Any(detail => detail.PledgeNo == status.PledgeNo) && !GlContext.TblStlmntOtpConfirms.Any(confirm => confirm.InventoryNo==status.InventoryId)
                            select new 
                            {
                            
                                inventry_no = status.InventoryId
                            
                            
                  
                            }).ToList();
               
                
                           






                Console.WriteLine("Get InventoryId Successfully");
  
                _responseData.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(data);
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
            ResponseData Response = settlement(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<settlementOtpData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }



    }
}
