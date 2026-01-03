namespace GOLDLOAN.ModelClass.MINIOSAKHI
{
    public class MinioUpload06Request : Request
    {
        public MinioUpload06Request()
        {
            Requesttype = "NewMinioUpload";
        }

        public MinioUpload06Api Data { get=>(MinioUpload06Api)base.Data; set=>base.Data=(MinioUpload06Api)value; }
    }
}
