using System;
using System.Collections.Generic;

namespace GOLDLOAN.GLModel
{
    public partial class BranchMaster
    {
        public int BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? BranchAbbr { get; set; }
        public string? BranchAddr { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public int? Pincode { get; set; }
        public short? FirmId { get; set; }
        public byte? RegionId { get; set; }
        public int? DistrictId { get; set; }
        public short? StateId { get; set; }
        public DateTime? TraDt { get; set; }
        public string? UptoDate { get; set; }
        public byte? StatusId { get; set; }
        public DateTime? InaugurationDt { get; set; }
        public byte? LocalBody { get; set; }
        public string? BranchAdd1 { get; set; }
        public string? BranchAdd2 { get; set; }
        public string? BranchAdd3 { get; set; }
        public string? BranchAdd4 { get; set; }
        public string? BranchAdd5 { get; set; }
        public int? BranchNo { get; set; }
        public byte? IntWaiverApprd { get; set; }
        public string? BranchCode { get; set; }
    }
}
