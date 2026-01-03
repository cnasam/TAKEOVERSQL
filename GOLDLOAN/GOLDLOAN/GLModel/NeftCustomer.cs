using System;
using System.Collections.Generic;

namespace GOLDLOAN.GLModel
{
    public partial class NeftCustomer
    {
        public int? BranchId { get; set; }
        public int? FirmId { get; set; }
        public string? CustId { get; set; }
        public string? CustName { get; set; }
        public string? IfscCode { get; set; }
        public string? BeneficiaryBranch { get; set; }
        public string? BeneficiaryAccount { get; set; }
        public int? AccType { get; set; }
        public byte[]? IdProof { get; set; }
        public string? VerifyStatus { get; set; }
        public string? UserId { get; set; }
        public string? RejectReason { get; set; }
        public long? MobileNumber { get; set; }
        public string? ReasonPhone { get; set; }
        public DateTime? TraDt { get; set; }
        public int? BankId { get; set; }
        public DateTime? ModifyDt { get; set; }
        public int? Moduleid { get; set; }
        public int? Status { get; set; }
        public string? CustRefId { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? VerifiedDt { get; set; }
        public decimal? AttachmentType { get; set; }
    }
}
