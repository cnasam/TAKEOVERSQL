namespace GOLDLOAN.ModelClass.AmountChecking
{
    public class AmountcheckingRequest : Request
    {
        public AmountcheckingRequest()
        {
            Requesttype = "AmountChecking";
        }

        public AmountcheckingApi Data { get=>(AmountcheckingApi)base.Data; set=>base.Data=(AmountcheckingApi)value; }
    }

}
