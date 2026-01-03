

namespace GOLDLOAN.GLModel;

public partial class TransactionAll
{
    public short? FirmId { get; set; }

    public short? BranchId { get; set; }

    public string? RefId { get; set; }

    public decimal? Amount { get; set; }

    public string? Type { get; set; }

    public int? AccountNo { get; set; }

    public DateTime? TraDt { get; set; }

    public string? Descr { get; set; }

    public DateTime? Tradt1 { get; set; }

    public int? TransId { get; set; }
}
