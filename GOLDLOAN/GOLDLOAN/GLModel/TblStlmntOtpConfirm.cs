namespace GOLDLOAN.GLModel
{
    public partial class TblStlmntOtpConfirm
    {
        public int BranchId { get; set; }

        public string InventoryNo { get; set; } = null!;

        public string PledgeNo { get; set; } = null!;

        public DateTime? TraDt { get; set; }

        public byte StatusOtp { get; set; }

        public string? RemarksOtp { get; set; }

        public byte StatusPhoto { get; set; }

        public string? RemarksPhoto { get; set; }

        public int? Sms { get; set; }

        public string UserId { get; set; } = null!;
    }

}
