using GOLDLOAN.ModelClass.PuttakeoverloanRecommend;

namespace GOLDLOAN.ModelClass.PuttakeoverloanRecommend
{
    public class PutRecommandRequest : Request
    {
        public PutRecommandRequest()
        {
            PutRecommandRequest.Requesttype = "Putrecommend";
        }
        public PutRecommendApi Data{ get => (PutRecommendApi)base.Data; set => base.Data = (PutRecommendApi)value;}

    }
}
