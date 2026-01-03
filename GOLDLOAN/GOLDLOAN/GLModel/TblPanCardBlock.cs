namespace GOLDLOAN.GLModel
{
    public partial class TblPanCardBlock
    {
        public short BranchId { get; set; }

        public string CustId { get; set; } = null!;

        public string? CustName { get; set; }

        public int? OutstndingAmt { get; set; }

        public decimal? DepAmount { get; set; }

        public DateTime? RequestedDt { get; set; }

        public string? RequestedBy { get; set; }

        public DateTime? ApprovedDt { get; set; }

        public string? ApprovedBy { get; set; }

        public DateTime? RejectedDt { get; set; }

        public string? RejectedBy { get; set; }

        public short Status { get; set; }

        public int? ModuleId { get; set; }

        public string? Remark { get; set; }
    }
}