using System;
using System.Collections.Generic;

namespace GOLDLOAN.GLModel
{
    public partial class SubsidaryMaster
    {
        public int FirmId { get; set; }
        public int BranchId { get; set; }
        public int ParentAcc { get; set; }
        public int AccountNo { get; set; }
        public string? AccountName { get; set; }
        public decimal? Balance { get; set; }
        public string? Type { get; set; }
        public int StatusId { get; set; }
        public int? SubId { get; set; }
    }
}
