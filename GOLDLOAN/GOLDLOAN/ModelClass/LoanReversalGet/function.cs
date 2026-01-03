namespace GOLDLOAN.ModelClass.LoanReversalGet
{
    public class function
    {

        public static dynamic amount(long? cash, long? transfer, long? goldamount)
        {
            var cashamount = cash == null ? 0 : cash;
            var transferamount = transfer == null ? 0 : transfer;
            var goldamt = goldamount == null ? 0 : goldamount;
            var sum = cashamount + transferamount - goldamt;
            return sum;
        }

        public static dynamic diffCash(long? cash,  long? goldcash)
        {
            var cashamount = cash == null ? 0 : cash;
            var goldCash = goldcash == null ? 0 : goldcash;
            
            var diff = cashamount - goldCash;
            return diff;
        }


        public static dynamic impstransferAmount(long? impstrans, long? goldtrans)
        {
            var impstransamount = impstrans == null ? 0 : impstrans;
            var goldtransamount = goldtrans == null ? 0 : goldtrans;

            var diff = impstransamount - goldtransamount;
            return diff;
        }
    }
}
