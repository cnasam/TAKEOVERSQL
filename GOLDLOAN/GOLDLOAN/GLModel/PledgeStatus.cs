namespace GOLDLOAN.GLModel
{
    public partial class PledgeStatus
    {
        public string PledgeNo { get; set; } = null!;

        public DateTime? DueDt { get; set; }

        public DateTime? CloseDt { get; set; }

        public int? StatusId { get; set; }

        public int? AuctionId { get; set; }

        public int? ReleaseId { get; set; }

        public DateTime? TfrDt { get; set; }

        public string? LetterStatus { get; set; }

        public string? SmsCode { get; set; }

        public int? TfrFlg { get; set; }

        public int? ClassificationId { get; set; }

        public DateTime? AuctionDt { get; set; }

        public DateTime? LastUptodate { get; set; }

        public int? InterestFlag { get; set; }

        public int? FestivalOffer { get; set; }

        public string? ShelfNo { get; set; }

        public string? DClassification { get; set; }

        public decimal? TareWeight { get; set; }

        public string? StickerNo { get; set; }

        public string? InventoryId { get; set; }

        public string? InventoryidTemp { get; set; }
    }
}
