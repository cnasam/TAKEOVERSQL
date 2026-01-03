namespace GOLDLOAN.ModelClass.Uploadtakeoverdocument
{
    public class UploadtakeoverRequest : Request
    {
        public UploadtakeoverRequest()
        {
            Requesttype = "UploadTakeoverRequest";
        }

        public UploadtakeoverApi Data { get=>(UploadtakeoverApi)base.Data; set=>base.Data=(UploadtakeoverApi)value; }
    }
}
