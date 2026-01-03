namespace GOLDLOAN.GLModel
{
    public partial class PledgeScheme
    {
        public int? SchemeId { get; set; }

        public string? SchemeNm { get; set; }

        public DateTime? FromDt { get; set; }

        public DateTime? ToDt { get; set; }

        public int? Period { get; set; }

        public decimal? IntRate { get; set; }

        public decimal? SerRate { get; set; }

        public decimal? AppRate { get; set; }

        public decimal? LndRate { get; set; }

        public decimal? OvrDue { get; set; }

        public decimal? MaxLoan { get; set; }

        public decimal? MinLoan { get; set; }

        public decimal? MaxBal { get; set; }

        public decimal? PostChrg { get; set; }

        public decimal? AdvChrg { get; set; }

        public int? FirmId { get; set; }

        public int? BranchId { get; set; }

        public decimal? DeductLtv { get; set; }

        public decimal? UpfrontInt { get; set; }

        public string? SchemeName { get; set; }

        public int? ChangeId { get; set; }

        public decimal? AnnualIntRate { get; set; }

        public int? LtvPercent { get; set; }

        public int? MarketRate { get; set; }
    }
}
