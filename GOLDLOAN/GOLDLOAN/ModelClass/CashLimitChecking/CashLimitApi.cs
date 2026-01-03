using GOLDLOAN.GLModel;

using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Text.Json;


namespace GOLDLOAN.ModelClass.CashLimitChecking
{
    public class CashLimitApi : BaseApi
    {
        public CashLimitData Data { get; set; }
        ResponseData response = new ResponseData();
        public ResponseData CashLimitChecking(DbContext[] db)
        {
            return CashChecking(db);
        }
        public ResponseData CashChecking(DbContext[] db)
        {
            try
            {
                //15lakh//
                ModelContext context = (ModelContext)db[0];

                var stat = new List<int?> { 4, 5, 1 };

                var Outstanding = (from mas in context.PledgeMasters
                                   join status in context.PledgeStatuses on mas.PledgeNo equals status.PledgeNo
                                   where mas.CustId == Data.custid &&
                                   status.StatusId != 0 &&
                                   mas.FirmId == 2
                                   select mas.PledgeVal).Sum();
                Console.WriteLine("After Outstanding");

                var Mortgageoutstanding = (
                       from mas in context.MortgageLoanMsts
                       join quot in context.MortgageQuotCustomers on mas.ProposalId equals quot.ProposalId
                       where quot.CustomerId == Data.custid &&
                       quot.CustGuarant == 1 && quot.MainJoin == 1 && stat.Contains(mas.Status)
                        && mas.FirmId == 2
                       select mas.LoanValue).Sum();
                Console.WriteLine("After Mortgageoutstanding");


                var Pnloutstanding = (from mas in context.PnlMsts
                                      where mas.CustId == Data.custid && mas.StatusId != 0
                                      select mas.LoanAmt).Sum();

                Console.WriteLine("After Pnloutstanding");


                var totoutstanding = Outstanding + Mortgageoutstanding + Pnloutstanding;
                 var limit = context.GeneralParameters.Where(x => x.FirmId == 2 && x.ModuleId == 7 && x.ParmtrId == /*27*/996).Select(x => x.ParmtrValue).SingleOrDefault();

                //if ((totoutstanding + Data.PledgeValue) > Convert.ToDecimal(limit))
                //{
                //    var message3 = new { status = "Customer Total Outstanding Is Above 15 Lakh." };
                //    response.responseCode = 404;
                //    var Jsonstring1 = JsonSerializer.Serialize(message3);
                //    response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring1);
                //    return response;
                //}
               // .....................................................................
                //    dynamic userobject = null;
                //    var Hashcode = new CashLimit
                //    {
                //        CustomerId = Data.custid,
                //        DeviceID = _cache.DeviceId,
                //        Jwt = JwtToken
                //    };
                //    string HashStringIpPsd = JsonSerializer.Serialize<CashLimit>(Hashcode).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                //    var requestCash = new
                //    {
                //        Type = "CustomerOutstandingRequest",
                //        Ver = 1.0,
                //        Hash = ApiToApi.CreateMD5(HashStringIpPsd),
                //        JwtToken = JwtToken,
                //        Data = new
                //        {
                //            Data = new CashLimit
                //            {
                //                CustomerId = Data.custid,
                //                DeviceID = _cache.DeviceId,
                //                Jwt=JwtToken,

                //            }
                //        }
                //    };

                //    var responsevalue = ApiToApi.ApiToApiTakeover(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["cashlimitchecking"], JsonSerializer.Serialize<dynamic>(requestCash));


                //    userobject = JObject.Parse(responsevalue);
                //    string resp = userobject.data.customer_outstanding;
                //    decimal response = Convert.ToDecimal(resp);

                //    var limit = glcontext.GeneralParameters.Where(x => x.FirmId == 2 && x.ModuleId == 7 && x.ParmtrId == 27).Select(x => x.ParmtrValue).SingleOrDefault();
                //    decimal limitedvalue = Convert.ToDecimal(limit);

                response.responseCode = 200;
                var JsonStrings = JsonSerializer.Serialize(new { customeroutstanding = Convert.ToDecimal(totoutstanding), amount = Convert.ToDecimal(limit) });
                response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                response.responseCode = 400;
                var JsonStrings = JsonSerializer.Serialize(new { status = "Something went wrong" });
                response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                return response;
            }

        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            ResponseData Response = CashLimitChecking(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<CashLimitData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
