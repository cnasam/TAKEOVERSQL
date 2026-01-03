namespace GOLDLOAN.GLModel
{
    public partial class GlSettlementDetail
    {
        public string? CustomerId { get; set; }

        public string? PledgeNo { get; set; }

        public DateTime? TraDt { get; set; }

        public decimal? SettleAmount { get; set; }

        public string? TransactionMode { get; set; }

        public int? TransId { get; set; }

        public int? BranchId { get; set; }
    }
}
