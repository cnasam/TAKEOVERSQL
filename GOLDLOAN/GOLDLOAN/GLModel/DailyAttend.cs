namespace GOLDLOAN.GLModel
{

    public partial class DailyAttend
    {
        public int BranchId { get; set; }

        public int FirmId { get; set; }

        public int EmpCode { get; set; }

        public DateTime CurrDate { get; set; }

        public string? MTime { get; set; }

        public short? MBranch { get; set; }

        public string? ETime { get; set; }

        public short? EBranch { get; set; }

        public short? Category { get; set; }

        public short? StatusId { get; set; }

        public short? ShiftId { get; set; }

        public string? McTime { get; set; }

        public string? EcTime { get; set; }

        public short? GunStatus { get; set; }

        public short? PayId { get; set; }

        public string? Block { get; set; }

        public byte[]? MPhoto { get; set; }

        public byte[]? EPhoto { get; set; }

        public short? MShift { get; set; }

        public short? EShift { get; set; }
    }

}
