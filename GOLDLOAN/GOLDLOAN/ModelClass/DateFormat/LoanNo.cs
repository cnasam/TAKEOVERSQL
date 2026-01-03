
using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.PostTakeOverLoanRequest;
using System.Security.Cryptography.X509Certificates;

namespace GOLDLOAN.ModelClass.DateFormat
{
   

    public class LoanNo
    {
        //public CashLimit Data { get; set; }
        
        public static string LoanNumber(int firmid,int branchid, ModelContext context)
        {
           

            int module=28;

            string moduleid=module.ToString().PadLeft(2,'0');

            string firm=firmid.ToString().PadLeft(2,'0');

            string branch = branchid.ToString().PadLeft(4, '0');

            var key = context.KeyMasters.Where(x => x.FirmId == firmid && x.KeyId == 1 && x.BranchId == 0 && x.ModuleId == module).SingleOrDefault();
            int result = Convert.ToInt32(key.Value);
            if (key != null)

                result = Convert.ToInt32(key.Value = (result + 1).ToString());

            string keyvalue = result.ToString().PadLeft(8, '0');



            var tempno=firm+branch+module+keyvalue;

            return tempno;
         

        }
       public static decimal getexcesspayment(string loanNo, string custid, int  firmid, decimal curr_pay_val,decimal cash_value, ModelContext context)
       {
            

            decimal CashEnabled = 0;
            decimal cash_receival_limit = 0;
            decimal excess_by_cash = 0;
           // decimal cash_value = 0;
            var statusid = new List<int> { 9, 10 };

            CashEnabled = Convert.ToDecimal(context.GeneralParameters.Where(x => x.FirmId == 2 && x.ModuleId == 7 && x.ParmtrId == 923).Select(x => x.ParmtrValue).SingleOrDefault());
            if (CashEnabled == 1)
            {
                cash_receival_limit = Convert.ToDecimal(context.GeneralParameters.Where(x => x.FirmId == 2 && x.ModuleId == 7 && x.ParmtrId == /*921*/925).Select(x => x.ParmtrValue).SingleOrDefault());
                //cash_value =Convert.ToDecimal( context.TakeoverloanMsts.Where(x =>   x.CustId == custid && x.FirmId == firmid && x.TraDt.Date == DateFunctions.sysdatewithouttime(context).Date && x.PayMode == "CS" && x.StatusId!=9 &&x.StatusId!=10).Sum(x=>x.TakeoverAmt));

                //var cashsum = context.CashTransactions.Where(x => x.CustId == custid && x.TraDt.Value.Date == DateFunctions.sysdatewithouttime(context) && x.FirmId == firmid && x.Descr.StartsWith("WRONG") || x.Descr.StartsWith("REV"));
                //cash_value=context.CashTransactions.Where(x=>x.FirmId==firmid && x.Type=="C"&& x.CustId==custid && x.TraDt.Value.Date==DateFunctions.sysdatewithouttime(context)).Sum(x=>(decimal)x.Amount);

                 //cash_value = context.CashTransactions.Where(x => x.FirmId == firmid && x.Type == "C" && x.CustId == custid && x.TraDt.Value.Date == DateFunctions.sysdatewithouttime(context) && !(x.Descr.Contains("WRONG") || x.Descr.Contains("REV"))).Sum(x => (decimal?)x.Amount) ?? 0;

                
                if ((cash_value + curr_pay_val)> cash_receival_limit)
                {
                     excess_by_cash = (cash_value + curr_pay_val) - (cash_receival_limit);

                }
                else
                {
                    excess_by_cash = 0;
                }

            }
            return excess_by_cash;


       }

       public static int Updatekey(ModelContext context)
       {

            var keyvalue = context.KeyMasters.Where(x => x.FirmId == 2 && x.BranchId == 0 && x.ModuleId == 7 && x.KeyId == 62).SingleOrDefault();
            int result =Convert.ToInt32 (keyvalue.Value);
            if (keyvalue != null)
            {

                result = Convert.ToInt32(keyvalue.Value = (result + 1).ToString());
            }

            //var key = Convert.ToInt32(keyvalue + 1);
         
           //context.SaveChanges();
            return result;


       }



        public static int UpdateReference(ModelContext context)
        {

            var keyvalue = context.KeyMasters.Where(x => x.FirmId == 2 && x.BranchId == 0 && x.ModuleId == 7 && x.KeyId == 100).SingleOrDefault();
            int result = Convert.ToInt32(keyvalue.Value);
            if (keyvalue != null)
                result = Convert.ToInt32(keyvalue.Value = (result + 1).ToString());

            //var key = Convert.ToInt32(keyvalue + 1);

            //context.SaveChanges();
            return result;



        }



        public long MessageId(ModelContext db)
        {
            var details = db.KeyMasters.Where(x => x.KeyId == 11 && x.Description == "MESSEGE_ID").FirstOrDefault();
            long result = Convert.ToInt64(details.Value);
            if (details != null)
                result = Convert.ToInt64(details.Value = (result + 1).ToString());
            //return (long)details.Value;
            return result;
        }



    }
}
