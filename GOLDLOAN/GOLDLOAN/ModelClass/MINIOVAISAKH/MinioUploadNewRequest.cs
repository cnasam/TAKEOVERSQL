namespace GOLDLOAN.ModelClass.MINIOVAISAKH
{
    public class MinioUploadNewRequest : Request
    {
        public MinioUploadNewRequest()
        {
            Requesttype = "NewUploadMInio";
        }

        public MinioUploadNewApi Data { get=>(MinioUploadNewApi)base.Data; set=>base.Data=(MinioUploadNewApi)value; }
    }
}
