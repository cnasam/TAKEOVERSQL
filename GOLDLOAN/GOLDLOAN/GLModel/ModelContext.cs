using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Security.Cryptography;

namespace GOLDLOAN.GLModel
{
    public partial class ModelContext : DbContext
    {
        public ModelContext()
        {
        }

        public ModelContext(DbContextOptions<ModelContext> options)
            : base(options)
        {
        }

        // string connectionstring = Environment.GetEnvironmentVariable("GLCONNECTION_STRING");
        public virtual DbSet<CustomerDetail> CustomerDetails { get; set; }
        public virtual DbSet<TblPanCardBlock> TblPanCardBlocks { get; set; }
        public virtual DbSet<CusTran> CusTrans { get; set; }

        public virtual DbSet<BranchDetail> BranchDetails { get; set; } = null!;
        public virtual DbSet<BranchMaster> BranchMasters { get; set; } = null!;
        public virtual DbSet<Customer> Customers { get; set; } = null!;
        public virtual DbSet<DailyAttend> DailyAttends { get; set; }
        public virtual DbSet<EmpMaster> EmpMasters { get; set; } = null!;
        public virtual DbSet<EmployFirm> EmployFirms { get; set; } = null!;
        public virtual DbSet<TblStlmntOtpConfirm> TblStlmntOtpConfirms { get; set; }
        public virtual DbSet<GlSettlementDetail> GlSettlementDetails { get; set; }
        public virtual DbSet<SettlementSmsDtl> SettlementSmsDtls { get; set; }
        public virtual DbSet<PledgeMaster> PledgeMasters { get; set; }
        public virtual DbSet<PledgeStatus> PledgeStatuses { get; set; }
        public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; } = null!;
        public virtual DbSet<GeneralParameter> GeneralParameters { get; set; } = null!;
       // public virtual DbSet<GlSettlementDetail> GlSettlementDetails { get; set; }
        public virtual DbSet<ModeOfTransfer> ModeOfTransfers { get; set; } = null!;
        public virtual DbSet<ModeOfTranspost> ModeOfTransposts { get; set; } = null!;
        public virtual DbSet<NeftBankMst> NeftBankMsts { get; set; } = null!;
        public virtual DbSet<NeftCustomer> NeftCustomers { get; set; } = null!;
        public virtual DbSet<PledgeMs189> PledgeMs189s { get; set; } = null!;
        //public virtual DbSet<PledgeMaster> PledgeMasters { get; set; }
       // public virtual DbSet<PledgeStatus> PledgeStatuses { get; set; }
        public virtual DbSet<SubsidaryMaster> SubsidaryMasters { get; set; } = null!;
        //public virtual DbSet<SettlementSmsDtl> SettlementSmsDtls { get; set; }
        public virtual DbSet<TakeoverConfirmationDtl> TakeoverConfirmationDtls { get; set; } = null!;
       // public virtual DbSet<TblStlmntOtpConfirm> TblStlmntOtpConfirms { get; set; }
        public virtual DbSet<TakeoverloanDtl> TakeoverloanDtls { get; set; } = null!;
        public virtual DbSet<CashTransactionAll> CashTransactionAlls { get; set; } = null!;



        public virtual DbSet<TakeoverloanMst> TakeoverloanMsts { get; set; } = null!;
        public virtual DbSet<Takeoverloanquotreq> Takeoverloanquotreqs { get; set; } = null!;
        public virtual DbSet<TransactionDetail> TransactionDetails { get; set; } = null!;
        public virtual DbSet<VehicleName> VehicleNames { get; set; } = null!;
        public virtual DbSet<Dual> Duals { get; set; } = null!;
        public virtual DbSet<KeyMaster> KeyMasters { get; set; } = null!;
        public virtual DbSet<Bank> Banks { get; set; }
        public virtual DbSet<TransidDetail> TransidDetails { get; set; }
        public virtual DbSet<TakeoverUpload> TakeoverUploads { get; set; }
        public virtual DbSet<TransactionAll> TransactionAlls { get; set; }
        public virtual DbSet<ViewRefidCustCash> ViewRefidCustCashes { get; set; }
        public virtual DbSet<PledgeScheme> PledgeSchemes { get; set; }
        public virtual DbSet<CashTransaction> CashTransactions { get; set; }

        public virtual DbSet<MortgageLoanMst> MortgageLoanMsts { get; set; } = null!;
        public virtual DbSet<MortgageQuotCustomer> MortgageQuotCustomers { get; set; } = null!;
        public virtual DbSet<PnlMst> PnlMsts { get; set; } = null!;
        public virtual DbSet<ViewCashBalanceMaben> ViewCashBalanceMabens { get; set; } = null!;



        //  public virtual DbSet<TransidDetail> TransidDetails { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            var A4 = System.Configuration.ConfigurationManager.AppSettings["customer"];
            // var encryptedText = EncryptPlainTextToCipherText(A4);    
            var decryptedText = DecryptCipherTextToPlainText(A4);
            Console.WriteLine("Passed Text = " + A4);
            //    Console.WriteLine("EncryptedText = " + encryptedText);
            Console.WriteLine("@\"" + decryptedText + "\"");

            optionsBuilder.UseOracle("@\"" + decryptedText + "\"");
            optionsBuilder.UseOracle(decryptedText, options => options.UseOracleSQLCompatibility("11"));
            optionsBuilder.EnableSensitiveDataLogging();


