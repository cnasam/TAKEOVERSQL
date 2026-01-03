using GOLDLOAN.ModelClass.GetTakeoverLoanApproval;

namespace GOLDLOAN.ModelClass.SettlementOtpConfirmation
{
    public class SettlementOtpRequestConfirm : Request
    {
        public SettlementOtpRequestConfirm()
        {

            Requesttype = "SettlementOtpConfirm";


        }
        public SettlementOtpApi Data { get => (SettlementOtpApi)base.Data; set => base.Data = (SettlementOtpApi)value; }
    }
}
