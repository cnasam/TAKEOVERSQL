using GOLDLOAN.ModelClass.PostTakeOverLoanRejectApproval;

namespace GOLDLOAN.ModelClass.LendRateAmount
{
    public class LendRateRequest : Request
    {
        public LendRateRequest()
        {
            Requesttype = "LendRateRequest";
        }
        public LendRateApi Data { get => (LendRateApi)base.Data; set => base.Data = (LendRateApi)value; }

    }
}
