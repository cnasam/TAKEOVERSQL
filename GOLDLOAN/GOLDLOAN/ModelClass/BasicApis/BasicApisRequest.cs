namespace GOLDLOAN.ModelClass.BasicApis
{
    public class BasicApisRequest : Request
    {
        public BasicApisRequest()
        {
            Requesttype = "BasicAPIRequest";
        }

        public BasicApisAPI Data { get => (BasicApisAPI)base.Data; set=>base.Data = (BasicApisAPI)value; }
    }
}
