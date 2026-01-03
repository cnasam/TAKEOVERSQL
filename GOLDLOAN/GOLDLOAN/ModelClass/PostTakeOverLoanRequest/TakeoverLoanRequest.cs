

namespace GOLDLOAN.ModelClass.PostTakeOverLoanRequest
{
    public class TakeoverLoanRequest:Request

    {
     public TakeoverLoanRequest() {

            Requesttype = "TakeoverLoanRequest";
     }

        public TakeoverLoanRequestApi Data { get => (TakeoverLoanRequestApi)base.Data; set => base.Data = (TakeoverLoanRequestApi)value; }


    }
}
