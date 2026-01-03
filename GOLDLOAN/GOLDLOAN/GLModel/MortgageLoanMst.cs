namespace GOLDLOAN.GLModel
{
    public partial class MortgageLoanMst
    {
        public int FirmId { get; set; }
        public int BranchId { get; set; }
        public int ModuleId { get; set; }
        public long? ProposalId { get; set; }
        public string LoanId { get; set; } = null!;
        public DateTime? LoanEnteron { get; set; }
        public DateTime? LoanDt { get; set; }
        public int? LoanBy { get; set; }
        public long? LoanValue { get; set; }
        public int Installments { get; set; }
        public decimal? Interest { get; set; }
        public decimal? Service { get; set; }
        public decimal? OdInterest { get; set; }
        public long? EmiAmt { get; set; }
        public long? TotalPayable { get; set; }
        public long? TotalInterest { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public int? LastUpdBy { get; set; }
        public DateTime? UpdOn { get; set; }
        public int Status { get; set; }
        public DateTime ClsDt { get; set; }
        public decimal? LoanPer { get; set; }
        public int ProcessId { get; set; }
        public DateTime? FirstEmiDt { get; set; }
        public string? InventoryId { get; set; }
        public DateTime? Disbursedate { get; set; }
        public string? InventoryName { get; set; }
        public decimal? ProductAcc { get; set; }
        public long? LoanValuePre { get; set; }
        public long? TotalPayablePre { get; set; }
        public long? TotalInterestPre { get; set; }
        public decimal? PaymodeType { get; set; }
        public DateTime? LoanDtSecond { get; set; }
        public decimal? ProductSub { get; set; }
    }

}
