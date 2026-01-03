using GOLDLOAN.GLModel;

namespace GOLDLOAN.ModelClass.PostLoanReversal
{
    public class LoanReversalFunction
    {
        public static int getVoucherId(ModelContext db, int branchid, int firmid)
        {
            var voucherId = db.TransidDetails.Where(x => x.FirmId == firmid && x.BranchId == branchid).SingleOrDefault();
            voucherId.VouchId = voucherId.VouchId + 1;
            db.SaveChanges();
            return(int) voucherId.VouchId;
        }
    }
}
