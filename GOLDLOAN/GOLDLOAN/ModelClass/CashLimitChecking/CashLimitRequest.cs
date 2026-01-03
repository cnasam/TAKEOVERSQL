
namespace GOLDLOAN.ModelClass.CashLimitChecking
{
    public class CashLimitRequest : Request
    {
        public CashLimitRequest()
        {
            Requesttype = "CashCheckingRequest";
        }
        public CashLimitApi Data { get => (CashLimitApi)base.Data; set => base.Data = (CashLimitApi)value; }

    }
}
