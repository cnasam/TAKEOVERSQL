namespace GOLDLOAN.ModelClass.PostTakeOverLoanRejectApproval
{
    public class TakeoverRejectApprovalData : BaseData
    {
        public int Flag { get; set; }
        public string LoanNumber { get; set; }
        public decimal IMPSAmount { get; set; }

        public string Reason { get; set; }
    }
}
