namespace GOLDLOAN.ModelClass.Gettakeoverdocument
{
    public class GettakeoverdocumentRequest : Request
    {
        public GettakeoverdocumentRequest()
        {
            Requesttype = "Gettakeoverdocument";
        }

        public GettakeoverdocumentApi Data { get=>(GettakeoverdocumentApi)base.Data; set=>base.Data=(GettakeoverdocumentApi)value; }
    }
}
