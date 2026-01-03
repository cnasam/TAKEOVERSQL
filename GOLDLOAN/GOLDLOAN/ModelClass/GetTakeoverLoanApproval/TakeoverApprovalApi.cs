
using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.DateFormat;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.GetTakeoverLoanApproval
{
    public class TakeoverApprovalApi : BaseApi
    { 
    
        public TakeoverApprovalData Data { get; set; }
        ResponseData _responseData = new ResponseData();
        
        public ResponseData TakeoverApproval(DbContext[] db)
        {
            return approval(db);
        
        }
        public ResponseData approval(DbContext[] db)
        {
            try
            {
                Console.WriteLine("Get Takeoverloan Approval Api");
                ModelContext GlContext = (ModelContext)db[0];

                var employeepost=GlContext.EmployeeMasters.Where(x=>x.EmpCode.ToString()== _cache.UserId).Select(x=>x.PostId).FirstOrDefault();


                if (_cache.BranchId != 0 && employeepost==136) {

                    var result = (from e in GlContext.EmployeeMasters
                                  join b in GlContext.BranchDetails
                                  on e.BranchId equals b.BranchId
                                  where e.EmpCode.ToString() == _cache.UserId
                                  select b.AreaId).FirstOrDefault();

                    var branches = (from d in GlContext.BranchDetails
                                  join br in GlContext.BranchMasters
                                  on d.BranchId equals br.BranchId
                                  where d.FirmId == 2 && d.AreaId == result
                                  select d.BranchId).ToList();


                    var loan = (from takeover in GlContext.TakeoverloanMsts
                                join cust in GlContext.Customers on takeover.CustId equals cust.CustId
                                join branchdetail in GlContext.BranchDetails on takeover.BranchId equals branchdetail.BranchId
                                join takeoverloanDtl in GlContext.TakeoverloanDtls on takeover.LoanNo equals takeoverloanDtl.LoanNo
                                join confirmation in GlContext.TakeoverConfirmationDtls on takeover.LoanNo equals confirmation.Loanno
                                where takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext)

                                 && takeover.StatusId == 2 && takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext).Date && branches.Contains((short) takeover.BranchId ) && confirmation.Transfer <= 0 && confirmation.Cash > 24999

                                //  && takeover.StatusId == 2 && takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext).Date && branches.Contains((short)takeover.BranchId )

                                select new
                                {
                                    loanNo = takeover.LoanNo,
                                    custId = takeover.CustId,
                                    custName = RemoveSpecialCharacter.removeSpecialCharname(takeover.CustName),
                                    takeoverAmnt = takeover.TakeoverAmt,
                                    traDt = takeover.TraDt,
                                    requestId = takeover.RequestId,
                                    requestName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RequestId)).Select(x => x.EmpName).SingleOrDefault(),
                                    recommendId = DateFunctions.trimIP(takeover.RecomendId == null ? "NIL" : takeover.RecomendId),
                                    recommendName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RecomendId)).Select(x => x.EmpName).SingleOrDefault(),
                                    bankName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BankName == null ? "NIL" : takeover.BankName),
                                    ifscCode = takeover.IfscCode,
                                    beneficiaryName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BeneficiaryName == null ? "NIL" : takeover.BeneficiaryName),
                                    beneficiaryAccount = takeover.BenenficiaryAccount,
                                    fat_hus = RemoveSpecialCharacter.removeSpecialCharname(cust.FatHus == null ? "NIL" : cust.FatHus),
                                    houseName = RemoveSpecialCharacter.removeSpecialCharname(cust.HouseName == null ? "NIL" : cust.HouseName),
                                    locality = RemoveSpecialCharacter.removeSpecialCharname(cust.Locality == null ? "NIL" : cust.Locality),
                                    phone1 = cust.Phone1,
                                    phone2 = cust.Phone2,
                                    branchName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.BranchName == null ? "NIL" : branchdetail.BranchName),
                                    regName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.RegName == null ? "NIL" : branchdetail.RegName),
                                    bankAdress = RemoveSpecialCharacter.removeSpecialCharname(takeoverloanDtl.BankAddress == null ? "NIL" : takeoverloanDtl.BankAddress),
                                    kycStatus = takeoverloanDtl.KycStat,
                                    circularstatus = takeoverloanDtl.CircularStat,
                                    bankAmout = confirmation.Transfer,
                                    cashamount = confirmation.Cash,
                                    banktransfer=takeoverloanDtl.BankName,

                                }).ToList();


                    Console.WriteLine("Successfully Approved");
                    _responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(loan);
                    _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _responseData;

                }

                else if(_cache.BranchId != 0)
                {

                    var loan = (from takeover in GlContext.TakeoverloanMsts
                                join cust in GlContext.Customers on takeover.CustId equals cust.CustId
                                join branchdetail in GlContext.BranchDetails on takeover.BranchId equals branchdetail.BranchId
                                join takeoverloanDtl in GlContext.TakeoverloanDtls on takeover.LoanNo equals takeoverloanDtl.LoanNo
                                join confirmation in GlContext.TakeoverConfirmationDtls on takeover.LoanNo equals confirmation.Loanno
                                where takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext)
                                 && takeover.StatusId == 2 && takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext).Date && takeover.BranchId==_cache.BranchId && confirmation.Transfer<=0 && confirmation.Cash<25000
                                select new
                                {
                                    loanNo = takeover.LoanNo,
                                    custId = takeover.CustId,
                                    custName = RemoveSpecialCharacter.removeSpecialCharname(takeover.CustName),
                                    takeoverAmnt = takeover.TakeoverAmt,
                                    traDt = takeover.TraDt,
                                    requestId = takeover.RequestId,
                                    requestName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RequestId)).Select(x => x.EmpName).SingleOrDefault(),
                                    recommendId = DateFunctions.trimIP(takeover.RecomendId == null ? "NIL" : takeover.RecomendId),
                                    recommendName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RecomendId)).Select(x => x.EmpName).SingleOrDefault(),
                                    bankName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BankName == null ? "NIL" : takeover.BankName),
                                    ifscCode = takeover.IfscCode,
                                    beneficiaryName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BeneficiaryName == null ? "NIL" : takeover.BeneficiaryName),
                                    beneficiaryAccount = takeover.BenenficiaryAccount,
                                    fat_hus = RemoveSpecialCharacter.removeSpecialCharname(cust.FatHus == null ? "NIL" : cust.FatHus),
                                    houseName = RemoveSpecialCharacter.removeSpecialCharname(cust.HouseName == null ? "NIL" : cust.HouseName),
                                    locality = RemoveSpecialCharacter.removeSpecialCharname(cust.Locality == null ? "NIL" : cust.Locality),
                                    phone1 = cust.Phone1,
                                    phone2 = cust.Phone2,
                                    branchName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.BranchName == null ? "NIL" : branchdetail.BranchName),
                                    regName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.RegName == null ? "NIL" : branchdetail.RegName),
                                    bankAdress = RemoveSpecialCharacter.removeSpecialCharname(takeoverloanDtl.BankAddress == null ? "NIL" : takeoverloanDtl.BankAddress),
                                    kycStatus = takeoverloanDtl.KycStat,
                                    circularstatus = takeoverloanDtl.CircularStat,
                                    bankAmout = confirmation.Transfer,
                                    cashamount = confirmation.Cash,
                                    banktransfer = takeoverloanDtl.BankName,

                                }).ToList();

                    Console.WriteLine("Successfully Approved");
                    _responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(loan);
                    _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _responseData;


                }

                else if (_cache.BranchId == 0 && employeepost==136)
                {
                    var result = (from e in GlContext.EmployeeMasters
                                  join b in GlContext.BranchDetails
                                  on e.BranchId equals b.BranchId
                                  where e.EmpCode.ToString() == _cache.UserId
                                  select b.AreaId).FirstOrDefault();

                    var branches = (from d in GlContext.BranchDetails
                                    join br in GlContext.BranchMasters
                                    on d.BranchId equals br.BranchId
                                    where d.FirmId == 2 && d.AreaId == result
                                    select d.BranchId).ToList();


                    var loan = (from takeover in GlContext.TakeoverloanMsts
                                join cust in GlContext.Customers on takeover.CustId equals cust.CustId
                                join branchdetail in GlContext.BranchDetails on takeover.BranchId equals branchdetail.BranchId
                                join takeoverloanDtl in GlContext.TakeoverloanDtls on takeover.LoanNo equals takeoverloanDtl.LoanNo
                                join confirmation in GlContext.TakeoverConfirmationDtls on takeover.LoanNo equals confirmation.Loanno
                                where takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext)
                                 && takeover.StatusId == 2 && takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext).Date && branches.Contains((short)takeover.BranchId) && (confirmation.Cash > 24999 || confirmation.ImpsTransferAmt > 0)
                                select new
                                {
                                    loanNo = takeover.LoanNo,
                                    custId = takeover.CustId,
                                    custName = RemoveSpecialCharacter.removeSpecialCharname(takeover.CustName),
                                    takeoverAmnt = takeover.TakeoverAmt,
                                    traDt = takeover.TraDt,
                                    requestId = takeover.RequestId,
                                    requestName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RequestId)).Select(x => x.EmpName).SingleOrDefault(),
                                    recommendId = DateFunctions.trimIP(takeover.RecomendId == null ? "NIL" : takeover.RecomendId),
                                    recommendName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RecomendId)).Select(x => x.EmpName).SingleOrDefault(),
                                    bankName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BankName == null ? "NIL" : takeover.BankName),
                                    ifscCode = takeover.IfscCode,
                                    beneficiaryName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BeneficiaryName == null ? "NIL" : takeover.BeneficiaryName),
                                    beneficiaryAccount = takeover.BenenficiaryAccount,
                                    fat_hus = RemoveSpecialCharacter.removeSpecialCharname(cust.FatHus == null ? "NIL" : cust.FatHus),
                                    houseName = RemoveSpecialCharacter.removeSpecialCharname(cust.HouseName == null ? "NIL" : cust.HouseName),
                                    locality = RemoveSpecialCharacter.removeSpecialCharname(cust.Locality == null ? "NIL" : cust.Locality),
                                    phone1 = cust.Phone1,
                                    phone2 = cust.Phone2,
                                    branchName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.BranchName == null ? "NIL" : branchdetail.BranchName),
                                    regName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.RegName == null ? "NIL" : branchdetail.RegName),
                                    bankAdress = RemoveSpecialCharacter.removeSpecialCharname(takeoverloanDtl.BankAddress == null ? "NIL" : takeoverloanDtl.BankAddress),
                                    kycStatus = takeoverloanDtl.KycStat,
                                    circularstatus = takeoverloanDtl.CircularStat,
                                    bankAmout = confirmation.Transfer,
                                    cashamount = confirmation.Cash,
                                    banktransfer = takeoverloanDtl.BankName,

                                }).ToList();




                    Console.WriteLine("Successfully Approved");
                    _responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(loan);
                    _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _responseData;


                }



                else
                {
                    var loan = (from takeover in GlContext.TakeoverloanMsts
                                join cust in GlContext.Customers on takeover.CustId equals cust.CustId
                                join branchdetail in GlContext.BranchDetails on takeover.BranchId equals branchdetail.BranchId
                                join takeoverloanDtl in GlContext.TakeoverloanDtls on takeover.LoanNo equals takeoverloanDtl.LoanNo
                                join confirmation in GlContext.TakeoverConfirmationDtls on takeover.LoanNo equals confirmation.Loanno
                                where takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext)
                                 && takeover.StatusId == 2 && takeover.TraDt.Date == DateFunctions.sysdatewithouttime(GlContext).Date && (confirmation.Cash > 24999 || confirmation.ImpsTransferAmt>0)
                                select new
                                {
                                    loanNo = takeover.LoanNo,
                                    custId = takeover.CustId,
                                    custName = RemoveSpecialCharacter.removeSpecialCharname(takeover.CustName),
                                    takeoverAmnt = takeover.TakeoverAmt,
                                    traDt = takeover.TraDt,
                                    requestId = takeover.RequestId,
                                    requestName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RequestId)).Select(x => x.EmpName).SingleOrDefault(),
                                    recommendId = DateFunctions.trimIP(takeover.RecomendId == null ? "NIL" : takeover.RecomendId),
                                    recommendName = GlContext.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt64(takeover.RecomendId)).Select(x => x.EmpName).SingleOrDefault(),
                                    bankName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BankName == null ? "NIL" : takeover.BankName),
                                    ifscCode = takeover.IfscCode,
                                    beneficiaryName = RemoveSpecialCharacter.removeSpecialCharname(takeover.BeneficiaryName == null ? "NIL" : takeover.BeneficiaryName),
                                    beneficiaryAccount = takeover.BenenficiaryAccount,
                                    fat_hus = RemoveSpecialCharacter.removeSpecialCharname(cust.FatHus == null ? "NIL" : cust.FatHus),
                                    houseName = RemoveSpecialCharacter.removeSpecialCharname(cust.HouseName == null ? "NIL" : cust.HouseName),
                                    locality = RemoveSpecialCharacter.removeSpecialCharname(cust.Locality == null ? "NIL" : cust.Locality),
                                    phone1 = cust.Phone1,
                                    phone2 = cust.Phone2,
                                    branchName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.BranchName == null ? "NIL" : branchdetail.BranchName),
                                    regName = RemoveSpecialCharacter.removeSpecialCharname(branchdetail.RegName == null ? "NIL" : branchdetail.RegName),
                                    bankAdress = RemoveSpecialCharacter.removeSpecialCharname(takeoverloanDtl.BankAddress == null ? "NIL" : takeoverloanDtl.BankAddress),
                                    kycStatus = takeoverloanDtl.KycStat,
                                    circularstatus = takeoverloanDtl.CircularStat,
                                    bankAmout = confirmation.Transfer,
                                    cashamount = confirmation.Cash,
                                    banktransfer = takeoverloanDtl.BankName,
                                 
                                }).ToList();



                    Console.WriteLine("Successfully Approved");
                    _responseData.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(loan);
                    _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _responseData;
                }


                              

            } 
            
            catch (Exception ex)
            {

                var message = new { status = "Something went wrong" };
                Console.WriteLine(ex.Message);
                _responseData.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(message);
                _responseData.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _responseData;

            }
        
        
        
        
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = TakeoverApproval(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<TakeoverApprovalData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }




    }





}
