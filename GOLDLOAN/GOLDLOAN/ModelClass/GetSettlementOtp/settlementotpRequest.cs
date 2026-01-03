

namespace GOLDLOAN.ModelClass.GetSettlementOtp
{
    public class settlementotpRequest:Request
    {
        public settlementotpRequest() 
        {
            Requesttype = "Settlementotp";
        
        
        }
        public settlementOtpApi Data { get => (settlementOtpApi)base.Data; set => base.Data = (settlementOtpApi)value; }
    }
}
