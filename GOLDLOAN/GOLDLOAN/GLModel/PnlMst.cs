namespace GOLDLOAN.GLModel
{
    public partial class PnlMst
    {
        public int FirmId { get; set; }
        public int BranchId { get; set; }
        public string? CustId { get; set; }
        public string PnlNo { get; set; } = null!;
        public string? CustName { get; set; }
        public int StatusId { get; set; }
        public decimal? Rate { get; set; }
        public DateTime? DueDt { get; set; }
        public DateTime? ClsDt { get; set; }
        public DateTime? LoanDt { get; set; }
        public decimal? LoanAmt { get; set; }
        public int ModuleId { get; set; }
        public decimal? Legal { get; set; }
    }

}
