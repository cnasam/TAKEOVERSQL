//using LoanTest.ModelClass;

namespace GOLDLOAN.ModelClass.GetTakeoverLoanApproval
{
    public class TakeoverApprovalRequest:Request
    {
        public  TakeoverApprovalRequest()     
        {

             Requesttype = "TakeoverApproval";

        }
        public TakeoverApprovalApi Data { get => (TakeoverApprovalApi)base.Data; set => base.Data= (TakeoverApprovalApi)value; }

    }   
}
