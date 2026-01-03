using System;
using System.Collections.Generic;

namespace GOLDLOAN.GLModel;

public partial class TakeoverUpload
{
    public string ReferanceId { get; set; } = null!;

    public string? LoanNumber { get; set; }

    public string? BucketName { get; set; }

    public string? Path { get; set; }

    public int? EnterUser { get; set; }

    public int? RecommendUser { get; set; }

    public int? ApproveUser { get; set; }

    public string? DocumentName { get; set; }

    public int? StatusId { get; set; }

    public short? BranchId { get; set; }

    public DateTime? RequestDate { get; set; }

    public DateTime? RecommendDate { get; set; }

    public DateTime? ApproveRate { get; set; }
}
