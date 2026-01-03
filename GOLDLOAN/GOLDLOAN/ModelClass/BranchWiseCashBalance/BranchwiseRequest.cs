namespace GOLDLOAN.ModelClass.BranchWiseCashBalance
{
    public class BranchwiseRequest : Request
    {

        public BranchwiseRequest()
        {
            Requesttype = "BranchwiseRequest";
        }


        public BranchwiseApi Data { get => (BranchwiseApi)base.Data; set => base.Data = (BranchwiseApi)value; }


    }

}
