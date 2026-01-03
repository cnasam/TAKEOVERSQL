using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.AmountChecking;
using GOLDLOAN.ModelClass.DateFormat;
using GOLDLOAN.ModelClass.PostTakeOverLoanRejectApproval;
using MACOM.Contracts;
using MACOM.Contracts.Model;
using MACOM.Integrations;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.PostLoanReversal
{
    public class PostLoanReversalApi : BaseApi
    {
        public PostLoanReversalData Data { get; set; }
        ResponseData responseData = new ResponseData();
        LoanNo loan_No=new LoanNo();

        public ResponseData loanreversal(DbContext[] db)
        {
            return loanreversalapi(db);
        }

        public ResponseData loanreversalapi(DbContext[] db)
        {
            try
            {

                string _clientID = Guid.NewGuid().ToString();

                SublegerClient _subLedgerClient = new SublegerClient(_clientID, "10.192.5.44:19092");

                SubledgerRequest _subLedgerRequest = new SubledgerRequest();


                ModelContext Glmodelcontext = new ModelContext();

                var totalloanamount = Data.loanincash + Data.loaninimps ;

                if (Data.balanceamount == 0)
                {
                    Console.WriteLine("balance amount is zero");
                    responseData.responseCode = 404;
                    var message = new { status = "Balance amount is zero" };
                    var JsonString = JsonSerializer.Serialize(message);
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;
                }

                //else if (totalloanamount != Data.totalloanamount)
                //{
                //    Console.WriteLine("Loan amount is not equal");
                //    responseData.responseCode = 404;
                //    var message = new { status = "Loan amount is not equal" };
                //    var JsonString = JsonSerializer.Serialize(message);
                //    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                //    return responseData;
                //}


                var length = Data.returnreason.Count();

                if (length <= 500)
                {
                    var takeoverloanmst = Glmodelcontext.TakeoverloanMsts.Where(x => x.LoanNo == Data.Loannumber).SingleOrDefault();
                    takeoverloanmst.StatusId = 0;
                    takeoverloanmst.ReturnedAmt = Data.balanceamount;
                    takeoverloanmst.ReturnedDt = DateFunctions.sysdatewithtime(Glmodelcontext);
                    takeoverloanmst.ReturnedBy = _cache.UserId;
                    takeoverloanmst.ReturnReason = Data.returnreason;

                    
                    var transid = loanReversalFunction.getvoucherid(_cache.FirmId, _cache.BranchId, Glmodelcontext);
                    if (Data.loanincash >0 && Data.loaninimps ==0) 
                    {

                        _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;
                        _subLedgerRequest.Header.MessageId = loan_No.MessageId(Glmodelcontext);  


                        _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                        _subLedgerRequest.Header.Subject = "Installment"; //Subject;
                        _subLedgerRequest.DocumentDetail.FirmId = (short)takeoverloanmst.FirmId; //FirmId;
                        _subLedgerRequest.DocumentDetail.BranchId = (short)takeoverloanmst.BranchId;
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
                            Type = EntryTypes.D,
                            Amount = (long)Data.loanincash,
                            TransactionMode = TransactionModes.CS,
                            Description = "AMOUNT PAID TAKE OVER LOAN SETTLEMENT " + takeoverloanmst.LoanNo,
                            ContraNo = 34401,//40500
                            SegmentId = 1,
                            BranchId = (short)takeoverloanmst.BranchId,
                            ReferenceId = takeoverloanmst.LoanNo,

                        };
                        var accountEntry2 = new AccountingEntry
                        {
                            ModuleId = 7,//(short)cacheDetails.ModuleId,
                            AccountNo = 34401,//33000
                            Type = EntryTypes.C,
                            Amount = (long)Data.loanincash,
                            TransactionMode = TransactionModes.TR,
                            Description = "TAKEOVER LN SETTLEMENT " + takeoverloanmst.LoanNo,
                            ContraNo = 33000,//40500
                            SegmentId = 1,
                            BranchId = (short)takeoverloanmst.BranchId,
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


                        _subLedgerRequest.AccountingVoucher.Amount = (long)Data.loanincash;
                        _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                        _subLedgerRequest.AccountingVoucher.ReferenceNo = transid;
                        _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Receipt;  //Enum
                        _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CASH;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                        //_subLedgerRequest.AccountingVoucher.TransferDetail.ModuleId = TransferDetailModuleId;
                                                                                                        //_subLedgerRequest.AccountingVoucher.TransferDetail.IFSC = TransferDetailIfsc;
                                                                                                        //_subLedgerRequest.AccountingVoucher.TransferDetail.AccountNo = TransferDetailAccountNo;
                                                                                                        
                        string transactionMessage = _subLedgerRequest.ToString();




                        _subLedgerClient.PostMessage(transactionMessage);

                    }

                    if (Data.loanincash == 0 && Data.loaninimps > 0)
                    {

                       


                        _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;
                                                                     //
                        _subLedgerRequest.Header.MessageId = loan_No.MessageId(Glmodelcontext); //unique number generator//MessageId;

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
                            ModuleId = 1,//(short)cacheDetails.ModuleId,
                            AccountNo = 34401,
                            SubAccountNo = 0,
                            Type = EntryTypes.C,
                            Amount = (long)Data.loaninimps,
                            TransactionMode = TransactionModes.TR,
                            Description = "TAKEOVER LN SETTLEMENT " + takeoverloanmst.LoanNo,
                            ContraNo = 32100,
                            SegmentId = 1,
                            BranchId = (short)takeoverloanmst.BranchId,
                            ReferenceId = takeoverloanmst.LoanNo,
                        };
                        var accountEntry2 = new AccountingEntry
                        {
                            ModuleId = 1,// (short)cacheDetails.ModuleId,
                            AccountNo = 32100,
                            SubAccountNo = 0,
                            Type = EntryTypes.D,
                            Amount = (long)Data.loaninimps,
                            TransactionMode = TransactionModes.CH,
                            Description = "AMOUNT PAID TAKE OVER LOAN SETTLEMENT " + takeoverloanmst.LoanNo,
                            ContraNo = 34401,
                            SegmentId = 1,
                            BranchId = (short)takeoverloanmst.BranchId,
                            ReferenceId = takeoverloanmst.LoanNo,
                        };

                       



                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                       



                        _subLedgerRequest.AccountingVoucher.Amount = (long)Data.loaninimps;
                        _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                        _subLedgerRequest.AccountingVoucher.ReferenceNo = transid;
                        _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                        _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.Bank;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay

                        string transactionMessage = _subLedgerRequest.ToString();

                        Console.WriteLine(transactionMessage);

                        _subLedgerClient.PostMessage(transactionMessage);


                    }

                    if (Data.loanincash > 0 && Data.loaninimps > 0)
                    {

                        _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  


                        _subLedgerRequest.Header.MessageId = loan_No.MessageId(Glmodelcontext);

                        _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                        _subLedgerRequest.Header.Subject = "Withdrawal"; //Subject;
                        _subLedgerRequest.DocumentDetail.FirmId = (short)takeoverloanmst.FirmId; //FirmId;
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
                            AccountNo = 34401,
                            SubAccountNo = 0,
                            Type = EntryTypes.C,
                            Amount = (long)Data.loanincash+ (long)Data.loaninimps,
                            TransactionMode = TransactionModes.TR,
                            Description = "TAKE OVER LOAN SETTLEMENT " + takeoverloanmst.LoanNo,
                            ContraNo = 0,
                            SegmentId = 1,
                            BranchId = (short)takeoverloanmst.BranchId,
                            ReferenceId = takeoverloanmst.LoanNo,
                        };
                        var accountEntry2 = new AccountingEntry
                        {
                            ModuleId = 1,// (short)cacheDetails.ModuleId,
                            AccountNo = 33000,
                            SubAccountNo = 0,
                            Type = EntryTypes.D,
                            Amount = (long)Data.loanincash,
                            TransactionMode = TransactionModes.CS,
                            Description = "AMOUNT PAID TAKE OVER LOAN SETTLEMENT " + takeoverloanmst.LoanNo,
                            ContraNo = 34401,
                            SegmentId = 1,
                            BranchId = (short)takeoverloanmst.BranchId,
                            ReferenceId = takeoverloanmst.LoanNo,
                        };

                        var accountEntry3 = new AccountingEntry
                        {
                            ModuleId = 1,// (short)cacheDetails.ModuleId,
                            AccountNo = 32100,//33000
                            SubAccountNo = 0,
                            Type = EntryTypes.D,
                            Amount = (long)Data.loaninimps,
                            TransactionMode = TransactionModes.CH,
                            Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION " + takeoverloanmst.LoanNo,
                            ContraNo = 34401,//40500
                            SegmentId = 1,
                            //branchid must insert
                            BranchId = (short)_cache.BranchId,
                            ReferenceId = takeoverloanmst.LoanNo,
                        };


                        //var accountEntry4 = new AccountingEntry
                        //{
                        //    ModuleId = 1, // (short)cacheDetails.ModuleId,
                        //    AccountNo = 31024,//33000
                        //    SubAccountNo = 0,
                        //    Type = EntryTypes.D,
                        //    Amount = (long)Data.IMPSAmount,
                        //    TransactionMode = TransactionModes.TR,
                        //    Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo,
                        //    ContraNo = 34401,
                        //    SegmentId = 1,
                        //    BranchId = (short)_cache.BranchId,
                        //    ReferenceId = takeoverloanmst.LoanNo,
                        //};

                        //var accountEntry5 = new AccountingEntry
                        //{
                        //    ModuleId = 1, // (short)cacheDetails.ModuleId,
                        //    AccountNo = 31024,//33000
                        //    SubAccountNo = 0,
                        //    Type = EntryTypes.C,
                        //    Amount = (long)Data.IMPSAmount,
                        //    TransactionMode = TransactionModes.TR,
                        //    Description = "AMOUNT PAID TAKE OVER LOAN CONFIRMATION" + takeoverloanmst.LoanNo,
                        //    ContraNo = 34401,
                        //    SegmentId = 1,
                        //    BranchId = (short)takeoverloanmst.BranchId,
                        //    ReferenceId = takeoverloanmst.LoanNo,
                        //};



                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);



                        _subLedgerRequest.AccountingVoucher.Amount = (long)Data.loaninimps;
                        _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                        _subLedgerRequest.AccountingVoucher.ReferenceNo = transid;
                        _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                        _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CashAndBank;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay

                        string transactionMessage = _subLedgerRequest.ToString();

                        Console.WriteLine(transactionMessage);

                        _subLedgerClient.PostMessage(transactionMessage);


                    }

                    Glmodelcontext.SaveChanges();

                }
                else 
                {
                    Console.WriteLine("Reason cannot exceed 500 words");
                    responseData.responseCode = 200;
                    var message = new { status = "Reason cannot exceed 500 words" };
                    var JsonString = JsonSerializer.Serialize(message);
                    responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return responseData;
                }


                



                Console.WriteLine("Success");
                responseData.responseCode = 200;
                var JsonStrings = JsonSerializer.Serialize("Sucess");
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return responseData;


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                responseData.responseCode = 400;
                var message = new { status = "Something went wrong" };
                var JsonString = JsonSerializer.Serialize(message);
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return responseData;
            }
           
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = loanreversal(db);
            return Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PostLoanReversalData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
