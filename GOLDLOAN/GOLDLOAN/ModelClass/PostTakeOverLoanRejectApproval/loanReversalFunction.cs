using GOLDLOAN.GLModel;

namespace GOLDLOAN.ModelClass.PostTakeOverLoanRejectApproval
{
    public class loanReversalFunction
    {

        public static int getvoucherid(int firmid, int branchid, ModelContext db)
        {

            var voucherid = db.TransidDetails.Where(x => x.FirmId == firmid && x.BranchId == branchid).SingleOrDefault();
            voucherid.VouchId = voucherid.VouchId + 1;
            db.SaveChanges();
            return (int)voucherid.VouchId;

        }
    }
}
