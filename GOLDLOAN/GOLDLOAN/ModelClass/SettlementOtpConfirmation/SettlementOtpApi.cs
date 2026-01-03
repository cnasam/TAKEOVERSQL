using GOLDLOAN.GLModel;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace GOLDLOAN.ModelClass.SettlementOtpConfirmation
{
    public class SettlementOtpApi : BaseApi
    {
        public SettlementOtpData Data { get; set; }
        ResponseData _responseData = new ResponseData();
        public ResponseData SettlementOtp(DbContext[] db)
        {
            return settlement(db);


        }
        public ResponseData settlement(DbContext[] db)
        {
            try
            {

                Console.WriteLine("");
                ModelContext GlContext = (ModelContext)db[0];

                


              
                var data = (from status in GlContext.PledgeStatuses
                            join master in GlContext.PledgeMasters on status.PledgeNo equals master.PledgeNo
                            where master.FirmId == 2 && master.BranchId == _cache.BranchId && status.StatusId == 0 && status.InventoryId != null && status.InventoryId.Length == 16 && status.InventoryId == Data.inventoryId  && GlContext.GlSettlementDetails.Any(detail=>detail.PledgeNo==status.PledgeNo)
                            select new
                            {
                                //pledge_no = status.PledgeNo
                                
                            }).Count();

                if (data > 0)
                {

                    //var pledgeno = (from pstatus in GlContext.PledgeStatuses
                    //                join pmaster in GlContext.PledgeMasters on pstatus.PledgeNo equals pmaster.PledgeNo                                    
                    //                where pmaster.FirmId == 2 && pmaster.BranchId == _cache.BranchId && pstatus.StatusId == 0 && pstatus.InventoryId != null && pstatus.InventoryId == Data.inventoryId && pstatus.InventoryId.Length == 16 && GlContext.GlSettlementDetails.Any(detail=>detail.PledgeNo==pstatus.PledgeNo)
                    //                select new
                    //                {
                    //                    pledge_no = pstatus.PledgeNo

                    //                }).Max();




                    
                    var maxPledgeNo = (from status in GlContext.PledgeStatuses
                                      join master in GlContext.PledgeMasters on status.PledgeNo equals master.PledgeNo
                                      where master.FirmId == 2 && master.BranchId == _cache.BranchId && status.StatusId == 0
                                      && status.InventoryId != null && status.InventoryId.Length == 16
                                      && GlContext.GlSettlementDetails.Any(a => a.PledgeNo == status.PledgeNo)
                                      select status.PledgeNo
                                      ).Max();


                    var smscode = GlContext.SettlementSmsDtls.Where(x => x.PledgeNo == maxPledgeNo).Select(x=>x.Code).Max();
                    var cnt = GlContext.TblStlmntOtpConfirms.Where(x => x.InventoryNo == Data.inventoryId).Count();

                    if (cnt == 0)
                    {
                        var tblstlmntotpconfirm = new TblStlmntOtpConfirm
                        {
                            BranchId = _cache.BranchId,
                            InventoryNo = Data.inventoryId,
                            PledgeNo = maxPledgeNo,
                            TraDt = DateFormat.DateFunctions.sysdatewithtime(GlContext),
                            StatusOtp = Data.stsOtp,
                            RemarksOtp = Data.remarksOtp,
                            StatusPhoto = Data.stsPhoto,
                            RemarksPhoto = Data.remarksPhoto,
                            UserId = _cache.UserId,
                            Sms = Convert.ToInt32( smscode),



                        };
                        GlContext.TblStlmntOtpConfirms.Add(tblstlmntotpconfirm);
                        GlContext.SaveChanges();
                        Console.WriteLine("Requested Successfully");




                    }
                    else
                    {

                        Console.WriteLine("Already Requested");
                        var status = "Already Requested";
                        _responseData.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(status);
                        _responseData.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _responseData;

                    }



                }
                else 
                {
                
                     Console.WriteLine("No data found");
                    var message = "No data found";
                    _responseData.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(message);
                    _responseData.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _responseData;
                
                }

                


                Console.WriteLine("Successfully Requested");
                var Msg = "Successfully Requested";
                _responseData.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(Msg);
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
            ResponseData Response = SettlementOtp(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<SettlementOtpData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }






    }
}
