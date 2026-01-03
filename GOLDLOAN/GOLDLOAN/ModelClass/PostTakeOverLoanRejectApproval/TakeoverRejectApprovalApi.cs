using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.DateFormat;
using MACOM.Contracts.Model;
using MACOM.Contracts;
using MACOM.Integrations;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace GOLDLOAN.ModelClass.PostTakeOverLoanRejectApproval
{
    public class TakeoverRejectApprovalApi : BaseApi
    {
        public TakeoverRejectApprovalData Data { get; set; }

        ResponseData responseData = new ResponseData();
        LoanNo loan_No = new LoanNo();

        public ResponseData takeoverLoan(DbContext[] db)
        {
            return takeoverLoanreqappr(db);
        }

        public ResponseData takeoverLoanreqappr(DbContext[] db)
        {
            try
            {
                string _clientID = Guid.NewGuid().ToString();

                SublegerClient _subLedgerClient = new SublegerClient(_clientID, "10.192.5.44:19092");

                SubledgerRequest _subLedgerRequest = new SubledgerRequest();

                ModelContext GlModelContext = (ModelContext)db[0];
                var takeoverloanmst = GlModelContext.TakeoverloanMsts.Where(x => /*x.BranchId == _cache.BranchId && */x.FirmId == _cache.FirmId && x.LoanNo == Data.LoanNumber && x.StatusId == 2).SingleOrDefault();
                if (takeoverloanmst != null) {
                    if (takeoverloanmst.RecomendId == _cache.UserId)
                    {
                        responseData.responseCode = 404;
                        var JsonString = JsonSerializer.Serialize(new { status = "The maker and the checker are not the same" });
                        responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                        return responseData;
                    }
                }
               
                var takeoverminio = GlModelContext.TakeoverUploads.Where(x => x.LoanNumber == takeoverloanmst.CustId && x.StatusId == 2).OrderByDescending(x=> x.RequestDate).FirstOrDefault();

                if (Data.Flag == 1) // Reject Case in Approval side
                {
                    takeoverloanmst.StatusId = 10;
                    if (takeoverminio != null)
                    {
                        takeoverminio.StatusId = 10;
                    }
                    GlModelContext.SaveChanges();
                    takeoverloanmst.ReturnReason = Data.Reason;
                    takeoverloanmst.ApprovedId = _cache.UserId;
                    takeoverloanmst.ApprovedDt = DateFunctions.sysdatewithouttime(GlModelContext);

                    Console.WriteLine("Rejected Successfully");
                    responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(new { status = "Rejected Successfully" });
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;
                }

                if (Data.Flag == 2) // Take Over Loan Approval
                {
                    var transid = loanReversalFunction.getvoucherid(_cache.FirmId, _cache.BranchId, GlModelContext);
                    if (takeoverloanmst != null && takeoverminio!=null)
                    {
                        //balance checking is not checked ...cash account : 33000

                        takeoverloanmst.StatusId = 3;
                        takeoverminio.StatusId = 3;
                        takeoverloanmst.ApprovedId = _cache.UserId;
                        takeoverloanmst.ApprovedDt = DateFunctions.sysdatewithouttime(GlModelContext);
                        var takeoverconfirmation= GlModelContext.TakeoverConfirmationDtls.Where(x=>x.Loanno==Data.LoanNumber).FirstOrDefault();
                        if (takeoverconfirmation.Cash > 0 && Data.IMPSAmount==0)
                        {
                            
                           

                            _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                            _subLedgerRequest.Header.MessageId = loan_No.MessageId(GlModelContext);

                            _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                            _subLedgerRequest.Header.Subject = "Installment"; //Subject;
                            _subLedgerRequest.DocumentDetail.FirmId = (short)takeoverloanmst.FirmId; //FirmId;
                            _subLedgerRequest.DocumentDetail.BranchId =(short) takeoverloanmst.BranchId;
                            _subLedgerRequest.DocumentDetail.ModuleId = 28;
                            _subLedgerRequest.DocumentDetail.DocumentId = takeoverloanmst.LoanNo;
                            _subLedgerRequest.DocumentDetail.CustomerId = takeoverloanmst.CustId;
                            _subLedgerRequest.DocumentDetail.CustomerName = takeoverloanmst.CustName;
                            _subLedgerRequest.DocumentDetail.UserId = _cache.UserId;

                            _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                            _subLedgerRequest.AccountingVoucher.Narration = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo;
                           



                                var accountEntry1 = new AccountingEntry
                                {
                                    ModuleId = 1, //(short)cacheDetails.ModuleId,
                                    AccountNo = 33000,//33000
                                    Type = EntryTypes.C,
                                    Amount = (long) takeoverconfirmation.Cash,
                                    TransactionMode = TransactionModes.CS,
                                    Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo,
                                    ContraNo = 34401,//40500
                                    SegmentId = 1,
                                    BranchId =(short) takeoverloanmst.BranchId,
                                    ReferenceId = takeoverloanmst.LoanNo,

                                };
                                var accountEntry2 = new AccountingEntry
                                {
                                    ModuleId = 1,//(short)cacheDetails.ModuleId,
                                    AccountNo = 34401,//33000
                                    Type = EntryTypes.D,
                                    Amount = (long)takeoverconfirmation.Cash,
                                    TransactionMode = TransactionModes.CS,
                                    Description = "TAKEOVER" + takeoverloanmst.LoanNo,
                                    ContraNo = 33000,//40500
                                    SegmentId = 1,
                                    BranchId =(short) takeoverloanmst.BranchId,
                                    ReferenceId = takeoverloanmst.LoanNo,
                                    
                                };
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);


                            //if (_cache.BranchId != takeoverloanmst.BranchId)
                            //{
                                //var accountEntry3 = new AccountingEntry
                                //{
                                //    ModuleId = 1,//(short)cacheDetails.ModuleId,
                                //    AccountNo = 33000,//33000
                                //    Type = EntryTypes.D,
                                //    Amount = installment.Amount,
                                //    TransactionMode = TransactionModes.CS,
                                //    Description = installment.Descr,
                                //    ContraNo = 31003,//40500
                                //    SegmentId = 1,
                                //    BranchId = (short)cacheDetails.BranchId,
                                //    ReferenceId = installment.DepositId,

                                //};
                                //var accountEntry4 = new AccountingEntry
                                //{
                                //    ModuleId = 1,// (short)cacheDetails.ModuleId,
                                //    AccountNo = 31003,//33000
                                //    Type = EntryTypes.C,
                                //    Amount = installment.Amount,
                                //    TransactionMode = TransactionModes.CS,
                                //    Description = installment.Descr,
                                //    ContraNo = 33000,//40500
                                //    SegmentId = 1,
                                //    //branchid must insert
                                //    BranchId = (short)cacheDetails.BranchId,
                                //    ReferenceId = installment.DepositId,

                                //};

                                //var accountEntry5 = new AccountingEntry
                                //{
                                //    ModuleId = 1,// (short)cacheDetails.ModuleId,
                                //    AccountNo = 31003,//33000
                                //    Type = EntryTypes.D,
                                //    Amount = installment.Amount,
                                //    TransactionMode = TransactionModes.CS,
                                //    Description = installment.Descr,
                                //    ContraNo = 40504,//40500
                                //    SegmentId = 1,
                                //    //branchid must insert
                                //    BranchId = rdMaster.BranchId,
                                //    ReferenceId = installment.DepositId,
                                //};


                                //var accountEntry6 = new AccountingEntry
                                //{
                                //    ModuleId = 3, // (short)cacheDetails.ModuleId,
                                //    AccountNo = 40504,//33000
                                //    Type = EntryTypes.C,
                                //    Amount = installment.Amount,
                                //    TransactionMode = TransactionModes.CS,
                                //    Description = installment.Descr,
                                //    ContraNo = 31003,//40500
                                //    SegmentId = 1,
                                //    BranchId = rdMaster.BranchId,
                                //    ReferenceId = installment.DepositId,
                                //};

                                //_subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                                //_subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                                //_subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                                //_subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);



                            //}


                            _subLedgerRequest.AccountingVoucher.Amount = (long)takeoverconfirmation.Cash;
                            _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                            _subLedgerRequest.AccountingVoucher.ReferenceNo = transid;
                            _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                            _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CASH;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                            //_subLedgerRequest.AccountingVoucher.TransferDetail.ModuleId = TransferDetailModuleId;
                                                                                                       //_subLedgerRequest.AccountingVoucher.
                            string transactionMessage = _subLedgerRequest.ToString();


                            _subLedgerClient.PostMessage(transactionMessage);




                        }


                        if (Data.IMPSAmount > 0 && takeoverconfirmation.Cash == 0)
                        {
                            var takeOverConfirmationdetail = GlModelContext.TakeoverConfirmationDtls.Where(x => x.Loanno == Data.LoanNumber).SingleOrDefault();
                            takeOverConfirmationdetail.ImpsTransferAmt = (long)Data.IMPSAmount;



                            _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;
                            _subLedgerRequest.Header.MessageId = loan_No.MessageId(GlModelContext); //unique number generator//MessageId;

                            _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                            _subLedgerRequest.Header.Subject = "Withdrawal"; //Subject;
                            _subLedgerRequest.DocumentDetail.FirmId = (short)takeoverloanmst.FirmId; //FirmId;
                            _subLedgerRequest.DocumentDetail.BranchId = (short)takeoverloanmst.BranchId;
                            _subLedgerRequest.DocumentDetail.ModuleId = takeoverloanmst.ModuleId;
                            _subLedgerRequest.DocumentDetail.DocumentId = takeoverloanmst.LoanNo;
                            _subLedgerRequest.DocumentDetail.CustomerId = takeoverloanmst.CustId;
                            _subLedgerRequest.DocumentDetail.CustomerName = takeoverloanmst.CustName;
                            _subLedgerRequest.DocumentDetail.UserId = _cache.UserType.ToLower() == "customer" ? "online" : _cache.UserId;
                            // _subLedgerRequest.Notification.SmsBatch.sms.Add(Sms);
                            // _subLedgerRequest.Notification.NotificationType = MACOM.Contracts.NotificationTypes.SMS;//(MACOM.Contracts.Model.NotificationTypes)NotificationType;   //SMS=0   MAIL=1
                            _subLedgerRequest.AccountingVoucher.TransferDetail.ModuleId = (short)takeoverloanmst.ModuleId;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.AccountNo = takeoverloanmst.BenenficiaryAccount;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.IFSC = takeoverloanmst.IfscCode;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.Type = OutwardTransferTypes.Bank;
                            _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                            _subLedgerRequest.AccountingVoucher.Narration = "BEING - " + "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo;

                            var accountEntry1 = new AccountingEntry
                            {
                                ModuleId = 1,
                                AccountNo = 34401,
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount = (long)Data.IMPSAmount,
                                TransactionMode = TransactionModes.TR,
                                Description = "TAKEOVER LN" + takeoverloanmst.LoanNo,
                                ContraNo = 31024,
                                SegmentId = 1,
                                BranchId = (short)takeoverloanmst.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };
                            var accountEntry2 = new AccountingEntry
                            {
                                ModuleId = 1,// (short)cacheDetails.ModuleId,
                                AccountNo = 31024,
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = (long)Data.IMPSAmount,
                                TransactionMode = TransactionModes.TR,
                                Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo,
                                ContraNo = 34401,
                                SegmentId = 1,
                                BranchId = (short)takeoverloanmst.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };

                            var accountEntry3 = new AccountingEntry
                            {
                                ModuleId = 1,// (short)cacheDetails.ModuleId,
                                AccountNo = 31025,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = (long)Data.IMPSAmount,
                                TransactionMode = TransactionModes.TR,
                                Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo,
                                ContraNo = 31024,//40500
                                SegmentId = 1,
                                //branchid must insert
                                BranchId = (short) _cache.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };


                            var accountEntry4 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 31024,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount = (long)Data.IMPSAmount,
                                TransactionMode = TransactionModes.TR,
                                Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo,
                                ContraNo = 31025,
                                SegmentId = 1,
                                BranchId = (short)_cache.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };

                          

                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);



                            _subLedgerRequest.AccountingVoucher.Amount = (long)Data.IMPSAmount;
                            _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                            _subLedgerRequest.AccountingVoucher.ReferenceNo = transid;
                            _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                            _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.Bank;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay

                            string transactionMessage = _subLedgerRequest.ToString();

                            Console.WriteLine(transactionMessage);

                            _subLedgerClient.PostMessage(transactionMessage);



                        }



                        if (Data.IMPSAmount > 0 && takeoverconfirmation.Cash > 0)
                        {
                            var takeOverConfirmationdetail = GlModelContext.TakeoverConfirmationDtls.Where(x => x.Loanno == Data.LoanNumber).SingleOrDefault();
                            takeOverConfirmationdetail.ImpsTransferAmt = (long)Data.IMPSAmount;


                            _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                            _subLedgerRequest.Header.MessageId = loan_No.MessageId(GlModelContext);


                            _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                            _subLedgerRequest.Header.Subject = "Withdrawal"; //Subject;
                            _subLedgerRequest.DocumentDetail.FirmId =(short) takeoverloanmst.FirmId; //FirmId;
                            _subLedgerRequest.DocumentDetail.BranchId = (short)takeoverloanmst.BranchId;
                            _subLedgerRequest.DocumentDetail.ModuleId = takeoverloanmst.ModuleId;
                            _subLedgerRequest.DocumentDetail.DocumentId = takeoverloanmst.LoanNo;
                            _subLedgerRequest.DocumentDetail.CustomerId = takeoverloanmst.CustId;
                            _subLedgerRequest.DocumentDetail.CustomerName = takeoverloanmst.CustName;
                            _subLedgerRequest.DocumentDetail.UserId = _cache.UserType.ToLower() == "customer" ? "online" : _cache.UserId;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.ModuleId = (short)takeoverloanmst.ModuleId;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.AccountNo = takeoverloanmst.BenenficiaryAccount;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.IFSC = takeoverloanmst.IfscCode;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.Type = OutwardTransferTypes.Bank;
                            _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                            _subLedgerRequest.AccountingVoucher.Narration = "BEING - " + "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo;

                            var accountEntry1 = new AccountingEntry
                            {
                                ModuleId = 1,//(short)cacheDetails.ModuleId,
                                AccountNo = 33000,
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = (long)takeoverconfirmation.Cash,
                                TransactionMode = TransactionModes.CS,
                                Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION " + takeoverloanmst.LoanNo,
                                ContraNo = 34401,
                                SegmentId = 1,
                                BranchId = (short)takeoverloanmst.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };
                            var accountEntry2 = new AccountingEntry
                            {
                                ModuleId = 1,// (short)cacheDetails.ModuleId,
                                AccountNo = 34401,
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount = (long)Data.IMPSAmount+ (long)takeoverconfirmation.Cash,
                                TransactionMode = TransactionModes.TR,
                                Description = "TAKE OVER " + takeoverloanmst.LoanNo,
                                ContraNo = 33000,
                                SegmentId = 1,
                                BranchId = (short)takeoverloanmst.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };

                            var accountEntry3 = new AccountingEntry
                            {
                                ModuleId = 1,// (short)cacheDetails.ModuleId,
                                AccountNo = 31025,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = (long)Data.IMPSAmount,
                                TransactionMode = TransactionModes.TR,
                                Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION " + takeoverloanmst.LoanNo,
                                ContraNo = 31024,//40500
                                SegmentId = 1,
                                //branchid must insert
                                BranchId = (short)_cache.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };


                            var accountEntry4 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 31024,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount = (long)Data.IMPSAmount,
                                TransactionMode = TransactionModes.TR,
                                Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION " + takeoverloanmst.LoanNo,
                                ContraNo = 31025,
                                SegmentId = 1,
                                BranchId = (short)_cache.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };

                            var accountEntry5 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 31024,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = (long)Data.IMPSAmount,
                                TransactionMode = TransactionModes.TR,
                                Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION " + takeoverloanmst.LoanNo,
                                ContraNo = 34401,
                                SegmentId = 1,
                                BranchId = (short)takeoverloanmst.BranchId,
                                ReferenceId = takeoverloanmst.LoanNo,
                            };



                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);



                            _subLedgerRequest.AccountingVoucher.Amount = (long)Data.IMPSAmount;
                            _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                            _subLedgerRequest.AccountingVoucher.ReferenceNo = transid;
                            _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                            _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CashAndBank;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay

                            string transactionMessage = _subLedgerRequest.ToString();

                            Console.WriteLine(transactionMessage);

                            _subLedgerClient.PostMessage(transactionMessage);





                        }

                        //IMPS AND CASH ACCOUNTS ENTRY

                        GlModelContext.SaveChanges();
                        
                    }

                    Console.WriteLine("Confirmed Successfully");
                    responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(new { status = "Confirmed Successfully" });
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;

                }

                Console.WriteLine("Wrong Flag");
                responseData.responseCode = 200;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Wrong Flag" });
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return responseData;
            }
            
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                responseData.responseCode = 400;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Something went wrong" });
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return responseData;
            }
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = takeoverLoan(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<TakeoverRejectApprovalData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }

    }
}
