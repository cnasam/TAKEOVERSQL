using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.DateFormat;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace GOLDLOAN.ModelClass.LoanReversalGet
{
    public class LoanReversalGetApi : BaseApi
    {
        public LoanReversalGetData Data { get; set; }

        ResponseData _response = new ResponseData();

        public ResponseData Reversal(DbContext[] db)
        {
            return LoanReversalGet(db);
        }
        public ResponseData LoanReversalGet(DbContext[] db)
        {
            try
            {
                ModelContext glcontext = (ModelContext)db[0];


                var statusid = new List<int> { 3, 4 };
                var loandata = (from takeovermst in glcontext.TakeoverloanMsts
                                join confirmdtl in glcontext.TakeoverConfirmationDtls
                                on takeovermst.LoanNo equals confirmdtl.Loanno
                                join cust in glcontext.Customers on takeovermst.CustId equals cust.CustId
                                join branch in glcontext.BranchMasters on takeovermst.BranchId equals branch.BranchId
                                where takeovermst.FirmId == 2 && takeovermst.BranchId == Data.BranchId && statusid.Contains(takeovermst.StatusId)

                                && takeovermst.LoanNo == confirmdtl.Loanno && (confirmdtl.Cash + confirmdtl.ImpsTransferAmt - confirmdtl.GoldAmount >= 0 && takeovermst.ApprovedDt.Value.Date==DateFunctions.sysdatewithouttime(glcontext))

                                select new
                                {
                                    loanNo = takeovermst.LoanNo,
                                    custid = takeovermst.CustId,
                                    custname = RemoveSpecialCharacter.removeCharacter(takeovermst.CustName),
                                    fathhus = RemoveSpecialCharacter.removeCharacter(cust.FatHus == null ? "NIL" : cust.FatHus),
                                    housename = RemoveSpecialCharacter.removeCharacter(cust.HouseName == null ? "NIL" : cust.HouseName),
                                    locality = RemoveSpecialCharacter.removeCharacter(cust.Locality == null ? "NIL" : cust.Locality),

                                    amount = function.amount(confirmdtl.Cash, confirmdtl.ImpsTransferAmt, confirmdtl.GoldAmount),
                                    branchname = branch.BranchName,

                                    approveddt = takeovermst.ApprovedDt,
                                    cash = function.diffCash(confirmdtl.Cash, confirmdtl.GoldCash),

                                    impstransfer = function.impstransferAmount(confirmdtl.ImpsTransferAmt, confirmdtl.GoldTranfer),

                                    takeoveramt = takeovermst.TakeoverAmt
                                    //takeoveramt = takeovermst.TakeoverAmt.ToString().PadRight(10, '0'),

                                    //confirmdtlCash = confirmdtl.Cash,
                                    //confirmationtransfer = confirmdtl.Transfer,
                                    //confirmationGoldamount = confirmdtl.GoldAmount,
                                    //goldcash = confirmdtl.GoldCash,
                                    //impstransferAmt = confirmdtl.ImpsTransferAmt,
                                    //goldtransfer = confirmdtl.GoldTranfer,


                                }).OrderByDescending(x => x.approveddt).ToList();



                //var confirmgoldamt = db.TakeoverConfirmationDtls.Select(x => new { cash = x.Cash,gold_cash =x.GoldCash,goldamt=x.GoldAmount,transfer=x.Transfer}).SingleOrDefault();             
                //var cash= confirmgoldamt.cash-confirmgoldamt.gold_cash;
                //var cashtransfer =(confirmgoldamt.cash + confirmgoldamt.transfer) - (confirmgoldamt.goldamt);
                Console.WriteLine("Success");
                _response.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(loandata);
                _response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _response;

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
            ResponseData Response = Reversal(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<LoanReversalGetData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