            //optionsBuilder.UseOracle("User Id=sd;Password=pass#1234;Data Source=10.192.5.41:1521/macompdb", 


        }
        private const string SecurityKey = "ComplexKeyHere_12121";
        public string EncryptPlainTextToCipherText(string PlainText)

        {
            byte[] toEncryptedArray = UTF8Encoding.UTF8.GetBytes(PlainText);

            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));

            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

            objTripleDESCryptoService.Key = securityKeyArray;

            objTripleDESCryptoService.Mode = CipherMode.ECB;

            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;


            var objCrytpoTransform = objTripleDESCryptoService.CreateEncryptor();

            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptedArray, 0, toEncryptedArray.Length);
            objTripleDESCryptoService.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        public string DecryptCipherTextToPlainText(string CipherText)
        {
            byte[] toEncryptArray = Convert.FromBase64String(CipherText);
            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();


            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

            objTripleDESCryptoService.Key = securityKeyArray;

            objTripleDESCryptoService.Mode = CipherMode.ECB;

            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

            var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();

            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            objTripleDESCryptoService.Clear();


            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("MACTECH");






            modelBuilder.Entity<CusTran>(entity =>
            {
                entity.HasKey(x => new { x.PledgeNo, x.CBranch, x.TraDt, x.Descr, x.TransId, x.Amount, x.Type, x.AccountNo });

                entity.ToTable("CUS_TRAN");

                entity.Property(e => e.AccountNo)
                    .HasPrecision(7)
                    .HasColumnName("ACCOUNT_NO");

                entity.Property(e => e.Amount)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("AMOUNT");

                entity.Property(e => e.CBranch)
                    .HasPrecision(5)
                    .HasColumnName("C_BRANCH");

                entity.Property(e => e.ContraNo)
                    .HasPrecision(7)
                    .HasColumnName("CONTRA_NO");

                entity.Property(e => e.Descr)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("DESCR");

                entity.Property(e => e.Narration)
                    .HasMaxLength(175)
                    .IsUnicode(false)
                    .HasColumnName("NARRATION");

                entity.Property(e => e.PledgeNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PLEDGE_NO");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.TransId)
                    .HasPrecision(10)
                    .HasColumnName("TRANS_ID");

                entity.Property(e => e.TransType)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("TRANS_TYPE");

                entity.Property(e => e.Transno)
                    .HasPrecision(7)
                    .HasColumnName("TRANSNO");

                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TYPE");

                entity.Property(e => e.ValueDt)
                    .HasColumnType("DATE")
                    .HasColumnName("VALUE_DT");

                entity.Property(e => e.VouchId)
                    .HasPrecision(7)
                    .HasColumnName("VOUCH_ID");
            });


            modelBuilder.Entity<CashTransactionAll>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CASH_TRANSACTION_ALL");

                entity.Property(e => e.AccountNo)
                    .HasPrecision(6)
                    .HasColumnName("ACCOUNT_NO");

                entity.Property(e => e.Amount)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("AMOUNT");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.CashId)
                    .HasPrecision(7)
                    .HasColumnName("CASH_ID");

                entity.Property(e => e.Counter)
                    .HasColumnType("NUMBER")
                    .HasColumnName("COUNTER");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");

                entity.Property(e => e.CustName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");

                entity.Property(e => e.Descr)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("DESCR");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.RefId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REF_ID");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.TransId)
                    .HasPrecision(7)
                    .HasColumnName("TRANS_ID");

                entity.Property(e => e.TransNo)
                    .HasPrecision(8)
                    .HasColumnName("TRANS_NO");

                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TYPE")
                    .IsFixedLength();
            });

            modelBuilder.Entity<TblPanCardBlock>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("TBL_PAN_CARD_BLOCK");

                entity.Property(e => e.ApprovedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("APPROVED_BY");
                entity.Property(e => e.ApprovedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("APPROVED_DT");
                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");
                entity.Property(e => e.CustName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");
                entity.Property(e => e.DepAmount)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("DEP_AMOUNT");
                entity.Property(e => e.ModuleId)
                    .HasPrecision(10)
                    .HasColumnName("MODULE_ID");
                entity.Property(e => e.OutstndingAmt)
                    .HasPrecision(10)
                    .HasColumnName("OUTSTNDING_AMT");
                entity.Property(e => e.RejectedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("REJECTED_BY");
                entity.Property(e => e.RejectedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REJECTED_DT");
                entity.Property(e => e.Remark)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("REMARK");
                entity.Property(e => e.RequestedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("REQUESTED_BY");
                entity.Property(e => e.RequestedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REQUESTED_DT");
                entity.Property(e => e.Status)
                    .HasPrecision(5)
                    .HasColumnName("STATUS");
            });


            modelBuilder.Entity<CustomerDetail>(entity =>
            {
                entity.HasKey(e => e.CustId).HasName("P_CUSTOMER_DETAIL");

                entity.ToTable("CUSTOMER_DETAIL");

                entity.HasIndex(e => e.Pan, "IDX_CUSTOMER_DETAIL");

                entity.HasIndex(e => e.RegDate, "IX_CUSTOMER_DETAIL");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");
                entity.Property(e => e.Age)
                    .HasPrecision(3)
                    .HasColumnName("AGE");
                entity.Property(e => e.Caste)
                    .HasPrecision(2)
                    .HasColumnName("CASTE");
                entity.Property(e => e.CerExpDate)
                    .HasColumnType("DATE")
                    .HasColumnName("CER_EXP_DATE");
                entity.Property(e => e.Citizen)
                    .HasPrecision(2)
                    .HasColumnName("CITIZEN");
                entity.Property(e => e.CountryId)
                    .HasPrecision(2)
                    .HasColumnName("COUNTRY_ID");
                entity.Property(e => e.CustType)
                    .HasPrecision(2)
                    .HasColumnName("CUST_TYPE");
                entity.Property(e => e.DateOfBirth)
                    .HasColumnType("DATE")
                    .HasColumnName("DATE_OF_BIRTH");
                entity.Property(e => e.EmailId)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("EMAIL_ID");
                entity.Property(e => e.EmpCode)
                    .HasPrecision(6)
                    .HasColumnName("EMP_CODE");
                entity.Property(e => e.Gender)
                    .HasPrecision(2)
                    .HasColumnName("GENDER");
                entity.Property(e => e.GlEnhance)
                    .HasPrecision(2)
                    .HasColumnName("GL_ENHANCE");
                entity.Property(e => e.GstType)
                    //.HasColumnType("NUMBER(1)")
                    .HasColumnName("GST_TYPE");
                entity.Property(e => e.Gstin)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("GSTIN");
                entity.Property(e => e.GuardianName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("GUARDIAN_NAME");
                entity.Property(e => e.LandCerNo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("LAND_CER_NO");
                entity.Property(e => e.LandCertId)
                    .HasPrecision(3)
                    .HasColumnName("LAND_CERT_ID");
                entity.Property(e => e.LandDtls)
                    .HasPrecision(2)
                    .HasColumnName("LAND_DTLS");
                entity.Property(e => e.LoginTime)
                    .HasColumnType("DATE")
                    .HasColumnName("LOGIN_TIME");
                entity.Property(e => e.MaritalStatus)
                    .HasPrecision(2)
                    .HasColumnName("MARITAL_STATUS");
                entity.Property(e => e.MarriageDate)
                    .HasColumnType("DATE")
                    .HasColumnName("MARRIAGE_DATE");
                entity.Property(e => e.NumFchild)
                    .HasPrecision(2)
                    .HasColumnName("NUM_FCHILD");
                entity.Property(e => e.NumMchild)
                    .HasPrecision(2)
                    .HasColumnName("NUM_MCHILD");
                entity.Property(e => e.OccupationId)
                    .HasPrecision(2)
                    .HasColumnName("OCCUPATION_ID");
                entity.Property(e => e.OfficialEmailId)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("OFFICIAL_EMAIL_ID");
                entity.Property(e => e.Pan)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("PAN");
                entity.Property(e => e.PassportNo)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("PASSPORT_NO");
                entity.Property(e => e.PhotoPath)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("PHOTO_PATH");
                entity.Property(e => e.Purposeofloan)
                    .HasPrecision(2)
                    .HasColumnName("PURPOSEOFLOAN");
                entity.Property(e => e.RegDate)
                    .HasColumnType("DATE")
                    .HasColumnName("REG_DATE");
                entity.Property(e => e.Religion)
                    .HasPrecision(2)
                    .HasColumnName("RELIGION");
                entity.Property(e => e.SourceTyp)
                    .HasPrecision(2)
                    .HasColumnName("SOURCE_TYP");
                entity.Property(e => e.XplusStatus)
                    .HasDefaultValueSql("0")
                    // .HasColumnType("NUMBER(1)")
                    .HasColumnName("XPLUS_STATUS");
            });


            modelBuilder.Entity<ViewCashBalanceMaben>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEW_CASH_BALANCE_MABEN");

                entity.Property(e => e.Balance)
                    .HasColumnType("NUMBER")
                    .HasColumnName("BALANCE");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
            });


            modelBuilder.Entity<MortgageLoanMst>(entity =>
            {
                entity.HasKey(e => e.LoanId)
                    .HasName("IDX_MORTGAGE_LOAN_MST");

                entity.ToTable("MORTGAGE_LOAN_MST");

                entity.HasIndex(e => new { e.LoanId, e.InventoryId, e.Status, e.ProposalId, e.ClsDt }, "IDX_LOAN_MST1");

                entity.Property(e => e.LoanId)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("LOAN_ID");

                entity.Property(e => e.ApprovedBy)
                    .HasPrecision(6)
                    .HasColumnName("APPROVED_BY");

                entity.Property(e => e.ApprovedOn)
                    .HasColumnType("DATE")
                    .HasColumnName("APPROVED_ON");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.ClsDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CLS_DT")
                    .HasDefaultValueSql("sysdate ");

                entity.Property(e => e.Disbursedate)
                    .HasColumnType("DATE")
                    .HasColumnName("DISBURSEDATE");

                entity.Property(e => e.EmiAmt)
                    .HasPrecision(12)
                    .HasColumnName("EMI_AMT");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.FirstEmiDt)
                    .HasColumnType("DATE")
                    .HasColumnName("FIRST_EMI_DT");

                entity.Property(e => e.Installments)
                    .HasPrecision(2)
                    .HasColumnName("INSTALLMENTS");

                entity.Property(e => e.Interest)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("INTEREST");

                entity.Property(e => e.InventoryId)
                    .HasMaxLength(26)
                    .IsUnicode(false)
                    .HasColumnName("INVENTORY_ID");

                entity.Property(e => e.InventoryName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("INVENTORY_NAME");

                entity.Property(e => e.LastUpdBy)
                    .HasPrecision(6)
                    .HasColumnName("LAST_UPD_BY");

                entity.Property(e => e.LoanBy)
                    .HasPrecision(6)
                    .HasColumnName("LOAN_BY");

                entity.Property(e => e.LoanDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LOAN_DT");

                entity.Property(e => e.LoanDtSecond)
                    .HasColumnType("DATE")
                    .HasColumnName("LOAN_DT_SECOND");

                entity.Property(e => e.LoanEnteron)
                    .HasColumnType("DATE")
                    .HasColumnName("LOAN_ENTERON");

                entity.Property(e => e.LoanPer)
                    .HasColumnType("NUMBER")
                    .HasColumnName("LOAN_PER");

                entity.Property(e => e.LoanValue)
                    .HasPrecision(15)
                    .HasColumnName("LOAN_VALUE");

                entity.Property(e => e.LoanValuePre)
                    .HasPrecision(15)
                    .HasColumnName("LOAN_VALUE_PRE");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(3)
                    .HasColumnName("MODULE_ID");

                entity.Property(e => e.OdInterest)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("OD_INTEREST");

                entity.Property(e => e.PaymodeType)
                    .HasColumnType("NUMBER")
                    .HasColumnName("PAYMODE_TYPE");

                entity.Property(e => e.ProcessId)
                    .HasPrecision(3)
                    .HasColumnName("PROCESS_ID")
                    .HasDefaultValueSql("1");

                entity.Property(e => e.ProductAcc)
                    .HasColumnType("NUMBER")
                    .HasColumnName("PRODUCT_ACC");

                entity.Property(e => e.ProductSub)
                    .HasColumnType("NUMBER")
                    .HasColumnName("PRODUCT_SUB");

                entity.Property(e => e.ProposalId)
                    .HasPrecision(16)
                    .HasColumnName("PROPOSAL_ID");

                entity.Property(e => e.Service)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("SERVICE");

                entity.Property(e => e.Status)
                    .HasPrecision(1)
                    .HasColumnName("STATUS");

                entity.Property(e => e.TotalInterest)
                    .HasPrecision(12)
                    .HasColumnName("TOTAL_INTEREST");

                entity.Property(e => e.TotalInterestPre)
                    .HasPrecision(12)
                    .HasColumnName("TOTAL_INTEREST_PRE");

                entity.Property(e => e.TotalPayable)
                    .HasPrecision(15)
                    .HasColumnName("TOTAL_PAYABLE");

                entity.Property(e => e.TotalPayablePre)
                    .HasPrecision(15)
                    .HasColumnName("TOTAL_PAYABLE_PRE");

                entity.Property(e => e.UpdOn)
                    .HasColumnType("DATE")
                    .HasColumnName("UPD_ON");
            });

            modelBuilder.Entity<MortgageQuotCustomer>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MORTGAGE_QUOT_CUSTOMER");

                entity.Property(e => e.CustGuarant)
                    .HasPrecision(1)
                    .HasColumnName("CUST_GUARANT");

                entity.Property(e => e.CustomerId)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.MainJoin)
                    .HasPrecision(1)
                    .HasColumnName("MAIN_JOIN");

                entity.Property(e => e.ProposalId)
                    .HasPrecision(16)
                    .HasColumnName("PROPOSAL_ID");
            });

            modelBuilder.Entity<PnlMst>(entity =>
            {
                entity.HasKey(e => e.PnlNo)
                    .HasName("P_PNL_MST");

                entity.ToTable("PNL_MST");

                entity.Property(e => e.PnlNo)
                    .HasMaxLength(17)
                    .IsUnicode(false)
                    .HasColumnName("PNL_NO");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.ClsDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CLS_DT");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");

                entity.Property(e => e.CustName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");

                entity.Property(e => e.DueDt)
                    .HasColumnType("DATE")
                    .HasColumnName("DUE_DT");

                entity.Property(e => e.FirmId)
                    .HasPrecision(2)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.Legal)
                    .HasColumnType("NUMBER")
                    .HasColumnName("LEGAL");

                entity.Property(e => e.LoanAmt)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("LOAN_AMT");

                entity.Property(e => e.LoanDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LOAN_DT");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(2)
                    .HasColumnName("MODULE_ID");

                entity.Property(e => e.Rate)
                    .HasColumnType("NUMBER(10,4)")
                    .HasColumnName("RATE");

                entity.Property(e => e.StatusId)
                    .HasPrecision(1)
                    .HasColumnName("STATUS_ID");
            });

            modelBuilder.Entity<CashTransaction>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("CASH_TRANSACTION");

                entity.HasIndex(e => new { e.RefId, e.FirmId }, "CASHT1");

                entity.Property(e => e.AccountNo)
                    .HasPrecision(6)
                    .HasColumnName("ACCOUNT_NO");
                entity.Property(e => e.Amount)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("AMOUNT");
                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.CashId)
                    .HasPrecision(7)
                    .HasColumnName("CASH_ID");
                entity.Property(e => e.Counter)
                    .HasPrecision(2)
                    .HasColumnName("COUNTER");
                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasDefaultValueSql("null")
                    .HasColumnName("CUST_ID");
                entity.Property(e => e.CustName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");
                entity.Property(e => e.Descr)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("DESCR");
                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");
                entity.Property(e => e.RefId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasDefaultValueSql("null")
                    .HasColumnName("REF_ID");
                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");
                entity.Property(e => e.TransId)
                    .HasPrecision(7)
                    .HasColumnName("TRANS_ID");
                entity.Property(e => e.TransNo)
                    .HasPrecision(8)
                    .HasColumnName("TRANS_NO");
                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("TYPE");
            });


            modelBuilder.Entity<SettlementSmsDtl>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("SETTLEMENT_SMS_DTL");

                entity.HasIndex(e => e.PledgeNo, "IX_SMSPLEDGENO");

                entity.Property(e => e.Code)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("CODE");
                entity.Property(e => e.Intwavflg)
                    .HasPrecision(2)
                    .HasColumnName("INTWAVFLG");
                entity.Property(e => e.PledgeNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PLEDGE_NO");
                entity.Property(e => e.SmsDate)
                    .HasColumnType("DATE")
                    .HasColumnName("SMS_DATE");
                entity.Property(e => e.SmsOutput)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("SMS_OUTPUT");
                entity.Property(e => e.SmsPhone)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("SMS_PHONE");
                entity.Property(e => e.SmsStatusInfo)
                    .HasPrecision(2)
                    .HasColumnName("SMS_STATUS_INFO");
                entity.Property(e => e.SmsVerifiedBy)
                    .HasPrecision(6)
                    .HasColumnName("SMS_VERIFIED_BY");
            });



            modelBuilder.Entity<PledgeScheme>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("PLEDGE_SCHEME");

                entity.HasIndex(e => new { e.FirmId, e.FromDt, e.ToDt, e.SchemeNm }, "I_PLEDGE_SCHEME");

                entity.HasIndex(e => new { e.BranchId, e.FirmId, e.FromDt, e.ToDt }, "I_PLSCH");

                entity.Property(e => e.AdvChrg)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("ADV_CHRG");
                entity.Property(e => e.AnnualIntRate)
                    .HasDefaultValueSql("0")
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("ANNUAL_INT_RATE");
                entity.Property(e => e.AppRate)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("APP_RATE");
                entity.Property(e => e.BranchId)
                    .HasPrecision(5)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.ChangeId)
                    .HasPrecision(5)
                    .HasColumnName("CHANGE_ID");
                entity.Property(e => e.DeductLtv)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("DEDUCT_LTV");
                entity.Property(e => e.FirmId)
                    .HasPrecision(2)
                    .HasColumnName("FIRM_ID");
                entity.Property(e => e.FromDt)
                    .HasColumnType("DATE")
                    .HasColumnName("FROM_DT");
                entity.Property(e => e.IntRate)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("INT_RATE");
                entity.Property(e => e.LndRate)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("LND_RATE");
                entity.Property(e => e.LtvPercent)
                    .HasPrecision(3)
                    .HasColumnName("LTV_PERCENT");
                entity.Property(e => e.MarketRate)
                    .HasPrecision(5)
                    .HasColumnName("MARKET_RATE");
                entity.Property(e => e.MaxBal)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("MAX_BAL");
                entity.Property(e => e.MaxLoan)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("MAX_LOAN");
                entity.Property(e => e.MinLoan)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("MIN_LOAN");
                entity.Property(e => e.OvrDue)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("OVR_DUE");
                entity.Property(e => e.Period)
                    .HasPrecision(3)
                    .HasColumnName("PERIOD");
                entity.Property(e => e.PostChrg)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("POST_CHRG");
                entity.Property(e => e.SchemeId)
                    .HasPrecision(2)
                    .HasColumnName("SCHEME_ID");
                entity.Property(e => e.SchemeName)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("SCHEME_NAME");
                entity.Property(e => e.SchemeNm)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SCHEME_NM");
                entity.Property(e => e.SerRate)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("SER_RATE");
                entity.Property(e => e.ToDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TO_DT");
                entity.Property(e => e.UpfrontInt)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("UPFRONT_INT");
            });




            modelBuilder.Entity<GlSettlementDetail>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("GL_SETTLEMENT_DETAILS");

                entity.Property(e => e.BranchId)
                    .HasPrecision(6)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.CustomerId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMER_ID");
                entity.Property(e => e.PledgeNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PLEDGE_NO");
                entity.Property(e => e.SettleAmount)
                    .HasColumnType("NUMBER")
                    .HasColumnName("SETTLE_AMOUNT");
                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");
                entity.Property(e => e.TransId)
                    .HasPrecision(10)
                    .HasColumnName("TRANS_ID");
                entity.Property(e => e.TransactionMode)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRANSACTION_MODE");
            });


            modelBuilder.Entity<TblStlmntOtpConfirm>(entity =>
            {
                entity.HasKey(e => new { e.BranchId, e.PledgeNo, e.TraDt })
                    .HasName("P_TBL_STLMNT_OTP_CONFIRM");



                entity.ToTable("TBL_STLMNT_OTP_CONFIRM");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.InventoryNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("INVENTORY_NO");
                entity.Property(e => e.PledgeNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PLEDGE_NO");
                entity.Property(e => e.RemarksOtp)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("REMARKS_OTP");
                entity.Property(e => e.RemarksPhoto)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("REMARKS_PHOTO");
                entity.Property(e => e.Sms)
                    .HasPrecision(8)
                    .HasColumnName("SMS");
                entity.Property(e => e.StatusOtp)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_OTP");
                entity.Property(e => e.StatusPhoto)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_PHOTO");
                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");
                entity.Property(e => e.UserId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID");
            });


            //modelBuilder.Entity<PledgeStatus>(entity =>
            //{
            //    entity.HasKey(e => e.PledgeNo).HasName("P_PLEDGE_STATUS");

            //    entity.ToTable("PLEDGE_STATUS");

            //    entity.HasIndex(e => new { e.AuctionId, e.TfrFlg, e.AuctionDt, e.PledgeNo }, "IDX$$_00010009");

            //    entity.HasIndex(e => e.InventoryId, "IX_INVENTORY");

            //    entity.HasIndex(e => e.StatusId, "I_PLEDGE_STATUS");

            //    entity.Property(e => e.PledgeNo)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasColumnName("PLEDGE_NO");
            //    entity.Property(e => e.AuctionDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("AUCTION_DT");
            //    entity.Property(e => e.AuctionId)
            //        .HasPrecision(2)
            //        .HasColumnName("AUCTION_ID");
            //    entity.Property(e => e.ClassificationId)
            //        .HasPrecision(2)
            //        .HasColumnName("CLASSIFICATION_ID");
            //    entity.Property(e => e.CloseDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("CLOSE_DT");
            //    entity.Property(e => e.DClassification)
            //        .HasMaxLength(5)
            //        .IsUnicode(false)
            //        .HasColumnName("D_CLASSIFICATION");
            //    entity.Property(e => e.DueDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("DUE_DT");
            //    entity.Property(e => e.FestivalOffer)
            //        .HasPrecision(2)
            //        .HasColumnName("FESTIVAL_OFFER");
            //    entity.Property(e => e.InterestFlag)
            //        .HasPrecision(2)
            //        .HasColumnName("INTEREST_FLAG");
            //    entity.Property(e => e.InventoryId)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasColumnName("INVENTORY_ID");
            //    entity.Property(e => e.InventoryidTemp)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasDefaultValueSql("0")
            //        .HasColumnName("INVENTORYID_TEMP");
            //    entity.Property(e => e.LastUptodate)
            //        .HasColumnType("DATE")
            //        .HasColumnName("LAST_UPTODATE");
            //    entity.Property(e => e.LetterStatus)
            //        .HasMaxLength(2)
            //        .IsUnicode(false)
            //        .HasColumnName("LETTER_STATUS");
            //    entity.Property(e => e.ReleaseId)
            //        .HasPrecision(2)
            //        .HasColumnName("RELEASE_ID");
            //    entity.Property(e => e.ShelfNo)
            //        .HasMaxLength(15)
            //        .IsUnicode(false)
            //        .HasColumnName("SHELF_NO");
            //    entity.Property(e => e.SmsCode)
            //        .HasMaxLength(10)
            //        .IsUnicode(false)
            //        .HasColumnName("SMS_CODE");
            //    entity.Property(e => e.StatusId)
            //        .HasPrecision(2)
            //        .HasColumnName("STATUS_ID");
            //    entity.Property(e => e.StickerNo)
            //        .HasMaxLength(20)
            //        .IsUnicode(false)
            //        .HasColumnName("STICKER_NO");
            //    entity.Property(e => e.TareWeight)
            //        .HasColumnType("NUMBER(10,2)")
            //        .HasColumnName("TARE_WEIGHT");
            //    entity.Property(e => e.TfrDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("TFR_DT");
            //    entity.Property(e => e.TfrFlg)
            //        .HasColumnType("NUMBER(1)")
            //        .HasColumnName("TFR_FLG");
            //});


            modelBuilder.Entity<PledgeMaster>(entity =>
            {
                entity.HasKey(e => e.PledgeNo);

                entity.ToTable("PLEDGE_MASTER");

                entity.HasIndex(e => new { e.CustId, e.PledgeNo }, "IDX$$_00010031");

                entity.HasIndex(e => new { e.BranchId, e.FirmId, e.TraDt }, "IDX$$_00010075");

                entity.HasIndex(e => e.TraDt, "IDX_PLG_TRDT");

                entity.HasIndex(e => new { e.BranchId, e.FirmId, e.PledgeNo }, "I_PLEDGE_MASTER").IsUnique();

                entity.HasIndex(e => new { e.PledgeNo, e.CustName, e.ActWeight, e.NetWeight, e.SchemeNm, e.TraDt }, "I_PL_MAST").IsUnique();

                entity.Property(e => e.PledgeNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PLEDGE_NO");
                entity.Property(e => e.ActWeight)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("ACT_WEIGHT");
                entity.Property(e => e.AppRate)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("APP_RATE");
                entity.Property(e => e.ApxVal)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("APX_VAL");
                entity.Property(e => e.Balance)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("BALANCE");
                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.CollateralValue)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("COLLATERAL_VALUE");
                entity.Property(e => e.Counter)
                    .HasColumnType("NUMBER(1)")
                    .HasColumnName("COUNTER");
                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");
                entity.Property(e => e.CustName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");
                entity.Property(e => e.EnhancementId)
                    .HasColumnType("NUMBER(1)")
                    .HasColumnName("ENHANCEMENT_ID");
                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");
                entity.Property(e => e.IntAcrud)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("INT_ACRUD");
                entity.Property(e => e.IntRate)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("INT_RATE");
                entity.Property(e => e.LndRate)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("LND_RATE");
                entity.Property(e => e.MaturityDt)
                    .HasColumnType("DATE")
                    .HasColumnName("MATURITY_DT");
                entity.Property(e => e.NetWeight)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("NET_WEIGHT");
                entity.Property(e => e.OvrDue)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("OVR_DUE");
                entity.Property(e => e.Period)
                    .HasPrecision(5)
                    .HasColumnName("PERIOD");
                entity.Property(e => e.PledgeVal)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("PLEDGE_VAL");
                entity.Property(e => e.SchemeId)
                    .HasPrecision(4)
                    .HasColumnName("SCHEME_ID");
                entity.Property(e => e.SchemeNm)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("SCHEME_NM");
                entity.Property(e => e.SerRate)
                    .HasColumnType("NUMBER(6,2)")
                    .HasColumnName("SER_RATE");
                entity.Property(e => e.StoneWeight)
                    .HasDefaultValueSql("0")
                    .HasColumnType("NUMBER(10,3)")
                    .HasColumnName("STONE_WEIGHT");
                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");
                entity.Property(e => e.Tradate)
                    .HasColumnType("DATE")
                    .HasColumnName("TRADATE");
                entity.Property(e => e.WbStatus)
                    .HasPrecision(2)
                    .HasColumnName("WB_STATUS");
            });


            modelBuilder.Entity<DailyAttend>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("DAILY_ATTEND");

                entity.HasIndex(e => new { e.EmpCode, e.BranchId }, "IDX$$_0001001E");

                entity.HasIndex(e => new { e.EmpCode, e.CurrDate }, "P_DAILYATT").IsUnique();

                entity.Property(e => e.Block)
                    .HasMaxLength(70)
                    .IsUnicode(false)
                    .HasColumnName("BLOCK");
                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.Category)
                    .HasPrecision(3)
                    .HasColumnName("CATEGORY");
                entity.Property(e => e.CurrDate)
                    .HasColumnType("DATE")
                    .HasColumnName("CURR_DATE");
                entity.Property(e => e.EBranch)
                    .HasPrecision(4)
                    .HasColumnName("E_BRANCH");
                entity.Property(e => e.EPhoto)
                    .HasColumnType("BLOB")
                    .HasColumnName("E_PHOTO");
                entity.Property(e => e.EShift)
                    .HasPrecision(3)
                    .HasColumnName("E_SHIFT");
                entity.Property(e => e.ETime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("E_TIME");
                entity.Property(e => e.EcTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("EC_TIME");
                entity.Property(e => e.EmpCode)
                    .HasPrecision(7)
                    .HasColumnName("EMP_CODE");
                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");
                entity.Property(e => e.GunStatus)
                    .HasPrecision(3)
                    .HasColumnName("GUN_STATUS");
                entity.Property(e => e.MBranch)
                    .HasPrecision(4)
                    .HasColumnName("M_BRANCH");
                entity.Property(e => e.MPhoto)
                    .HasColumnType("BLOB")
                    .HasColumnName("M_PHOTO");
                entity.Property(e => e.MShift)
                    .HasPrecision(3)
                    .HasColumnName("M_SHIFT");
                entity.Property(e => e.MTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("M_TIME");
                entity.Property(e => e.McTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MC_TIME");
                entity.Property(e => e.PayId)
                    .HasPrecision(3)
                    .HasColumnName("PAY_ID");
                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("SHIFT_ID");
                entity.Property(e => e.StatusId)
                    .HasPrecision(3)
                    .HasColumnName("STATUS_ID");
            });


            modelBuilder.Entity<KeyMaster>(entity =>
            {
                entity.HasKey(e => new { e.FirmId, e.BranchId, e.ModuleId, e.KeyId })
                    .HasName("P_KEY_MASTER");

                entity.ToTable("KEY_MASTER");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(3)
                    .HasColumnName("MODULE_ID");

                entity.Property(e => e.KeyId)
                    .HasPrecision(10)
                    .HasColumnName("KEY_ID");

                entity.Property(e => e.Description)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Value)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("VALUE");
            });



            //modelBuilder.Entity<PledgeMaster>(entity =>
            //{
            //    entity.HasKey(e => e.PledgeNo);

            //    entity.ToTable("PLEDGE_MASTER");

            //    entity.HasIndex(e => new { e.CustId, e.PledgeNo }, "IDX$$_00010031");

            //    entity.HasIndex(e => new { e.BranchId, e.FirmId, e.TraDt }, "IDX$$_00010075");

            //    entity.HasIndex(e => e.TraDt, "IDX_PLG_TRDT");

            //    entity.HasIndex(e => new { e.BranchId, e.FirmId, e.PledgeNo }, "I_PLEDGE_MASTER").IsUnique();

            //    entity.HasIndex(e => new { e.PledgeNo, e.CustName, e.ActWeight, e.NetWeight, e.SchemeNm, e.TraDt }, "I_PL_MAST").IsUnique();

            //    entity.Property(e => e.PledgeNo)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasColumnName("PLEDGE_NO");
            //    entity.Property(e => e.ActWeight)
            //        .HasColumnType("NUMBER(6,2)")
            //        .HasColumnName("ACT_WEIGHT");
            //    entity.Property(e => e.AppRate)
            //        .HasColumnType("NUMBER(6,2)")
            //        .HasColumnName("APP_RATE");
            //    entity.Property(e => e.ApxVal)
            //        .HasColumnType("NUMBER(10,2)")
            //        .HasColumnName("APX_VAL");
            //    entity.Property(e => e.Balance)
            //        .HasColumnType("NUMBER(12,2)")
            //        .HasColumnName("BALANCE");
            //    entity.Property(e => e.BranchId)
            //        .HasPrecision(4)
            //        .HasColumnName("BRANCH_ID");
            //    entity.Property(e => e.CollateralValue)
            //        .HasColumnType("NUMBER(15,2)")
            //        .HasColumnName("COLLATERAL_VALUE");
            //    entity.Property(e => e.Counter)
            //        .HasColumnType("NUMBER(1)")
            //        .HasColumnName("COUNTER");
            //    entity.Property(e => e.CustId)
            //        .HasMaxLength(14)
            //        .IsUnicode(false)
            //        .HasColumnName("CUST_ID");
            //    entity.Property(e => e.CustName)
            //        .HasMaxLength(40)
            //        .IsUnicode(false)
            //        .HasColumnName("CUST_NAME");
            //    entity.Property(e => e.EnhancementId)
            //        .HasColumnType("NUMBER(1)")
            //        .HasColumnName("ENHANCEMENT_ID");
            //    entity.Property(e => e.FirmId)
            //        .HasPrecision(3)
            //        .HasColumnName("FIRM_ID");
            //    entity.Property(e => e.IntAcrud)
            //        .HasColumnType("NUMBER(12,2)")
            //        .HasColumnName("INT_ACRUD");
            //    entity.Property(e => e.IntRate)
            //        .HasColumnType("NUMBER(6,2)")
            //        .HasColumnName("INT_RATE");
            //    entity.Property(e => e.LndRate)
            //        .HasColumnType("NUMBER(6,2)")
            //        .HasColumnName("LND_RATE");
            //    entity.Property(e => e.MaturityDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("MATURITY_DT");
            //    entity.Property(e => e.NetWeight)
            //        .HasColumnType("NUMBER(6,2)")
            //        .HasColumnName("NET_WEIGHT");
            //    entity.Property(e => e.OvrDue)
            //        .HasColumnType("NUMBER(5,2)")
            //        .HasColumnName("OVR_DUE");
            //    entity.Property(e => e.Period)
            //        .HasPrecision(5)
            //        .HasColumnName("PERIOD");
            //    entity.Property(e => e.PledgeVal)
            //        .HasColumnType("NUMBER(10,2)")
            //        .HasColumnName("PLEDGE_VAL");
            //    entity.Property(e => e.SchemeId)
            //        .HasPrecision(4)
            //        .HasColumnName("SCHEME_ID");
            //    entity.Property(e => e.SchemeNm)
            //        .HasMaxLength(8)
            //        .IsUnicode(false)
            //        .HasColumnName("SCHEME_NM");
            //    entity.Property(e => e.SerRate)
            //        .HasColumnType("NUMBER(6,2)")
            //        .HasColumnName("SER_RATE");
            //    entity.Property(e => e.StoneWeight)
            //        .HasDefaultValueSql("0")
            //        .HasColumnType("NUMBER(10,3)")
            //        .HasColumnName("STONE_WEIGHT");
            //    entity.Property(e => e.TraDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("TRA_DT");
            //    entity.Property(e => e.Tradate)
            //        .HasColumnType("DATE")
            //        .HasColumnName("TRADATE");
            //    entity.Property(e => e.WbStatus)
            //        .HasPrecision(2)
            //        .HasColumnName("WB_STATUS");
            //});

            modelBuilder.Entity<PledgeStatus>(entity =>
            {
                entity.HasKey(e => e.PledgeNo).HasName("P_PLEDGE_STATUS");

                entity.ToTable("PLEDGE_STATUS");

                entity.HasIndex(e => new { e.AuctionId, e.TfrFlg, e.AuctionDt, e.PledgeNo }, "IDX$$_00010009");

                entity.HasIndex(e => e.InventoryId, "IX_INVENTORY");

                entity.HasIndex(e => e.StatusId, "I_PLEDGE_STATUS");

                entity.Property(e => e.PledgeNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PLEDGE_NO");
                entity.Property(e => e.AuctionDt)
                    .HasColumnType("DATE")
                    .HasColumnName("AUCTION_DT");
                entity.Property(e => e.AuctionId)
                    .HasPrecision(2)
                    .HasColumnName("AUCTION_ID");
                entity.Property(e => e.ClassificationId)
                    .HasPrecision(2)
                    .HasColumnName("CLASSIFICATION_ID");
                entity.Property(e => e.CloseDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CLOSE_DT");
                entity.Property(e => e.DClassification)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("D_CLASSIFICATION");
                entity.Property(e => e.DueDt)
                    .HasColumnType("DATE")
                    .HasColumnName("DUE_DT");
                entity.Property(e => e.FestivalOffer)
                    .HasPrecision(2)
                    .HasColumnName("FESTIVAL_OFFER");
                entity.Property(e => e.InterestFlag)
                    .HasPrecision(2)
                    .HasColumnName("INTEREST_FLAG");
                entity.Property(e => e.InventoryId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("INVENTORY_ID");
                entity.Property(e => e.InventoryidTemp)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasDefaultValueSql("0")
                    .HasColumnName("INVENTORYID_TEMP");
                entity.Property(e => e.LastUptodate)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_UPTODATE");
                entity.Property(e => e.LetterStatus)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LETTER_STATUS");
                entity.Property(e => e.ReleaseId)
                    .HasPrecision(2)
                    .HasColumnName("RELEASE_ID");
                entity.Property(e => e.ShelfNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SHELF_NO");
                entity.Property(e => e.SmsCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SMS_CODE");
                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");
                entity.Property(e => e.StickerNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("STICKER_NO");
                entity.Property(e => e.TareWeight)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("TARE_WEIGHT");
                entity.Property(e => e.TfrDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TFR_DT");
                entity.Property(e => e.TfrFlg)
                    .HasColumnType("NUMBER(1)")
                    .HasColumnName("TFR_FLG");
            });

            //modelBuilder.Entity<TblStlmntOtpConfirm>(entity =>
            //{
            //    entity.HasKey(e => new { e.BranchId, e.PledgeNo, e.TraDt })
            //        .HasName("P_TBL_STLMNT_OTP_CONFIRM");



            //    entity.ToTable("TBL_STLMNT_OTP_CONFIRM");

            //    entity.Property(e => e.BranchId)
            //        .HasPrecision(4)
            //        .HasColumnName("BRANCH_ID");
            //    entity.Property(e => e.InventoryNo)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasColumnName("INVENTORY_NO");
            //    entity.Property(e => e.PledgeNo)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasColumnName("PLEDGE_NO");
            //    entity.Property(e => e.RemarksOtp)
            //        .HasMaxLength(1000)
            //        .IsUnicode(false)
            //        .HasColumnName("REMARKS_OTP");
            //    entity.Property(e => e.RemarksPhoto)
            //        .HasMaxLength(1000)
            //        .IsUnicode(false)
            //        .HasColumnName("REMARKS_PHOTO");
            //    entity.Property(e => e.Sms)
            //        .HasPrecision(8)
            //        .HasColumnName("SMS");
            //    entity.Property(e => e.StatusOtp)
            //        .HasPrecision(2)
            //        .HasColumnName("STATUS_OTP");
            //    entity.Property(e => e.StatusPhoto)
            //        .HasPrecision(2)
            //        .HasColumnName("STATUS_PHOTO");
            //    entity.Property(e => e.TraDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("TRA_DT");
            //    entity.Property(e => e.UserId)
            //        .HasMaxLength(30)
            //        .IsUnicode(false)
            //        .HasColumnName("USER_ID");
            //});

            //modelBuilder.Entity<GlSettlementDetail>(entity =>
            //{
            //    entity
            //        .HasNoKey()
            //        .ToTable("GL_SETTLEMENT_DETAILS");

            //    entity.Property(e => e.BranchId)
            //        .HasPrecision(6)
            //        .HasColumnName("BRANCH_ID");
            //    entity.Property(e => e.CustomerId)
            //        .HasMaxLength(14)
            //        .IsUnicode(false)
            //        .HasColumnName("CUSTOMER_ID");
            //    entity.Property(e => e.PledgeNo)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasColumnName("PLEDGE_NO");
            //    entity.Property(e => e.SettleAmount)
            //        .HasColumnType("NUMBER")
            //        .HasColumnName("SETTLE_AMOUNT");
            //    entity.Property(e => e.TraDt)
            //        .HasColumnType("DATE")
            //        .HasColumnName("TRA_DT");
            //    entity.Property(e => e.TransId)
            //        .HasPrecision(10)
            //        .HasColumnName("TRANS_ID");
            //    entity.Property(e => e.TransactionMode)
            //        .HasMaxLength(4)
            //        .IsUnicode(false)
            //        .HasColumnName("TRANSACTION_MODE");
            //});

            //modelBuilder.Entity<SettlementSmsDtl>(entity =>
            //{
            //    entity
            //        .HasNoKey()
            //        .ToTable("SETTLEMENT_SMS_DTL");

            //    entity.HasIndex(e => e.PledgeNo, "IX_SMSPLEDGENO");

            //    entity.Property(e => e.Code)
            //        .HasMaxLength(20)
            //        .IsUnicode(false)
            //        .HasColumnName("CODE");
            //    entity.Property(e => e.Intwavflg)
            //        .HasPrecision(2)
            //        .HasColumnName("INTWAVFLG");
            //    entity.Property(e => e.PledgeNo)
            //        .HasMaxLength(16)
            //        .IsUnicode(false)
            //        .HasColumnName("PLEDGE_NO");
            //    entity.Property(e => e.SmsDate)
            //        .HasColumnType("DATE")
            //        .HasColumnName("SMS_DATE");
            //    entity.Property(e => e.SmsOutput)
            //        .HasMaxLength(2000)
            //        .IsUnicode(false)
            //        .HasColumnName("SMS_OUTPUT");
            //    entity.Property(e => e.SmsPhone)
            //        .HasMaxLength(12)
            //        .IsUnicode(false)
            //        .HasColumnName("SMS_PHONE");
            //    entity.Property(e => e.SmsStatusInfo)
            //        .HasPrecision(2)
            //        .HasColumnName("SMS_STATUS_INFO");
            //    entity.Property(e => e.SmsVerifiedBy)
            //        .HasPrecision(6)
            //        .HasColumnName("SMS_VERIFIED_BY");
            //});

            modelBuilder.Entity<BranchDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BRANCH_DETAIL");

                entity.Property(e => e.AreaHead)
                    .HasMaxLength(81)
                    .IsUnicode(false)
                    .HasColumnName("AREA_HEAD");

                entity.Property(e => e.AreaId)
                    .HasPrecision(3)
                    .HasColumnName("AREA_ID");

                entity.Property(e => e.AreaName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("AREA_NAME");

                entity.Property(e => e.BranchId)
                    .HasPrecision(5)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.BranchName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_NAME");

                entity.Property(e => e.DistrictId)
                    .HasPrecision(5)
                    .HasColumnName("DISTRICT_ID");

                entity.Property(e => e.DistrictName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("DISTRICT_NAME");

                entity.Property(e => e.DivHead)
                    .HasColumnType("NUMBER")
                    .HasColumnName("DIV_HEAD");

                entity.Property(e => e.DivName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("DIV_NAME");

                entity.Property(e => e.DivisionId)
                    .HasPrecision(3)
                    .HasColumnName("DIVISION_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.InaugurationDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INAUGURATION_DT");

                entity.Property(e => e.RegHead)
                    .HasMaxLength(81)
                    .IsUnicode(false)
                    .HasColumnName("REG_HEAD");

                entity.Property(e => e.RegId)
                    .HasPrecision(4)
                    .HasColumnName("REG_ID");

                entity.Property(e => e.RegName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("REG_NAME");

                entity.Property(e => e.StateId)
                    .HasPrecision(3)
                    .HasColumnName("STATE_ID");

                entity.Property(e => e.StateName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("STATE_NAME");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");

                entity.Property(e => e.ZonalHead)
                    .HasMaxLength(141)
                    .IsUnicode(false)
                    .HasColumnName("ZONAL_HEAD");

                entity.Property(e => e.ZonalId)
                    .HasColumnType("NUMBER")
                    .HasColumnName("ZONAL_ID");

                entity.Property(e => e.ZonalName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZONAL_NAME");
            });

            modelBuilder.Entity<BranchMaster>(entity =>
            {
                entity.HasKey(e => e.BranchId)
                    .HasName("P_BRANCH_MASTER");

                entity.ToTable("BRANCH_MASTER");

                entity.HasIndex(e => e.FirmId, "I_BRANCH_MASTER_1");

                entity.HasIndex(e => e.StateId, "I_BRANCH_MASTER_2");

                entity.Property(e => e.BranchId)
                    .HasPrecision(5)
                    .ValueGeneratedNever()
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.BranchAbbr)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_ABBR");

                entity.Property(e => e.BranchAdd1)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_ADD1");

                entity.Property(e => e.BranchAdd2)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_ADD2");

                entity.Property(e => e.BranchAdd3)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_ADD3");

                entity.Property(e => e.BranchAdd4)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_ADD4");

                entity.Property(e => e.BranchAdd5)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_ADD5");

                entity.Property(e => e.BranchAddr)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_ADDR");

                entity.Property(e => e.BranchCode)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_CODE");

                entity.Property(e => e.BranchName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_NAME");

                entity.Property(e => e.BranchNo)
                    .HasPrecision(5)
                    .HasColumnName("BRANCH_NO");

                entity.Property(e => e.DistrictId)
                    .HasPrecision(5)
                    .HasColumnName("DISTRICT_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.InaugurationDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INAUGURATION_DT");

                entity.Property(e => e.IntWaiverApprd)
                    .HasPrecision(1)
                    .HasColumnName("INT_WAIVER_APPRD")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.LocalBody)
                    .HasPrecision(1)
                    .HasColumnName("LOCAL_BODY");

                entity.Property(e => e.Phone1)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("PHONE1");

                entity.Property(e => e.Phone2)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("PHONE2");

                entity.Property(e => e.Pincode)
                    .HasPrecision(7)
                    .HasColumnName("PINCODE");

                entity.Property(e => e.RegionId)
                    .HasPrecision(2)
                    .HasColumnName("REGION_ID");

                entity.Property(e => e.StateId)
                    .HasPrecision(3)
                    .HasColumnName("STATE_ID");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.UptoDate)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("UPTO_DATE")
                    .IsFixedLength();
            });
            modelBuilder.Entity<Dual>(entity =>
            {
                entity.HasKey(e => e.SysDate);
                //await _dbContext.Dual.FromSqlRaw("Select sysdate from dual;").ToListAsync();
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustId)
                    .HasName("P_CUSTOMER");

                entity.ToTable("CUSTOMER");

                entity.HasIndex(e => e.BranchId, "I_CUSTOMER");

                entity.HasIndex(e => e.FirmId, "I_CUSTOMER1");

                entity.HasIndex(e => e.PinSerial, "I_CUSTOMER_2");

                entity.HasIndex(e => e.CustName, "I_CUST_NAME");

                entity.HasIndex(e => e.Name, "N_CUSTOMER");

                entity.HasIndex(e => e.Phone1, "P_PHONE1");

                entity.HasIndex(e => e.Phone2, "P_PHONE2");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");

                entity.Property(e => e.AltHouseName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("ALT_HOUSE_NAME");

                entity.Property(e => e.AltLocality)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("ALT_LOCALITY");

                entity.Property(e => e.AltPinSerial)
                    .HasPrecision(7)
                    .HasColumnName("ALT_PIN_SERIAL");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.CardNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("CARD_NO");

                entity.Property(e => e.CountryId)
                    .HasPrecision(4)
                    .HasColumnName("COUNTRY_ID");

                entity.Property(e => e.CustName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");

                entity.Property(e => e.FatHus)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("FAT_HUS");

                entity.Property(e => e.FatHusPre)
                    .HasColumnType("NUMBER")
                    .HasColumnName("FAT_HUS_PRE");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.ForsFlag)
                    .HasColumnType("NUMBER")
                    .HasColumnName("FORS_FLAG");

                entity.Property(e => e.HouseName)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("HOUSE_NAME");

                entity.Property(e => e.LandMark)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("LAND_MARK");

                entity.Property(e => e.LastModiDate)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_MODI_DATE");

               /* entity.Property(e => e.LeadNumber)
                    .HasColumnType("NUMBER")
                    .HasColumnName("LEAD_NUMBER");*/

                entity.Property(e => e.Locality)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("LOCALITY");

                entity.Property(e => e.MaritalStatus)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("MARITAL_STATUS")
                    .IsFixedLength();

                entity.Property(e => e.MothersName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MOTHERS_NAME");

                entity.Property(e => e.Name)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("NAME");

                entity.Property(e => e.NamePre)
                    .HasPrecision(1)
                    .HasColumnName("NAME_PRE");

                entity.Property(e => e.PhonModStatus)
                    .HasPrecision(5)
                    .HasColumnName("PHON_MOD_STATUS")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Phone1)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PHONE1");

                entity.Property(e => e.Phone2)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PHONE2");

                entity.Property(e => e.Phone3)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PHONE3");

                entity.Property(e => e.PinSerial)
                    .HasPrecision(7)
                    .HasColumnName("PIN_SERIAL");

                entity.Property(e => e.PsdNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PSD_NO");

                entity.Property(e => e.RefMobNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("REF_MOB_NO");

                entity.Property(e => e.SancationBy)
                    .HasPrecision(6)
                    .HasColumnName("SANCATION_BY");

                entity.Property(e => e.ShareNo)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("SHARE_NO");

                entity.Property(e => e.Sharecount)
                    .HasPrecision(3)
                    .HasColumnName("SHARECOUNT");

                entity.Property(e => e.SpouseName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SPOUSE_NAME");

                entity.Property(e => e.SpousePre)
                    .HasColumnType("NUMBER")
                    .HasColumnName("SPOUSE_PRE");

                entity.Property(e => e.Street)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("STREET");

                entity.Property(e => e.WhatsappNumber)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("WHATSAPP_NUMBER");
            });

            modelBuilder.Entity<EmpMaster>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("EMP_MASTER");

                entity.Property(e => e.AccessId)
                    .HasPrecision(4)
                    .HasColumnName("ACCESS_ID");

                entity.Property(e => e.BasicDt)
                    .HasColumnType("DATE")
                    .HasColumnName("BASIC_DT");

                entity.Property(e => e.BasicPay)
                    .HasColumnType("NUMBER(9,2)")
                    .HasColumnName("BASIC_PAY");

                entity.Property(e => e.BlockId)
                    .HasPrecision(3)
                    .HasColumnName("BLOCK_ID");

                entity.Property(e => e.BondFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BOND_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.Category)
                    .HasPrecision(3)
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.DaFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DA_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.DepartmentId)
                    .HasPrecision(4)
                    .HasColumnName("DEPARTMENT_ID");

                entity.Property(e => e.DesignationId)
                    .HasPrecision(3)
                    .HasColumnName("DESIGNATION_ID");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(10)
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.EmpName)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("EMP_NAME");

                entity.Property(e => e.EmpType)
                    .HasPrecision(1)
                    .HasColumnName("EMP_TYPE");

                entity.Property(e => e.EsiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ESI_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.FirmId)
                    .HasPrecision(2)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.GradeId)
                    .HasPrecision(2)
                    .HasColumnName("GRADE_ID");

                entity.Property(e => e.GratiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("GRATI_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.JoinDt)
                    .HasColumnType("DATE")
                    .HasColumnName("JOIN_DT");

                entity.Property(e => e.MediclaimFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MEDICLAIM_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.PaidAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("PAID_AMT");

                entity.Property(e => e.PfFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PF_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.PostId)
                    .HasPrecision(4)
                    .HasColumnName("POST_ID");

                entity.Property(e => e.Rejoining)
                    .HasPrecision(1)
                    .HasColumnName("REJOINING");

                entity.Property(e => e.SecurityDep)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SECURITY_DEP");

                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("SHIFT_ID");

                entity.Property(e => e.StampPaper)
                    .HasPrecision(1)
                    .HasColumnName("STAMP_PAPER");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");

                entity.Property(e => e.TaxFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TAX_FLAG")
                    .IsFixedLength();
            });

            modelBuilder.Entity<EmployFirm>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("EMPLOY_FIRM");

                entity.HasIndex(e => new { e.EmpCode, e.FirmId }, "EMP_FIRM_KEY")
                    .IsUnique();

                entity.HasIndex(e => e.EmpCode, "EMP_PRM")
                    .IsUnique();

                entity.HasIndex(e => new { e.FirmId, e.EmpCode }, "IDX$$_2D9F0006");

                entity.HasIndex(e => e.FirmId, "I_EMP_FIRM_4");

                entity.Property(e => e.BranchId)
                    .HasPrecision(5)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(7)
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.FirmId)
                    .HasPrecision(7)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.FromDt)
                    .HasColumnType("DATE")
                    .HasColumnName("FROM_DT");
            });

            modelBuilder.Entity<EmployeeMaster>(entity =>
            {
                entity.HasKey(e => e.EmpCode)
                    .HasName("P_EMPLOYEE_MASTER");

                entity.ToTable("EMPLOYEE_MASTER");

                entity.HasIndex(e => new { e.StatusId, e.EmpCode }, "IDX$$_00010041");

                entity.HasIndex(e => new { e.EmpCode, e.StatusId }, "IDX$$_00010047");

                entity.HasIndex(e => new { e.EmpCode, e.FirmId, e.DepartmentId, e.DesignationId, e.PostId }, "I_EMPLOYEE_MASTER1");

                entity.HasIndex(e => e.BranchId, "I_EMPLOYEE_MASTER_10");

                entity.HasIndex(e => e.DesignationId, "I_EMPLOYEE_MASTER_5");

                entity.HasIndex(e => e.DepartmentId, "I_EMPLOYEE_MASTER_7");

                entity.HasIndex(e => e.StatusId, "I_EMPLOYEE_MASTER_9");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(10)
                    .ValueGeneratedNever()
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.AccessId)
                    .HasPrecision(4)
                    .HasColumnName("ACCESS_ID");

                entity.Property(e => e.BasicDt)
                    .HasColumnType("DATE")
                    .HasColumnName("BASIC_DT");

                entity.Property(e => e.BasicPay)
                    .HasColumnType("NUMBER(9,2)")
                    .HasColumnName("BASIC_PAY");

                entity.Property(e => e.BlockId)
                    .HasPrecision(3)
                    .HasColumnName("BLOCK_ID");

                entity.Property(e => e.BondFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BOND_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.Category)
                    .HasPrecision(3)
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.DaFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DA_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.DepartmentId)
                    .HasPrecision(4)
                    .HasColumnName("DEPARTMENT_ID");

                entity.Property(e => e.DesignationId)
                    .HasPrecision(3)
                    .HasColumnName("DESIGNATION_ID");

                entity.Property(e => e.EmpName)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("EMP_NAME");

                entity.Property(e => e.EmpType)
                    .HasPrecision(1)
                    .HasColumnName("EMP_TYPE");

                entity.Property(e => e.EsiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ESI_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.FirmId)
                    .HasPrecision(2)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.GradeId)
                    .HasPrecision(2)
                    .HasColumnName("GRADE_ID");

                entity.Property(e => e.GratiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("GRATI_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.JoinDt)
                    .HasColumnType("DATE")
                    .HasColumnName("JOIN_DT");

                entity.Property(e => e.MediclaimFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MEDICLAIM_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.PaidAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("PAID_AMT");

                entity.Property(e => e.Password)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("PASSWORD")
                    .HasDefaultValueSql("null\n");

                entity.Property(e => e.PfFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PF_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.PostId)
                    .HasPrecision(4)
                    .HasColumnName("POST_ID");

                entity.Property(e => e.Rejoining)
                    .HasPrecision(1)
                    .HasColumnName("REJOINING");

                entity.Property(e => e.SecurityDep)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SECURITY_DEP");

                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("SHIFT_ID");

                entity.Property(e => e.StampPaper)
                    .HasPrecision(1)
                    .HasColumnName("STAMP_PAPER");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");

                entity.Property(e => e.TaxFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TAX_FLAG")
                    .IsFixedLength();
            });

            modelBuilder.Entity<GeneralParameter>(entity =>
            {
                entity.HasKey(e => new { e.FirmId, e.ModuleId, e.ParmtrId })
                    .HasName("P_GEN_PARM");

                entity.ToTable("GENERAL_PARAMETER");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(2)
                    .HasColumnName("MODULE_ID");

                entity.Property(e => e.ParmtrId)
                    .HasPrecision(3)
                    .HasColumnName("PARMTR_ID");

                entity.Property(e => e.AccountType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACCOUNT_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ParmtrName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PARMTR_NAME");

                entity.Property(e => e.ParmtrValue)
                    .HasMaxLength(42)
                    .IsUnicode(false)
                    .HasColumnName("PARMTR_VALUE");

                entity.Property(e => e.SubLedger)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SUB_LEDGER")
                    .IsFixedLength();
            });

            modelBuilder.Entity<ModeOfTransfer>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MODE_OF_TRANSFER");

                entity.Property(e => e.TransferMode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TRANSFER_MODE");
            });

            modelBuilder.Entity<ModeOfTranspost>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MODE_OF_TRANSPOST");

                entity.Property(e => e.Transpost)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TRANSPOST");
            });

            modelBuilder.Entity<NeftBankMst>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("NEFT_BANK_MST");

                entity.HasIndex(e => e.IfscCode, "U_NEFT_BANK_MST")
                    .IsUnique();

                entity.Property(e => e.Abbr)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ABBR");

                entity.Property(e => e.Address)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("ADDRESS");

                entity.Property(e => e.BankId)
                    .HasPrecision(5)
                    .HasColumnName("BANK_ID");

                entity.Property(e => e.Bankname)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("BANKNAME");

                entity.Property(e => e.Branch)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH");

                entity.Property(e => e.Centre)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("CENTRE");

                entity.Property(e => e.DistId)
                    .HasPrecision(5)
                    .HasColumnName("DIST_ID");

                entity.Property(e => e.District)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("DISTRICT");

                entity.Property(e => e.EnterBy)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ENTER_BY");

                entity.Property(e => e.EnterDt)
                    .HasColumnType("DATE")
                    .HasColumnName("ENTER_DT");

                entity.Property(e => e.IfscCode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("IFSC_CODE");

                entity.Property(e => e.State)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("STATE");

                entity.Property(e => e.StateId)
                    .HasPrecision(2)
                    .HasColumnName("STATE_ID");
            });

            modelBuilder.Entity<NeftCustomer>(entity =>
            {
                entity.HasKey(e => new {e.CustId,e.BranchId});

                entity.ToTable("NEFT_CUSTOMER");

                entity.Property(e => e.AccType)
                    .HasPrecision(2)
                    .HasColumnName("ACC_TYPE");

                entity.Property(e => e.AttachmentType)
                    .HasColumnType("NUMBER")
                    .HasColumnName("ATTACHMENT_TYPE");

                entity.Property(e => e.BankId)
                    .HasPrecision(5)
                    .HasColumnName("BANK_ID");

                entity.Property(e => e.BeneficiaryAccount)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BENEFICIARY_ACCOUNT");

                entity.Property(e => e.BeneficiaryBranch)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("BENEFICIARY_BRANCH");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");

                entity.Property(e => e.CustName)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");

                entity.Property(e => e.CustRefId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_REF_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.IdProof)
                    .HasColumnType("BLOB")
                    .HasColumnName("ID_PROOF");

                entity.Property(e => e.IfscCode)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("IFSC_CODE");

                entity.Property(e => e.MobileNumber)
                    .HasPrecision(13)
                    .HasColumnName("MOBILE_NUMBER");

                entity.Property(e => e.ModifyDt)
                    .HasColumnType("DATE")
                    .HasColumnName("MODIFY_DT");

                entity.Property(e => e.Moduleid)
                    .HasPrecision(3)
                    .HasColumnName("MODULEID");

                entity.Property(e => e.ReasonPhone)
                    .HasMaxLength(300)
                    .IsUnicode(false)
                    .HasColumnName("REASON_PHONE");

                entity.Property(e => e.RejectReason)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("REJECT_REASON");

                entity.Property(e => e.Status)
                    .HasPrecision(1)
                    .HasColumnName("STATUS");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.UserId)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID");

                entity.Property(e => e.VerifiedBy)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("VERIFIED_BY");

                entity.Property(e => e.VerifiedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("VERIFIED_DT");

                entity.Property(e => e.VerifyStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VERIFY_STATUS")
                    .IsFixedLength();
            });

            modelBuilder.Entity<PledgeMs189>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("PLEDGE_MS189");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");

                entity.Property(e => e.Fdate)
                    .HasColumnType("DATE")
                    .HasColumnName("FDATE");

                entity.Property(e => e.LetterRef)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LETTER_REF");

                entity.Property(e => e.ReasonBlock)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("REASON_BLOCK");

                entity.Property(e => e.ReasonRelease)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("REASON_RELEASE");

                entity.Property(e => e.RelAuthority)
                    .HasPrecision(7)
                    .HasColumnName("REL_AUTHORITY");

                entity.Property(e => e.SanctionId)
                    .HasColumnType("NUMBER")
                    .HasColumnName("SANCTION_ID");

                entity.Property(e => e.Tdate)
                    .HasColumnType("DATE")
                    .HasColumnName("TDATE");
            });

            modelBuilder.Entity<SubsidaryMaster>(entity =>
            {
                entity.HasKey(e => new { e.BranchId, e.FirmId, e.ParentAcc, e.AccountNo })
                    .HasName("P_SUBSIDARY_MASTER");

                entity.ToTable("SUBSIDARY_MASTER");

                entity.HasIndex(e => new { e.BranchId, e.FirmId, e.ParentAcc }, "I_SUBSIDARY_MASTER");

                entity.HasIndex(e => new { e.ParentAcc, e.BranchId, e.FirmId, e.StatusId }, "I_SUBSIDARY_MASTER1");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.ParentAcc)
                    .HasPrecision(6)
                    .HasColumnName("PARENT_ACC");

                entity.Property(e => e.AccountNo)
                    .HasPrecision(8)
                    .HasColumnName("ACCOUNT_NO");

                entity.Property(e => e.AccountName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("ACCOUNT_NAME");

                entity.Property(e => e.Balance)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("BALANCE");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");

                entity.Property(e => e.SubId)
                    .HasPrecision(2)
                    .HasColumnName("SUB_ID")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TYPE")
                    .IsFixedLength();
            });

            modelBuilder.Entity<TakeoverConfirmationDtl>(entity =>
            {
                entity.HasKey(e => new {e.Loanno,e.Transfer,e.Cash});

                entity.ToTable("TAKEOVER_CONFIRMATION_DTL");

                entity.Property(e => e.BankName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BANK_NAME");

                entity.Property(e => e.Beneficiaryaccountno)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BENEFICIARYACCOUNTNO");

                entity.Property(e => e.Beneficiaryname)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BENEFICIARYNAME");

                entity.Property(e => e.Branchid)
                    .HasPrecision(6)
                    .HasColumnName("BRANCHID");

                entity.Property(e => e.Cash)
                    .HasPrecision(16)
                    .HasColumnName("CASH")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Firmid)
                    .HasPrecision(1)
                    .HasColumnName("FIRMID");

                entity.Property(e => e.GoldAmount)
                    .HasPrecision(16)
                    .HasColumnName("GOLD_AMOUNT");

                entity.Property(e => e.GoldCash)
                    .HasPrecision(16)
                    .HasColumnName("GOLD_CASH");

                entity.Property(e => e.GoldTranfer)
                    .HasPrecision(16)
                    .HasColumnName("GOLD_TRANFER");

                entity.Property(e => e.Ifsccode)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("IFSCCODE")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ImpsTransferAmt)
                    .HasPrecision(16)
                    .HasColumnName("IMPS_TRANSFER_AMT");

                entity.Property(e => e.Loanno)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("LOANNO");

                entity.Property(e => e.PledgeNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("PLEDGE_NO");

                entity.Property(e => e.TakeoverBalance)
                    .HasPrecision(16)
                    .HasColumnName("TAKEOVER_BALANCE");

                entity.Property(e => e.TakeoverCustId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("TAKEOVER_CUST_ID");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.Transfer)
                    .HasPrecision(16)
                    .HasColumnName("TRANSFER")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Userid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("USERID");
            });

            modelBuilder.Entity<TakeoverloanDtl>(entity =>
            {
                entity.HasKey(e => new {e.LoanNo,e.CustomerId});

                entity.ToTable("TAKEOVERLOAN_DTL");

                entity.HasIndex(e => e.LoanNo, "DFS")
                    .IsUnique();

                entity.Property(e => e.AmountOur)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("AMOUNT_OUR");

                entity.Property(e => e.BankAddress)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("BANK_ADDRESS");

                entity.Property(e => e.BankName)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("BANK_NAME");

                entity.Property(e => e.BnkName)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("BNK_NAME");

                entity.Property(e => e.CarryingEmp)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("CARRYING_EMP");

                entity.Property(e => e.ChqNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("CHQ_NO");

                entity.Property(e => e.CircularStat)
                    .HasPrecision(1)
                    .HasColumnName("CIRCULAR_STAT");

                entity.Property(e => e.CustomerId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.Distance)
                    .HasPrecision(5)
                    .HasColumnName("DISTANCE");

                entity.Property(e => e.KycStat)
                    .HasPrecision(1)
                    .HasColumnName("KYC_STAT");

                entity.Property(e => e.LoanNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("LOAN_NO");

                entity.Property(e => e.Reason)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("REASON");

                entity.Property(e => e.TotalAmt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("TOTAL_AMT");

                entity.Property(e => e.TotalWt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TOTAL_WT");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.TransactionDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRANSACTION_DT");

                entity.Property(e => e.Transport)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSPORT");

                entity.Property(e => e.TransportDriver)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("TRANSPORT_DRIVER");

                entity.Property(e => e.TransportNo)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("TRANSPORT_NO");

                entity.Property(e => e.TransportType)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("TRANSPORT_TYPE");
            });

            modelBuilder.Entity<TakeoverloanMst>(entity =>
            {
                entity.HasKey(e => new {e.LoanNo,e.CustId});

                entity.ToTable("TAKEOVERLOAN_MST");

                entity.HasIndex(e => e.LoanNo, "DFSDF")
                    .IsUnique();

                entity.Property(e => e.ApprovedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("APPROVED_DT");

                entity.Property(e => e.ApprovedDt2)
                    .HasColumnType("DATE")
                    .HasColumnName("APPROVED_DT_2");

                entity.Property(e => e.ApprovedId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("APPROVED_ID");

                entity.Property(e => e.ApprovedId2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("APPROVED_ID_2");

                entity.Property(e => e.BankName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BANK_NAME");

                entity.Property(e => e.BeneficiaryName)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("BENEFICIARY_NAME");

                entity.Property(e => e.BenenficiaryAccount)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BENENFICIARY_ACCOUNT");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.ClsDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CLS_DT");

                entity.Property(e => e.ConfirmDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CONFIRM_DT");

                entity.Property(e => e.ConfirmId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONFIRM_ID");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");

                entity.Property(e => e.CustName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");

                entity.Property(e => e.Document)
                    .HasColumnType("BLOB")
                    .HasColumnName("DOCUMENT");

                entity.Property(e => e.EffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("EFF_DT");

                entity.Property(e => e.FirmId)
                    .HasPrecision(2)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.GoldDtlAmt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("GOLD_DTL_AMT")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.IfscCode)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("IFSC_CODE");

                entity.Property(e => e.LoanNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("LOAN_NO");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(2)
                    .HasColumnName("MODULE_ID");

                entity.Property(e => e.PayMode)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PAY_MODE");

                entity.Property(e => e.RecomendDt)
                    .HasColumnType("DATE")
                    .HasColumnName("RECOMEND_DT");

                entity.Property(e => e.RecomendId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("RECOMEND_ID");

                entity.Property(e => e.RequestDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REQUEST_DT");

                entity.Property(e => e.RequestId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REQUEST_ID");

                entity.Property(e => e.ReturnReason)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RETURN_REASON");

                entity.Property(e => e.ReturnedAmt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("RETURNED_AMT");

                entity.Property(e => e.ReturnedBy)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("RETURNED_BY");

                entity.Property(e => e.ReturnedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("RETURNED_DT");

                entity.Property(e => e.SettleId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SETTLE_ID");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");

                entity.Property(e => e.TakeoverAmt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("TAKEOVER_AMT");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");
            });



            modelBuilder.Entity<TransidDetail>(entity =>
            {
                entity.HasKey(e => new { e.BranchId, e.FirmId }).HasName("P_TRANSID_DETAIL");

                entity.ToTable("TRANSID_DETAIL");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");
                entity.Property(e => e.CashPay)
                    .HasPrecision(8)
                    .HasColumnName("CASH_PAY");
                entity.Property(e => e.CashPay1)
                    .HasPrecision(8)
                    .HasColumnName("CASH_PAY1");
                entity.Property(e => e.CashReceipt)
                    .HasPrecision(8)
                    .HasColumnName("CASH_RECEIPT");
                entity.Property(e => e.CashReceipt1)
                    .HasPrecision(8)
                    .HasColumnName("CASH_RECEIPT1");
                entity.Property(e => e.CustId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_ID");
                entity.Property(e => e.OtherCustId)
                    .HasPrecision(10)
                    .HasColumnName("OTHER_CUST_ID");
                entity.Property(e => e.STransid)
                    .HasPrecision(8)
                    .HasColumnName("S_TRANSID");
                entity.Property(e => e.SubsidaryPay)
                    .HasPrecision(8)
                    .HasColumnName("SUBSIDARY_PAY");
                entity.Property(e => e.SubsidaryReceipt)
                    .HasPrecision(8)
                    .HasColumnName("SUBSIDARY_RECEIPT");
                entity.Property(e => e.TransferPay)
                    .HasPrecision(8)
                    .HasColumnName("TRANSFER_PAY");
                entity.Property(e => e.TransferReceipt)
                    .HasPrecision(8)
                    .HasColumnName("TRANSFER_RECEIPT");
                entity.Property(e => e.Transno)
                    .HasPrecision(8)
                    .HasColumnName("TRANSNO");
                entity.Property(e => e.VouchId)
                    .HasPrecision(8)
                    .HasColumnName("VOUCH_ID");
            });

            modelBuilder.Entity<Takeoverloanquotreq>(entity =>
            {
                entity.HasKey(e => new {e.PcustId,e.TraDt,e.LoanAmt});

                entity.ToTable("TAKEOVERLOANQUOTREQ");

                entity.Property(e => e.AmtOur)
                    .HasColumnType("NUMBER")
                    .HasColumnName("AMT_OUR");

                entity.Property(e => e.Bankaddress)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BANKADDRESS");

                entity.Property(e => e.Bankdtl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BANKDTL");

                entity.Property(e => e.Bankname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BANKNAME");

                entity.Property(e => e.Banknm)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("BANKNM");

                entity.Property(e => e.Beneficiaryaccountno)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BENEFICIARYACCOUNTNO");

                entity.Property(e => e.Beneficiaryname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BENEFICIARYNAME");

                entity.Property(e => e.Cash)
                    .HasColumnType("NUMBER")
                    .HasColumnName("CASH")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Circular)
                    .HasColumnType("NUMBER")
                    .HasColumnName("CIRCULAR");

                entity.Property(e => e.Distance)
                    .HasColumnType("NUMBER")
                    .HasColumnName("DISTANCE");

                entity.Property(e => e.Ifsccode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("IFSCCODE")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Kyc)
                    .HasColumnType("NUMBER")
                    .HasColumnName("KYC");

                entity.Property(e => e.LoanAmt)
                    .HasColumnType("NUMBER")
                    .HasColumnName("LOAN_AMT");

                entity.Property(e => e.PbranchId)
                   // .HasColumnType("NUMBER")
                   .HasPrecision(5)
                    .HasColumnName("PBRANCH_ID");

                entity.Property(e => e.PcustId)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PCUST_ID");

                entity.Property(e => e.PfirmId)
                   // .HasColumnType("NUMBER")
                   .HasPrecision(5)
                    .HasColumnName("PFIRM_ID");

                entity.Property(e => e.TakeAmt)
                    .HasColumnType("NUMBER")
                    .HasColumnName("TAKE_AMT");

                entity.Property(e => e.Totalwt)
                    .HasColumnType("NUMBER")
                    .HasColumnName("TOTALWT");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.Transfer)
                    .HasColumnType("NUMBER")
                    .HasColumnName("TRANSFER")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Transport)
                    .HasColumnType("NUMBER")
                    .HasColumnName("TRANSPORT");

                entity.Property(e => e.Userid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("USERID");

                entity.Property(e => e.Vehicledtl)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("VEHICLEDTL");
            });

            modelBuilder.Entity<TransactionDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TRANSACTION_DETAIL");

                entity.HasIndex(e => new { e.RefId, e.AccountNo }, "IDX$$_00010021");

                entity.HasIndex(e => new { e.AccountNo, e.Descr, e.BranchId }, "IDX$$_00010071");

                entity.HasIndex(e => new { e.FirmId, e.BranchId, e.TransId }, "I_BRID");

                entity.HasIndex(e => e.ModuleId, "TRANSACTION_DET_IDX$$_2D010000");

                entity.Property(e => e.AccountNo)
                    .HasPrecision(6)
                    .HasColumnName("ACCOUNT_NO");

                entity.Property(e => e.Amount)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("AMOUNT");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.ContraNo)
                    .HasPrecision(6)
                    .HasColumnName("CONTRA_NO");

                entity.Property(e => e.Descr)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("DESCR");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(2)
                    .HasColumnName("MODULE_ID");

                entity.Property(e => e.Narration)
                    .HasMaxLength(175)
                    .IsUnicode(false)
                    .HasColumnName("NARRATION");

                entity.Property(e => e.PayMode)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PAY_MODE")
                    .IsFixedLength();

                entity.Property(e => e.RefId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("REF_ID");

                entity.Property(e => e.SegmentId)
                    .HasPrecision(3)
                    .HasColumnName("SEGMENT_ID")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.TransId)
                    .HasPrecision(8)
                    .HasColumnName("TRANS_ID");

                entity.Property(e => e.Transno)
                    .HasPrecision(8)
                    .HasColumnName("TRANSNO");

                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TYPE")
                    .IsFixedLength();

                entity.Property(e => e.UserId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID");

                entity.Property(e => e.ValueDt)
                    .HasColumnType("DATE")
                    .HasColumnName("VALUE_DT");
            });

            modelBuilder.Entity<VehicleName>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("VEHICLE_NAME");

                entity.Property(e => e.SelectVehicle)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SELECT_VEHICLE");
            });

            modelBuilder.Entity<Bank>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("BANK");

                entity.Property(e => e.BankId)
                    .HasPrecision(3)
                    .HasColumnName("BANK_ID");
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("NAME");
            });

            modelBuilder.Entity<TakeoverUpload>(entity =>
            {
                entity
                    .HasKey(e => new { e.ReferanceId, e.LoanNumber });
                    entity.ToTable("TAKEOVER_UPLOAD");

                entity.Property(e => e.ApproveRate)
                    .HasColumnType("DATE")
                    .HasColumnName("APPROVE_RATE");
                entity.Property(e => e.ApproveUser)
                    .HasPrecision(6)
                    .HasColumnName("APPROVE_USER");
                entity.Property(e => e.BranchId)
                    .HasPrecision(5)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.BucketName)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BUCKET_NAME");
                entity.Property(e => e.DocumentName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DOCUMENT_NAME");
                entity.Property(e => e.EnterUser)
                    .HasPrecision(6)
                    .HasColumnName("ENTER_USER");
                entity.Property(e => e.LoanNumber)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("LOAN_NUMBER");
                entity.Property(e => e.Path)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("PATH");
                entity.Property(e => e.RecommendDate)
                    .HasColumnType("DATE")
                    .HasColumnName("RECOMMEND_DATE");
                entity.Property(e => e.RecommendUser)
                    .HasPrecision(6)
                    .HasColumnName("RECOMMEND_USER");
                entity.Property(e => e.ReferanceId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("REFERANCE_ID");
                entity.Property(e => e.RequestDate)
                    .HasColumnType("DATE")
                    .HasColumnName("REQUEST_DATE");
                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");
            });

            modelBuilder.Entity<TransactionAll>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToView("TRANSACTION_ALL");

                entity.Property(e => e.AccountNo)
                    .HasPrecision(6)
                    .HasColumnName("ACCOUNT_NO");
                entity.Property(e => e.Amount)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("AMOUNT");
                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.Descr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("DESCR");
                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");
                entity.Property(e => e.RefId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("REF_ID");
                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");
                entity.Property(e => e.Tradt1)
                    .HasColumnType("DATE")
                    .HasColumnName("TRADT");
                entity.Property(e => e.TransId)
                    .HasPrecision(8)
                    .HasColumnName("TRANS_ID");
                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("TYPE");
            });
            modelBuilder.Entity<ViewRefidCustCash>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToView("VIEW_REFID_CUST_CASH");

                entity.Property(e => e.CustId)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ID");
                entity.Property(e => e.LoanBranchId)
                    .HasPrecision(4)
                    .HasColumnName("LOAN_BRANCH_ID");
                entity.Property(e => e.LoanNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("LOAN_NO");
                entity.Property(e => e.ModuleId)
                    .HasColumnType("NUMBER")
                    .HasColumnName("MODULE_ID");
            });
            modelBuilder.Entity<TransidDetail>(entity =>
            {
                entity.HasKey(e => new { e.BranchId, e.FirmId }).HasName("P_TRANSID_DETAIL");

                entity.ToTable("TRANSID_DETAIL");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");
                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");
                entity.Property(e => e.CashPay)
                    .HasPrecision(8)
                    .HasColumnName("CASH_PAY");
                entity.Property(e => e.CashPay1)
                    .HasPrecision(8)
                    .HasColumnName("CASH_PAY1");
                entity.Property(e => e.CashReceipt)
                    .HasPrecision(8)
                    .HasColumnName("CASH_RECEIPT");
                entity.Property(e => e.CashReceipt1)
                    .HasPrecision(8)
                    .HasColumnName("CASH_RECEIPT1");
                entity.Property(e => e.CustId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_ID");
                entity.Property(e => e.OtherCustId)
                    .HasPrecision(10)
                    .HasColumnName("OTHER_CUST_ID");
                entity.Property(e => e.STransid)
                    .HasPrecision(8)
                    .HasColumnName("S_TRANSID");
                entity.Property(e => e.SubsidaryPay)
                    .HasPrecision(8)
                    .HasColumnName("SUBSIDARY_PAY");
                entity.Property(e => e.SubsidaryReceipt)
                    .HasPrecision(8)
                    .HasColumnName("SUBSIDARY_RECEIPT");
                entity.Property(e => e.TransferPay)
                    .HasPrecision(8)
                    .HasColumnName("TRANSFER_PAY");
                entity.Property(e => e.TransferReceipt)
                    .HasPrecision(8)
                    .HasColumnName("TRANSFER_RECEIPT");
                entity.Property(e => e.Transno)
                    .HasPrecision(8)
                    .HasColumnName("TRANSNO");
                entity.Property(e => e.VouchId)
                    .HasPrecision(8)
                    .HasColumnName("VOUCH_ID");
            });

            modelBuilder.HasSequence("ACC_SEQ").IsCyclic();

            modelBuilder.HasSequence("AUDIT_ID_SEQ");

            modelBuilder.HasSequence("CIRCULAR_SEQ").IsCyclic();

            modelBuilder.HasSequence("CLIENT_SEQ");

            modelBuilder.HasSequence("COLL_SEQ").IsCyclic();

            modelBuilder.HasSequence("CUST_CODE");

            modelBuilder.HasSequence("DEBALLOTNO_SEQ");

            modelBuilder.HasSequence("DOOSTEP_CUSTID");

            modelBuilder.HasSequence("DOOSTEP_REQID");

            modelBuilder.HasSequence("EMAIL_SEQ");

            modelBuilder.HasSequence("ENTITY_ID_SEQ");

            modelBuilder.HasSequence("J_LEAVE");

            modelBuilder.HasSequence("MACARE_ACC_ENTRY_TEMP_ID");

            modelBuilder.HasSequence("MACARE_ACC_TRAN_UNIQUE_ID");

            modelBuilder.HasSequence("MACARE_API_REQ_LOG_ID");

            modelBuilder.HasSequence("MACARE_API_USER_ID");

            modelBuilder.HasSequence("MAFOUND_ACC_ENTRY_TEMP_ID");

            modelBuilder.HasSequence("MAFOUND_ACC_TRAN_UNIQUE_ID");

            modelBuilder.HasSequence("MAFOUND_API_EXCEPTION_ID");

            modelBuilder.HasSequence("MAFOUND_API_REQ_LOG_ID");

            modelBuilder.HasSequence("MAFOUND_API_USER_ID");

            modelBuilder.HasSequence("MAIL_CALENDAR_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ_TEMP").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MB_ACCESSOVERRIDE_ID");

            modelBuilder.HasSequence("MB_FORMACCESS_ID");

            modelBuilder.HasSequence("MB_PASSGENID");

            modelBuilder.HasSequence("MB_ROLEID_SEQ");

            modelBuilder.HasSequence("MB_SESSION_ID_SEQ");

            modelBuilder.HasSequence("MB_USERID");

            modelBuilder.HasSequence("MICROSOFTSEQDTPROPERTIES");

            modelBuilder.HasSequence("ONE_SEQ");

            modelBuilder.HasSequence("ORACLESEQCOUNT");

            modelBuilder.HasSequence("PLEDGE_SEQ").IsCyclic();

            modelBuilder.HasSequence("PLSQL_PROFILER_RUNNUMBER");

            modelBuilder.HasSequence("PRECLOSURESERIES");

            modelBuilder.HasSequence("QA_DEFFECT_IDS").IncrementsBy(-1020);

            modelBuilder.HasSequence("QA_MEDIAFILEID_SEQ").IsCyclic();

            modelBuilder.HasSequence("REGISTER_SEQ");

            modelBuilder.HasSequence("RENT_MABEN");

            modelBuilder.HasSequence("RENT_TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("REP_SEQ").IsCyclic();

            modelBuilder.HasSequence("RT_ID");

            modelBuilder.HasSequence("SECURITY_MEM").IsCyclic();

            modelBuilder.HasSequence("SEQ_ACC1");

            modelBuilder.HasSequence("SEQ_BAL1");

            modelBuilder.HasSequence("SEQ_BUG_LOG_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACK_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACKING");

            modelBuilder.HasSequence("SEQ_CASH_P");

            modelBuilder.HasSequence("SEQ_CASH1");

            modelBuilder.HasSequence("SEQ_CRB_APPID");

            modelBuilder.HasSequence("SEQ_CRB_ID");

            modelBuilder.HasSequence("SEQ_CRB_RECCOMID");

            modelBuilder.HasSequence("SEQ_D_A");

            modelBuilder.HasSequence("SEQ_DAILY_WORK_TRACK");

            modelBuilder.HasSequence("SEQ_DELAY_ID");

            modelBuilder.HasSequence("SEQ_DOCTORDTL");

            modelBuilder.HasSequence("SEQ_FEEDBACK_ID");

            modelBuilder.HasSequence("SEQ_FUND");

            modelBuilder.HasSequence("SEQ_INSU_COM_ID");

            modelBuilder.HasSequence("SEQ_INV");

            modelBuilder.HasSequence("SEQ_IP_ID");

            modelBuilder.HasSequence("SEQ_ITEM_ID");

            modelBuilder.HasSequence("SEQ_ITPROJECT_ERRORID");

            modelBuilder.HasSequence("SEQ_MB_FORMID");

            modelBuilder.HasSequence("SEQ_MB_SESSION_ID");

            modelBuilder.HasSequence("SEQ_NEW_FA");

            modelBuilder.HasSequence("SEQ_POLU_ID");

            modelBuilder.HasSequence("SEQ_PRE_CUSTID");

            modelBuilder.HasSequence("SEQ_PRE_CUSTID_KYC").IsCyclic();

            modelBuilder.HasSequence("SEQ_PRE_CUSTID1");

            modelBuilder.HasSequence("SEQ_PROJECT_ID");

            modelBuilder.HasSequence("SEQ_PWA_ID");

            modelBuilder.HasSequence("SEQ_REF1");

            modelBuilder.HasSequence("SEQ_RENT_AGREE");

            modelBuilder.HasSequence("SEQ_RSL_NPA_VIG_ID");

            modelBuilder.HasSequence("SEQ_SERVICE_DOC");

            modelBuilder.HasSequence("SEQ_SERVICE_ID");

            modelBuilder.HasSequence("SEQ_SUB_TASK");

            modelBuilder.HasSequence("SEQ_TAX").IsCyclic();

            modelBuilder.HasSequence("SEQ_TAX_NOTICE");

            modelBuilder.HasSequence("SEQ_TEMPID");

            modelBuilder.HasSequence("SEQ_TRACKER_ID");

            modelBuilder.HasSequence("SEQ_TRANSACTION_ID");

            modelBuilder.HasSequence("SEQ_TSK");

            modelBuilder.HasSequence("SEQ_UNIQ_ID");

            modelBuilder.HasSequence("SEQ_VIGILANCE");

            modelBuilder.HasSequence("SEQ_VIGILANCE_SR_NO");

            modelBuilder.HasSequence("SEQ_VIGILANCE_VISIT");

            modelBuilder.HasSequence("SEQ1").IsCyclic();

            modelBuilder.HasSequence("TASKMGMT_MEMBER_ALLOCATION_ID");

            modelBuilder.HasSequence("TASKMGMT_PROJECT_ID");

            modelBuilder.HasSequence("TASKMGMT_SESSION_ID");

            modelBuilder.HasSequence("TASKMGMT_TASK_ID");

            modelBuilder.HasSequence("TASKMGMT_USER_ID");

            modelBuilder.HasSequence("TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("TEAM_ID_SEQ");

            modelBuilder.HasSequence("TEMP_SEQ");

            modelBuilder.HasSequence("TESTSEQ");

            modelBuilder.HasSequence("TRUSTEESERIES");

            modelBuilder.HasSequence("TYPE_ID_SEQ");

            modelBuilder.HasSequence("VAPT_ASSIGNED_ID_SEQ").IsCyclic();

            modelBuilder.HasSequence("VAPT_ISSUE_ID_SEQ");

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
