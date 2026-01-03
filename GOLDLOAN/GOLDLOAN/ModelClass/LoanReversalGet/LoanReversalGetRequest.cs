

namespace GOLDLOAN.ModelClass.LoanReversalGet
{
    public class LoanReversalGetRequest:Request
    {
        public LoanReversalGetRequest()
        {

            Requesttype = "LoanReversalGetRequest";
        }

        public LoanReversalGetApi Data { get => (LoanReversalGetApi)base.Data; set => base.Data = (LoanReversalGetApi)value; }


    }
}

