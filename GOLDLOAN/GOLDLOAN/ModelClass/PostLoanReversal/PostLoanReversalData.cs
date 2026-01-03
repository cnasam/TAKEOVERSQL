namespace GOLDLOAN.ModelClass.PostLoanReversal
{
    public class PostLoanReversalData : BaseData
    {
        public string Loannumber { get; set; }
        public decimal totalloanamount { get; set; }
        public decimal balanceamount { get; set; }
        public decimal loanincash { get; set; }
        public decimal loaninimps { get; set; }
        public string returnreason { get; set; }
    }
}
