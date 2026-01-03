namespace GOLDLOAN.ModelClass.CustomerLoanLimitChecking
{
    public class CustomerLoanLimitRequest:Request
    {
        public CustomerLoanLimitRequest()
        {
            Requesttype = "CustomerLoanLimitChecking";
        }

        public CustomerLoanLimitApi Data { get=>(CustomerLoanLimitApi)base.Data; set=>base.Data=(CustomerLoanLimitApi)value; }
    }
}
