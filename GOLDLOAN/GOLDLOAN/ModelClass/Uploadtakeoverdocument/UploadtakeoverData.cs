namespace GOLDLOAN.ModelClass.Uploadtakeoverdocument
{
    public class UploadtakeoverData : BaseData 
    {
        public string loannumber { get; set; }
        public string bucketname { get; set; }
        public string path { get; set; }
        public string documentname { get; set; }

        public decimal amount { get; set; }

    }
}
