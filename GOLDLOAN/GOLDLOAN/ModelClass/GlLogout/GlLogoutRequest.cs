namespace GOLDLOAN.ModelClass.GlLogout
{
    public class GlLogoutRequest :  Request
    {
        public GlLogoutRequest()
        {
            Requesttype = "GlLogoutRequest";
        }

        public GlLogoutApi Data { get=>(GlLogoutApi)base.Data; set=>base.Data = (GlLogoutApi)value; }
    }
}
