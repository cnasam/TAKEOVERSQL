namespace GOLDLOAN.ModelClass.PostTakeOverLoanRejectApproval
{
    public class TakeoverRejectApprovalRequest : Request
    {
        public TakeoverRejectApprovalRequest()
        {
            Requesttype = "TakeoverRejectApproval";
        }

        public TakeoverRejectApprovalApi Data { get=>(TakeoverRejectApprovalApi)base.Data; set=>base.Data=(TakeoverRejectApprovalApi)value; }
    }
}
