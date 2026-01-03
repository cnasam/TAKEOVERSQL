

using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.CashLimitChecking;
using GOLDLOAN.ModelClass.DateFormat;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.PostTakeOverLoanRequest
{
    public class TakeoverLoanRequestApi : BaseApi
    {
        public TakeoverLoanRequestData Data { get; set; }
        ResponseData _response=new ResponseData();

        public ResponseData takeover(DbContext[] db)
        {
            return TakeoverRequest(db);
        }
        public ResponseData TakeoverRequest(DbContext[] db)
        {

            try
            {



                ModelContext glcontext = (ModelContext)db[0];
                //var pledge189count = glcontext.PledgeMs189s.Where(x => x.CustId == Data.custid && x.Fdate.Date <= DateFunctions.sysdatewithouttime(glcontext) && x.Tdate.Value.Date >= DateFunctions.sysdatewithouttime(glcontext)).Count();
                
                ///* system date greater than fdate && sysdate leassthan tdate 
                // * then customerid is not under scrutiny.*/
                 

                //if (pledge189count == 1)
                //{
                //    Console.WriteLine("This customer id is under scrutiny");
                //    _response.responseCode = 200;
                //    var JsonStrings = JsonSerializer.Serialize(new { status = "This customer id is under scrutiny" });
                //    _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                //    return _response;
                //}

                //else
               // {
                    //var customerrequest = glcontext.TakeoverloanMsts.Where(x => x.BranchId == Data.branchid && x.CustId == Data.custid && x.RecomendDt.Value.Date== null && x.ApprovedDt.Value.Date==null && DateFunctions.sysdatewithouttime(glcontext) == x.TraDt.Date /*&& x.TakeoverAmt == Data.takeoveramount*/).Count();
                    var liststatus =new List <int>{1,2};
                    var customerrequest = glcontext.TakeoverloanMsts.Where(x => x.BranchId == Data.branchid && x.CustId == Data.custid && x.TraDt.Date == DateFunctions.sysdatewithouttime(glcontext) && liststatus.Contains((int)x.StatusId)).Count();

                if (customerrequest != 0)
                {
                    Console.WriteLine("Loan is already taken");
                    _response.responseCode = 200;
                    var JsonStrings = JsonSerializer.Serialize(new { status = "Loan Is Already Taken" });
                    _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                    return _response;
                }



                var panlimit = glcontext.GeneralParameters.Where(x => x.ModuleId == _cache.ModuleId
                                                             && x.ParmtrId == 99
                                                             && x.FirmId == _cache.FirmId).Select(x => x.ParmtrValue).SingleOrDefault();


                var PledgeValueamt = (from cu in glcontext.CusTrans
                                      join pm in glcontext.PledgeMasters on cu.PledgeNo equals pm.PledgeNo
                                      join ps in glcontext.PledgeStatuses on pm.PledgeNo equals ps.PledgeNo
                                      where pm.FirmId == _cache.FirmId && pm.CustId == Data.custid && ps.StatusId != 0
                                      select cu.Type == "D" ? cu.Amount : cu.Amount * -1).Sum();

                var totPledgeValue = PledgeValueamt + Data.Cash + Data.Transfer;

                var pan = glcontext.CustomerDetails.Where(x => x.CustId == Data.custid && x.Pan != null && (x.Pan).Length == 10).Select(x => x.CustId).ToList();

                //  var pancnt = glcontext.CustomerDetails.Where(t => t.CustId == Data.CustomerId).Select(t => t.Pan).FirstOrDefault();

                if (pan.Count == 0)
                {
                    if (totPledgeValue >= Convert.ToDecimal(panlimit))
                    {
                        //--check approved or not(requested - blocked--1, approved--unblock--2)

                        var blocks = glcontext.TblPanCardBlocks.Where(t => t.CustId == Data.custid).ToList();
                        if (blocks.Count > 0)
                        {
                            var pancard = glcontext.TblPanCardBlocks.Where(t => t.CustId == Data.custid
                                      && t.RequestedDt.Value.Date == DateFormat.DateFunctions.sysdatewithouttime(glcontext))
                                     .Select(t => t.Status).FirstOrDefault();
                            if (pancard == 1)
                            {

                                var message = "This customer is in Block Removal Request List, Please contact HO to Approve the request for removal of block ";

                                Console.WriteLine("This customer is in Block Removal Request List, Please contact HO to Approve the request for removal of block");
                                _response.responseCode = 404;
                                var Jsonstring = JsonSerializer.Serialize(new { status = message });
                                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                return _response;


                            }
                            else if (pancard == 3)
                            {


                                var message = "The request is rejected by HO ";

                                Console.WriteLine("The request is rejected by HO");
                                _response.responseCode = 404;
                                var Jsonstring = JsonSerializer.Serialize(new { status = message });
                                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                return _response;

                                //var message = new { status = "The request is rejected by HO" };
                                //Console.WriteLine("The request is rejected by HO");
                                //response.responseCode = 404;
                                //var Jsonstring = JsonSerializer.Serialize(message);
                                //response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                //return response;
                            }
                            else
                            {
                                var takeoverloanquotreq = new Takeoverloanquotreq
                                {
                                    PfirmId = Data.firmid,
                                    PbranchId = Data.branchid,
                                    PcustId = Data.custid,
                                    Banknm = Data.Banknm,
                                    Totalwt = Convert.ToDecimal(Data.totalwt),
                                    LoanAmt = Convert.ToDecimal(Data.loanamt),
                                    AmtOur = Convert.ToDecimal(Data.amtour),
                                    TakeAmt = Convert.ToDecimal(Data.takeoveramount),
                                    Distance = Convert.ToDecimal(Data.distance),
                                    Transport = Convert.ToDecimal(Data.transport),
                                    Userid = string.Join("!", Data.userid, Data.ipaddress),
                                    // Userid= Data.userid,
                                    Vehicledtl = string.Join("%", Data.Transporttype, Data.vehiclenumber, Data.drivername, Data.emp1, Data.emp2),
                                    Bankdtl = Data.BankAddress,
                                    Bankaddress = Data.Bankdtl,//NBFC OR BANK
                                    Kyc = Convert.ToDecimal(Data.Kyc),
                                    Circular = Convert.ToDecimal(Data.Circular),
                                    Cash = Convert.ToDecimal(Data.Cash),
                                    Transfer = Convert.ToDecimal(Data.Transfer),
                                    Ifsccode = Data.Ifsccode,
                                    Beneficiaryname = Data.BeneficiaryName,
                                    Beneficiaryaccountno = Data.BeneficiaryAccountNo,
                                    Bankname = Data.BankName,
                                    TraDt = DateFunctions.sysdatewithtime(glcontext)


                                };
                                glcontext.Takeoverloanquotreqs.Add(takeoverloanquotreq);
                                Console.WriteLine("After takeoverloanquotreq");
                                // glcontext.SaveChanges();






                                var temploanno = LoanNo.LoanNumber(Data.firmid, Data.branchid, glcontext);
                                var countofrecords = glcontext.TransactionDetails.Where(x => x.RefId == temploanno && x.TraDt == DateFunctions.sysdatewithtime(glcontext)).Count();
                                if (countofrecords == 0)
                                {
                                    if (Data.Cash != 0)
                                    {
                                        //1,85,000//
                                        var cash_value = glcontext.CashTransactions.Where(x => x.FirmId == Data.firmid && x.Type == "C" && x.CustId == Data.custid && x.TraDt.Value.Date == DateFunctions.sysdatewithouttime(glcontext) && !(x.Descr.Contains("WRONG") || x.Descr.Contains("REV"))).Sum(x => (decimal?)x.Amount) ?? 0;



                                        var cashpayment = LoanNo.getexcesspayment(temploanno, Data.custid, Data.firmid, Data.Cash, cash_value, glcontext);

                                        if (cashpayment > 0)
                                        {
                                            Console.WriteLine("Cash limit Exceeded");
                                            _response.responseCode = 200;
                                            var JsonStrings = JsonSerializer.Serialize(new { status = "Cash limit Exceeded!" + " " + "The Exceed Amount is" + " " + cashpayment, flag = 1 });
                                            _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                                            return _response;
                                        }

                                    }

                                    var takeoverloanndtl = new TakeoverloanDtl
                                    {
                                        LoanNo = temploanno,
                                        BankName = Data.Banknm,
                                        TotalWt = Data.totalwt,
                                        TotalAmt = Data.loanamt,
                                        AmountOur = Data.amtour,
                                        Distance = (short)Data.distance,
                                        Transport = Data.transport.ToString(),
                                        TransportType = Data.Transporttype,
                                        TransportNo = Data.vehiclenumber,
                                        TransportDriver = Data.drivername,
                                        CarryingEmp = string.Join("#", Data.emp1, Data.emp2),
                                        BnkName = Data.BankAddress,// CHANGE TO BANK ADDRESS(Data.BankAddress)
                                        ChqNo = Data.Chequeno,
                                        TraDt = DateFunctions.sysdatewithtime(glcontext),
                                        BankAddress = Data.Bankdtl, // CHANGE TO BANK DTL (Data.Bankdtl)
                                        KycStat = Data.Kyc,
                                        CircularStat = Data.Circular,
                                        CustomerId = Data.custid,
                                        Reason = "NIL",
                                        TransactionDt = DateFunctions.sysdatewithouttime(glcontext)

                                    };
                                    glcontext.TakeoverloanDtls.Add(takeoverloanndtl);
                                    Console.WriteLine("After TakeoverloanDtl");

                                    //glcontext.SaveChanges();

                                    var total = Data.Cash + Data.Transfer;
                                    //var temp_custname = glcontext.Customers.Where(x => x.CustId == Data.custid).Select(x => x.CustName).SingleOrDefault();
                                    if (Data.takeoveramount == total)
                                    {

                                        if (Data.Cash > 0 && Data.Transfer == 0)
                                        {
                                            var takeoverloan = new TakeoverloanMst
                                            {
                                                BranchId = Data.branchid,
                                                FirmId = Data.firmid,
                                                ModuleId = 28,
                                                LoanNo = temploanno,
                                                TakeoverAmt = Data.takeoveramount,
                                                CustId = Data.custid,
                                                TraDt = DateFunctions.sysdatewithtime(glcontext),
                                                CustName = Data.Custname,
                                                //CustName =temp_custname==null?"": RemoveSpecialCharacter.removeSpecialCharname(temp_custname),
                                                //RequestId = String.Join("!", Data.userid + Data.ipaddress),/*doubt*/,
                                                RequestId = Data.userid,
                                                StatusId = Data.Cash < 25000 ? 2 : 1,
                                                RecomendId = Data.Cash < 25000 ? _cache.UserId : "",

                                                RequestDt = DateFunctions.sysdatewithtime(glcontext),
                                                PayMode = "CS",

                                                //IfscCode = Data.Ifsccode,
                                                //BeneficiaryName = Data.BeneficiaryName.ToUpper(),
                                                //BenenficiaryAccount = Data.BeneficiaryAccountNo,
                                                //BankName = Data.BankName


                                            };
                                            glcontext.TakeoverloanMsts.Add(takeoverloan);
                                            Console.WriteLine("After TakeoverloanMst in cash");

                                            // glcontext.SaveChanges();

                                            var confirmdtl = new TakeoverConfirmationDtl
                                            {
                                                Branchid = Data.branchid,
                                                Firmid = Data.firmid,
                                                Loanno = temploanno,
                                                Userid = string.Join("!", Data.emp1, Data.ipaddress),
                                                Cash = (long)Data.Cash,
                                                Transfer = 0,
                                                GoldAmount = 0,
                                                TraDt = DateFunctions.sysdatewithtime(glcontext),

                                                ImpsTransferAmt = 0,



                                            };
                                            glcontext.TakeoverConfirmationDtls.Add(confirmdtl);
                                            Console.WriteLine("After TakeoverConfirmationDtl in cash");

                                            /*  glcontext.SaveChanges();*/    ///////////////////////////////////////////////////////////////////////
                                        }
                                        else
                                        {

                                            var tempcustid = LoanNo.Updatekey(glcontext);
                                            string firmid = 2.ToString().PadLeft(4, '0');
                                            string branch = Data.branchid.ToString().PadLeft(4, '0');
                                            var tkcustid = "LN" + firmid + branch + tempcustid;


                                            var bankid = glcontext.Banks.Where(x => x.Name == Data.BankName).Max(x => x.BankId);


                                            var customer = new Customer
                                            {
                                                FirmId = 2,
                                                BranchId = Data.branchid,
                                                CustId = tkcustid,
                                                CustName = Data.BeneficiaryName.ToUpper(),
                                                Phone1 = Data.Phone == "null" ? "0" : Data.Phone.ToString(),
                                                Phone2 = Data.Phone == "null" ? "0" : Data.Phone.ToString(),
                                                PinSerial = Data.Pin,
                                                CountryId = (byte)Data.Countryid,
                                                Name = Data.BeneficiaryName.ToUpper(),
                                                LastModiDate = DateFunctions.sysdatewithtime(glcontext),
                                                FatHus = "NA",/*db*/
                                                Locality = "NA",/*db*/
                                                HouseName = "NA",/*db*/


                                            };
                                            glcontext.Customers.Add(customer);
                                            Console.WriteLine("After Customer");



                                            var neft = new NeftCustomer
                                            {
                                                BranchId = Data.branchid,
                                                FirmId = 2,
                                                CustName = Data.BeneficiaryName.ToUpper(),
                                                IfscCode = Data.Ifsccode,
                                                BeneficiaryBranch = bankid == null ? "0" : bankid.ToString(),
                                                BeneficiaryAccount = Data.BeneficiaryAccountNo,
                                                AccType = 10,
                                                VerifyStatus = "F",
                                                AttachmentType = 0,
                                                MobileNumber = Data.Phone == "null" ? 0 : Convert.ToInt64(Data.Phone),
                                                UserId = Data.emp1.ToString(),
                                                CustId = tkcustid


                                            };
                                            glcontext.NeftCustomers.Add(neft);
                                            Console.WriteLine("After NeftCustomer");




                                            var takeover = new TakeoverloanMst
                                            {
                                                BranchId = Data.branchid,
                                                FirmId = Data.firmid,
                                                ModuleId = 28,
                                                LoanNo = temploanno,
                                                TakeoverAmt = Data.takeoveramount,
                                                CustId = Data.custid,
                                                TraDt = DateFunctions.sysdatewithtime(glcontext),
                                                CustName = Data.Custname,

                                                //CustName = RemoveSpecialCharacter.removeSpecialCharname(temp_custname),
                                                RequestId = Data.userid,
                                                StatusId = 1,
                                                RequestDt = DateFunctions.sysdatewithtime(glcontext),
                                                IfscCode = Data.Ifsccode,
                                                PayMode = "CH",
                                                BeneficiaryName = Data.BeneficiaryName.ToUpper(),
                                                BenenficiaryAccount = Data.BeneficiaryAccountNo,
                                                BankName = Data.BankName,


                                            };

                                            glcontext.TakeoverloanMsts.Add(takeover);
                                            Console.WriteLine("After TakeoverloanMst in cash and transfer");

                                            var confirmdtltrans = new TakeoverConfirmationDtl
                                            {
                                                Branchid = Data.branchid,
                                                Firmid = Data.firmid,
                                                Loanno = temploanno,
                                                //Userid = string.Join("!", Data.emp1,Data.ipaddress),
                                                Userid = Data.userid,
                                                Cash = (long)Data.Cash,
                                                Transfer = (long)Data.Transfer,
                                                Ifsccode = Data.Ifsccode,
                                                Beneficiaryname = Data.BeneficiaryName,
                                                Beneficiaryaccountno = Data.BeneficiaryAccountNo,
                                                TraDt = DateFunctions.sysdatewithtime(glcontext),
                                                TakeoverCustId = tkcustid,
                                                ImpsTransferAmt = (long)Data.Transfer,
                                                GoldAmount = 0,


                                            };
                                            glcontext.TakeoverConfirmationDtls.Add(confirmdtltrans);
                                            Console.WriteLine("After TakeoverloanMst in cash and transfer");



                                        }

                                        glcontext.SaveChanges();

                                        Console.WriteLine("Your loan transfer has been Successfully requested");
                                        _response.responseCode = 200;
                                        var JsonStrings = JsonSerializer.Serialize(new { status = "Successfully requested.  Loan Number : " + " " + temploanno });
                                        _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                                        return _response;

                                    }

                                    else
                                    {
                                        Console.WriteLine("Not confirmed");
                                        _response.responseCode = 400;
                                        var JsonStrings = JsonSerializer.Serialize(new { status = "Not confirmed" });
                                        _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                                        return _response;
                                    }


                                }

                            }



                        }
                        else
                        {


                            var message = "PAN was not updated in system records, please update PAN immediately";

                            Console.WriteLine("Please update pan card and form60");
                            _response.responseCode = 404;
                            var Jsonstring = JsonSerializer.Serialize(new { status = message });
                            _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                            return _response;


                        }
                    }
                    else
                    {
                        var takeoverloanquotreq = new Takeoverloanquotreq
                        {
                            PfirmId = Data.firmid,
                            PbranchId = Data.branchid,
                            PcustId = Data.custid,
                            Banknm = Data.Banknm,
                            Totalwt = Convert.ToDecimal(Data.totalwt),
                            LoanAmt = Convert.ToDecimal(Data.loanamt),
                            AmtOur = Convert.ToDecimal(Data.amtour),
                            TakeAmt = Convert.ToDecimal(Data.takeoveramount),
                            Distance = Convert.ToDecimal(Data.distance),
                            Transport = Convert.ToDecimal(Data.transport),
                            Userid = string.Join("!", Data.userid, Data.ipaddress),
                            // Userid= Data.userid,
                            Vehicledtl = string.Join("%", Data.Transporttype, Data.vehiclenumber, Data.drivername, Data.emp1, Data.emp2),
                            Bankdtl = Data.BankAddress,
                            Bankaddress = Data.Bankdtl,//NBFC OR BANK
                            Kyc = Convert.ToDecimal(Data.Kyc),
                            Circular = Convert.ToDecimal(Data.Circular),
                            Cash = Convert.ToDecimal(Data.Cash),
                            Transfer = Convert.ToDecimal(Data.Transfer),
                            Ifsccode = Data.Ifsccode,
                            Beneficiaryname = Data.BeneficiaryName,
                            Beneficiaryaccountno = Data.BeneficiaryAccountNo,
                            Bankname = Data.BankName,
                            TraDt = DateFunctions.sysdatewithtime(glcontext)


                        };
                        glcontext.Takeoverloanquotreqs.Add(takeoverloanquotreq);
                        Console.WriteLine("After takeoverloanquotreq");
                        // glcontext.SaveChanges();






                        var temploanno = LoanNo.LoanNumber(Data.firmid, Data.branchid, glcontext);
                        var countofrecords = glcontext.TransactionDetails.Where(x => x.RefId == temploanno && x.TraDt == DateFunctions.sysdatewithtime(glcontext)).Count();
                        if (countofrecords == 0)
                        {
                            if (Data.Cash != 0)
                            {
                                //1,85,000//
                                var cash_value = glcontext.CashTransactions.Where(x => x.FirmId == Data.firmid && x.Type == "C" && x.CustId == Data.custid && x.TraDt.Value.Date == DateFunctions.sysdatewithouttime(glcontext) && !(x.Descr.Contains("WRONG") || x.Descr.Contains("REV"))).Sum(x => (decimal?)x.Amount) ?? 0;



                                var cashpayment = LoanNo.getexcesspayment(temploanno, Data.custid, Data.firmid, Data.Cash, cash_value, glcontext);

                                if (cashpayment > 0)
                                {
                                    Console.WriteLine("Cash limit Exceeded");
                                    _response.responseCode = 200;
                                    var JsonStrings = JsonSerializer.Serialize(new { status = "Cash limit Exceeded!" + " " + "The Exceed Amount is" + " " + cashpayment, flag = 1 });
                                    _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                                    return _response;
                                }

                            }

                            var takeoverloanndtl = new TakeoverloanDtl
                            {
                                LoanNo = temploanno,
                                BankName = Data.Banknm,
                                TotalWt = Data.totalwt,
                                TotalAmt = Data.loanamt,
                                AmountOur = Data.amtour,
                                Distance = (short)Data.distance,
                                Transport = Data.transport.ToString(),
                                TransportType = Data.Transporttype,
                                TransportNo = Data.vehiclenumber,
                                TransportDriver = Data.drivername,
                                CarryingEmp = string.Join("#", Data.emp1, Data.emp2),
                                BnkName = Data.BankAddress,// CHANGE TO BANK ADDRESS(Data.BankAddress)
                                ChqNo = Data.Chequeno,
                                TraDt = DateFunctions.sysdatewithtime(glcontext),
                                BankAddress = Data.Bankdtl, // CHANGE TO BANK DTL (Data.Bankdtl)
                                KycStat = Data.Kyc,
                                CircularStat = Data.Circular,
                                CustomerId = Data.custid,
                                Reason = "NIL",
                                TransactionDt = DateFunctions.sysdatewithouttime(glcontext)

                            };
                            glcontext.TakeoverloanDtls.Add(takeoverloanndtl);
                            Console.WriteLine("After TakeoverloanDtl");

                            //glcontext.SaveChanges();

                            var total = Data.Cash + Data.Transfer;
                            //var temp_custname = glcontext.Customers.Where(x => x.CustId == Data.custid).Select(x => x.CustName).SingleOrDefault();
                            if (Data.takeoveramount == total)
                            {

                                if (Data.Cash > 0 && Data.Transfer == 0)
                                {
                                    var takeoverloan = new TakeoverloanMst
                                    {
                                        BranchId = Data.branchid,
                                        FirmId = Data.firmid,
                                        ModuleId = 28,
                                        LoanNo = temploanno,
                                        TakeoverAmt = Data.takeoveramount,
                                        CustId = Data.custid,
                                        TraDt = DateFunctions.sysdatewithtime(glcontext),
                                        CustName = Data.Custname,
                                        //CustName =temp_custname==null?"": RemoveSpecialCharacter.removeSpecialCharname(temp_custname),
                                        //RequestId = String.Join("!", Data.userid + Data.ipaddress),/*doubt*/,
                                        RequestId = Data.userid,
                                        StatusId = Data.Cash < 25000 ? 2 : 1,
                                        RecomendId = Data.Cash < 25000 ? _cache.UserId : "",

                                        RequestDt = DateFunctions.sysdatewithtime(glcontext),
                                        PayMode = "CS",

                                        //IfscCode = Data.Ifsccode,
                                        //BeneficiaryName = Data.BeneficiaryName.ToUpper(),
                                        //BenenficiaryAccount = Data.BeneficiaryAccountNo,
                                        //BankName = Data.BankName


                                    };
                                    glcontext.TakeoverloanMsts.Add(takeoverloan);
                                    Console.WriteLine("After TakeoverloanMst in cash");

                                    // glcontext.SaveChanges();

                                    var confirmdtl = new TakeoverConfirmationDtl
                                    {
                                        Branchid = Data.branchid,
                                        Firmid = Data.firmid,
                                        Loanno = temploanno,
                                        Userid = string.Join("!", Data.emp1, Data.ipaddress),
                                        Cash = (long)Data.Cash,
                                        Transfer = 0,
                                        GoldAmount = 0,
                                        TraDt = DateFunctions.sysdatewithtime(glcontext),

                                        ImpsTransferAmt = 0,



                                    };
                                    glcontext.TakeoverConfirmationDtls.Add(confirmdtl);
                                    Console.WriteLine("After TakeoverConfirmationDtl in cash");

                                    /*  glcontext.SaveChanges();*/    ///////////////////////////////////////////////////////////////////////
                                }
                                else
                                {

                                    var tempcustid = LoanNo.Updatekey(glcontext);
                                    string firmid = 2.ToString().PadLeft(4, '0');
                                    string branch = Data.branchid.ToString().PadLeft(4, '0');
                                    var tkcustid = "LN" + firmid + branch + tempcustid;


                                    var bankid = glcontext.Banks.Where(x => x.Name == Data.BankName).Max(x => x.BankId);


                                    var customer = new Customer
                                    {
                                        FirmId = 2,
                                        BranchId = Data.branchid,
                                        CustId = tkcustid,
                                        CustName = Data.BeneficiaryName.ToUpper(),
                                        Phone1 = Data.Phone == "null" ? "0" : Data.Phone.ToString(),
                                        Phone2 = Data.Phone == "null" ? "0" : Data.Phone.ToString(),
                                        PinSerial = Data.Pin,
                                        CountryId = (byte)Data.Countryid,
                                        Name = Data.BeneficiaryName.ToUpper(),
                                        LastModiDate = DateFunctions.sysdatewithtime(glcontext),
                                        FatHus = "NA",/*db*/
                                        Locality = "NA",/*db*/
                                        HouseName = "NA",/*db*/


                                    };
                                    glcontext.Customers.Add(customer);
                                    Console.WriteLine("After Customer");



                                    var neft = new NeftCustomer
                                    {
                                        BranchId = Data.branchid,
                                        FirmId = 2,
                                        CustName = Data.BeneficiaryName.ToUpper(),
                                        IfscCode = Data.Ifsccode,
                                        BeneficiaryBranch = bankid == null ? "0" : bankid.ToString(),
                                        BeneficiaryAccount = Data.BeneficiaryAccountNo,
                                        AccType = 10,
                                        VerifyStatus = "F",
                                        AttachmentType = 0,
                                        MobileNumber = Data.Phone == "null" ? 0 : Convert.ToInt64(Data.Phone),
                                        UserId = Data.emp1.ToString(),
                                        CustId = tkcustid


                                    };
                                    glcontext.NeftCustomers.Add(neft);
                                    Console.WriteLine("After NeftCustomer");




                                    var takeover = new TakeoverloanMst
                                    {
                                        BranchId = Data.branchid,
                                        FirmId = Data.firmid,
                                        ModuleId = 28,
                                        LoanNo = temploanno,
                                        TakeoverAmt = Data.takeoveramount,
                                        CustId = Data.custid,
                                        TraDt = DateFunctions.sysdatewithtime(glcontext),
                                        CustName = Data.Custname,

                                        //CustName = RemoveSpecialCharacter.removeSpecialCharname(temp_custname),
                                        RequestId = Data.userid,
                                        StatusId = 1,
                                        RequestDt = DateFunctions.sysdatewithtime(glcontext),
                                        IfscCode = Data.Ifsccode,
                                        PayMode = "CH",
                                        BeneficiaryName = Data.BeneficiaryName.ToUpper(),
                                        BenenficiaryAccount = Data.BeneficiaryAccountNo,
                                        BankName = Data.BankName,


                                    };

                                    glcontext.TakeoverloanMsts.Add(takeover);
                                    Console.WriteLine("After TakeoverloanMst in cash and transfer");

                                    var confirmdtltrans = new TakeoverConfirmationDtl
                                    {
                                        Branchid = Data.branchid,
                                        Firmid = Data.firmid,
                                        Loanno = temploanno,
                                        //Userid = string.Join("!", Data.emp1,Data.ipaddress),
                                        Userid = Data.userid,
                                        Cash = (long)Data.Cash,
                                        Transfer = (long)Data.Transfer,
                                        Ifsccode = Data.Ifsccode,
                                        Beneficiaryname = Data.BeneficiaryName,
                                        Beneficiaryaccountno = Data.BeneficiaryAccountNo,
                                        TraDt = DateFunctions.sysdatewithtime(glcontext),
                                        TakeoverCustId = tkcustid,
                                        ImpsTransferAmt = (long)Data.Transfer,
                                        GoldAmount = 0,


                                    };
                                    glcontext.TakeoverConfirmationDtls.Add(confirmdtltrans);
                                    Console.WriteLine("After TakeoverloanMst in cash and transfer");



                                }

                                glcontext.SaveChanges();

                                Console.WriteLine("Your loan transfer has been Successfully requested");
                                _response.responseCode = 200;
                                var JsonStrings = JsonSerializer.Serialize(new { status = "Successfully requested.  Loan Number : " + " " + temploanno });
                                _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                                return _response;

                            }

                            else
                            {
                                Console.WriteLine("Not confirmed");
                                _response.responseCode = 400;
                                var JsonStrings = JsonSerializer.Serialize(new { status = "Not confirmed" });
                                _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                                return _response;
                            }


                        }

                    }


                }





















                else
                {
                    var takeoverloanquotreq = new Takeoverloanquotreq
                    {
                        PfirmId = Data.firmid,
                        PbranchId = Data.branchid,
                        PcustId = Data.custid,
                        Banknm = Data.Banknm,
                        Totalwt = Convert.ToDecimal(Data.totalwt),
                        LoanAmt = Convert.ToDecimal(Data.loanamt),
                        AmtOur = Convert.ToDecimal(Data.amtour),
                        TakeAmt = Convert.ToDecimal(Data.takeoveramount),
                        Distance = Convert.ToDecimal(Data.distance),
                        Transport = Convert.ToDecimal(Data.transport),
                        Userid = string.Join("!", Data.userid, Data.ipaddress),
                        // Userid= Data.userid,
                        Vehicledtl = string.Join("%", Data.Transporttype, Data.vehiclenumber, Data.drivername, Data.emp1, Data.emp2),
                        Bankdtl = Data.BankAddress,
                        Bankaddress = Data.Bankdtl,//NBFC OR BANK
                        Kyc = Convert.ToDecimal(Data.Kyc),
                        Circular = Convert.ToDecimal(Data.Circular),
                        Cash = Convert.ToDecimal(Data.Cash),
                        Transfer = Convert.ToDecimal(Data.Transfer),
                        Ifsccode = Data.Ifsccode,
                        Beneficiaryname = Data.BeneficiaryName,
                        Beneficiaryaccountno = Data.BeneficiaryAccountNo,
                        Bankname = Data.BankName,
                        TraDt = DateFunctions.sysdatewithtime(glcontext)


                    };
                    glcontext.Takeoverloanquotreqs.Add(takeoverloanquotreq);
                    Console.WriteLine("After takeoverloanquotreq");
                    // glcontext.SaveChanges();






                    var temploanno = LoanNo.LoanNumber(Data.firmid, Data.branchid, glcontext);
                    var countofrecords = glcontext.TransactionDetails.Where(x => x.RefId == temploanno && x.TraDt == DateFunctions.sysdatewithtime(glcontext)).Count();
                    if (countofrecords == 0)
                    {
                        if (Data.Cash != 0)
                        {
                            //1,85,000//
                            var cash_value = glcontext.CashTransactions.Where(x => x.FirmId == Data.firmid && x.Type == "C" && x.CustId == Data.custid && x.TraDt.Value.Date == DateFunctions.sysdatewithouttime(glcontext) && !(x.Descr.Contains("WRONG") || x.Descr.Contains("REV"))).Sum(x => (decimal?)x.Amount) ?? 0;

                            

                            var cashpayment = LoanNo.getexcesspayment(temploanno, Data.custid, Data.firmid, Data.Cash, cash_value, glcontext);

                            if (cashpayment > 0)
                            {
                                Console.WriteLine("Cash limit Exceeded");
                                _response.responseCode = 200;
                                var JsonStrings = JsonSerializer.Serialize(new { status = "Cash limit Exceeded!" + " " + "The Exceed Amount is" + " " + cashpayment,flag=1 });
                                _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                                return _response;
                            }

                        }

                        var takeoverloanndtl = new TakeoverloanDtl
                        {
                            LoanNo = temploanno,
                            BankName = Data.Banknm,
                            TotalWt = Data.totalwt,
                            TotalAmt = Data.loanamt,
                            AmountOur = Data.amtour,
                            Distance = (short)Data.distance,
                            Transport = Data.transport.ToString(),
                            TransportType = Data.Transporttype,
                            TransportNo = Data.vehiclenumber,
                            TransportDriver = Data.drivername,
                            CarryingEmp = string.Join("#", Data.emp1, Data.emp2),
                            BnkName = Data.BankAddress,// CHANGE TO BANK ADDRESS(Data.BankAddress)
                            ChqNo = Data.Chequeno,
                            TraDt = DateFunctions.sysdatewithtime(glcontext),
                            BankAddress = Data.Bankdtl, // CHANGE TO BANK DTL (Data.Bankdtl)
                            KycStat = Data.Kyc,
                            CircularStat = Data.Circular,
                            CustomerId = Data.custid,
                            Reason = "NIL",
                            TransactionDt = DateFunctions.sysdatewithouttime(glcontext)

                        };
                        glcontext.TakeoverloanDtls.Add(takeoverloanndtl);
                        Console.WriteLine("After TakeoverloanDtl");

                        //glcontext.SaveChanges();

                        var total = Data.Cash + Data.Transfer;
                        //var temp_custname = glcontext.Customers.Where(x => x.CustId == Data.custid).Select(x => x.CustName).SingleOrDefault();
                        if (Data.takeoveramount == total)
                        {

                            if (Data.Cash > 0 && Data.Transfer == 0)
                            {
                                var takeoverloan = new TakeoverloanMst
                                {
                                    BranchId = Data.branchid,
                                    FirmId = Data.firmid,
                                    ModuleId = 28,
                                    LoanNo = temploanno,
                                    TakeoverAmt = Data.takeoveramount,
                                    CustId = Data.custid,
                                    TraDt = DateFunctions.sysdatewithtime(glcontext),
                                    CustName = Data.Custname,
                                    //CustName =temp_custname==null?"": RemoveSpecialCharacter.removeSpecialCharname(temp_custname),
                                    //RequestId = String.Join("!", Data.userid + Data.ipaddress),/*doubt*/,
                                    RequestId = Data.userid,
                                    StatusId = Data.Cash < 25000 ? 2 : 1,
                                    RecomendId = Data.Cash < 25000 ? _cache.UserId : "",

                                    RequestDt = DateFunctions.sysdatewithtime(glcontext),
                                    PayMode = "CS",

                                    //IfscCode = Data.Ifsccode,
                                    //BeneficiaryName = Data.BeneficiaryName.ToUpper(),
                                    //BenenficiaryAccount = Data.BeneficiaryAccountNo,
                                    //BankName = Data.BankName


                                };
                                glcontext.TakeoverloanMsts.Add(takeoverloan);
                                Console.WriteLine("After TakeoverloanMst in cash");

                                // glcontext.SaveChanges();

                                var confirmdtl = new TakeoverConfirmationDtl
                                {
                                    Branchid = Data.branchid,
                                    Firmid = Data.firmid,
                                    Loanno = temploanno,
                                    Userid = string.Join("!", Data.emp1, Data.ipaddress),
                                    Cash = (long)Data.Cash,
                                    Transfer = 0,
                                    GoldAmount = 0,
                                    TraDt = DateFunctions.sysdatewithtime(glcontext),

                                    ImpsTransferAmt = 0,



                                };
                                glcontext.TakeoverConfirmationDtls.Add(confirmdtl);
                                Console.WriteLine("After TakeoverConfirmationDtl in cash");

                                /*  glcontext.SaveChanges();*/    ///////////////////////////////////////////////////////////////////////
                            }
                            else
                            {

                                var tempcustid = LoanNo.Updatekey(glcontext);
                                string firmid = 2.ToString().PadLeft(4, '0');
                                string branch = Data.branchid.ToString().PadLeft(4, '0');
                                var tkcustid = "LN" + firmid + branch + tempcustid;


                                var bankid = glcontext.Banks.Where(x => x.Name == Data.BankName).Max(x => x.BankId);
                              

                                var customer = new Customer
                                {
                                    FirmId = 2,
                                    BranchId = Data.branchid,
                                    CustId = tkcustid,
                                    CustName = Data.BeneficiaryName.ToUpper(),
                                    Phone1 = Data.Phone == "null" ? "0" : Data.Phone.ToString(),
                                    Phone2 = Data.Phone == "null" ? "0" : Data.Phone.ToString(),
                                    PinSerial = Data.Pin,
                                    CountryId = (byte)Data.Countryid,
                                    Name = Data.BeneficiaryName.ToUpper(),
                                    LastModiDate = DateFunctions.sysdatewithtime(glcontext),
                                    FatHus = "NA",/*db*/
                                    Locality = "NA",/*db*/
                                    HouseName = "NA",/*db*/


                                };
                                glcontext.Customers.Add(customer);
                                Console.WriteLine("After Customer");



                                var neft = new NeftCustomer
                                {
                                    BranchId = Data.branchid,
                                    FirmId = 2,
                                    CustName = Data.BeneficiaryName.ToUpper(),
                                    IfscCode = Data.Ifsccode,
                                    BeneficiaryBranch = bankid == null ? "0" : bankid.ToString(),
                                    BeneficiaryAccount = Data.BeneficiaryAccountNo,
                                    AccType = 10,
                                    VerifyStatus = "F",
                                    AttachmentType = 0,
                                    MobileNumber = Data.Phone == "null" ? 0 : Convert.ToInt64(Data.Phone),
                                    UserId = Data.emp1.ToString(),
                                    CustId = tkcustid


                                };
                                glcontext.NeftCustomers.Add(neft);
                                Console.WriteLine("After NeftCustomer");




                                var takeover = new TakeoverloanMst
                                {
                                    BranchId = Data.branchid,
                                    FirmId = Data.firmid,
                                    ModuleId = 28,
                                    LoanNo = temploanno,
                                    TakeoverAmt = Data.takeoveramount,
                                    CustId = Data.custid,
                                    TraDt = DateFunctions.sysdatewithtime(glcontext),
                                    CustName = Data.Custname,

                                    //CustName = RemoveSpecialCharacter.removeSpecialCharname(temp_custname),
                                    RequestId = Data.userid,
                                    StatusId = 1,
                                    RequestDt = DateFunctions.sysdatewithtime(glcontext),
                                    IfscCode = Data.Ifsccode,
                                    PayMode = "CH",
                                    BeneficiaryName = Data.BeneficiaryName.ToUpper(),
                                    BenenficiaryAccount = Data.BeneficiaryAccountNo,
                                    BankName = Data.BankName,


                                };

                                glcontext.TakeoverloanMsts.Add(takeover);
                                Console.WriteLine("After TakeoverloanMst in cash and transfer");

                                var confirmdtltrans = new TakeoverConfirmationDtl
                                {
                                    Branchid = Data.branchid,
                                    Firmid = Data.firmid,
                                    Loanno = temploanno,
                                    //Userid = string.Join("!", Data.emp1,Data.ipaddress),
                                    Userid = Data.userid,
                                    Cash = (long)Data.Cash,
                                    Transfer = (long)Data.Transfer,
                                    Ifsccode = Data.Ifsccode,
                                    Beneficiaryname = Data.BeneficiaryName,
                                    Beneficiaryaccountno = Data.BeneficiaryAccountNo,
                                    TraDt = DateFunctions.sysdatewithtime(glcontext),
                                    TakeoverCustId = tkcustid,
                                    ImpsTransferAmt = (long)Data.Transfer,
                                    GoldAmount=0,


                                };
                                glcontext.TakeoverConfirmationDtls.Add(confirmdtltrans);
                                Console.WriteLine("After TakeoverloanMst in cash and transfer");



                            }

                            glcontext.SaveChanges();

                            Console.WriteLine("Your loan transfer has been Successfully requested");
                            _response.responseCode = 200;
                            var JsonStrings = JsonSerializer.Serialize(new { status = "Successfully requested.  Loan Number : " + " " + temploanno });
                            _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                            return _response;

                        }

                        else
                        {
                            Console.WriteLine("Not confirmed");
                            _response.responseCode = 400;
                            var JsonStrings = JsonSerializer.Serialize(new { status = "Not confirmed" });
                            _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                            return _response;
                        }


                    }

                }

                return null;


            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _response.responseCode = 400;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Something went wrong" });
                _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return _response;
            }


        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = takeover(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<TakeoverLoanRequestData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }

    }  
}

               

           


      