
namespace GOLDLOAN.ModelClass.PostTakeOverLoanRequest
{
    public class TakeoverLoanRequestData:BaseData
    {
        public string custid { get; set; }
        public int branchid { get; set; }
        public decimal takeoveramount { get; set; }
        public int firmid { get; set; }
        public string Banknm { get; set; }
        public decimal totalwt { get; set; }

        public decimal loanamt { get; set; }
        public decimal amtour { get; set; }

        public decimal distance { get; set; }
        public int transport { get; set; }
        public string userid { get; set; }
        public string Bankdtl { get; set; }
        public string BankAddress { get; set; }
        public int Kyc { get; set; }
        public int Circular { get; set; }
        public decimal Cash { get; set; }
        public decimal Transfer { get; set; }
        public string Ifsccode { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryAccountNo { get; set; }
        public string BankName { get; set; }
        public string Custname { get; set; }




        public string Transporttype{ get; set; }
        public string vehiclenumber { get; set; }
        public string drivername { get; set; }
        public int emp1 { get; set; }
        public int emp2 { get; set; }
        public string ipaddress { get; set; }
        public string Chequeno { get; set; }
        //public string? Reason { get; set; }

        public string Phone { get; set; }
        public int Pin { get; set; }
        public int Countryid { get; set; }










    }
}
