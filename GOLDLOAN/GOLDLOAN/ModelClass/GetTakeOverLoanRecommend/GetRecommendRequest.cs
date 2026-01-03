using GOLDLOAN.ModelClass.GetModeofTransfer;

namespace GOLDLOAN.ModelClass.GetTakeOverLoanRecomand
{
    public class GetRecommendRequest:Request
    {
        public GetRecommendRequest()
        {
            Requesttype = "recommend";
        }
        public  GetRecommendApi  Data{ get => (GetRecommendApi)base.Data; set => base.Data = (GetRecommendApi) value;
    }

}
}
