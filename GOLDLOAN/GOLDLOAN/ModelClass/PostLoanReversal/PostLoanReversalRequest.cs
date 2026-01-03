namespace GOLDLOAN.ModelClass.PostLoanReversal
{
    public class PostLoanReversalRequest : Request
    {
        public PostLoanReversalRequest()
        {
            Requesttype = "LoanReversal";
        }

        public PostLoanReversalApi Data { get => (PostLoanReversalApi)base.Data; set=>base.Data=(PostLoanReversalApi)value; }
    }
}
