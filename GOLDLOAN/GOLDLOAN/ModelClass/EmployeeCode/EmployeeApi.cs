using GOLDLOAN.GLModel;
using GOLDLOAN.ModelClass.DateFormat;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GOLDLOAN.ModelClass.EmployeeCode
{
    public class EmployeeApi:BaseApi
    {
        public EmployeeData  Data{ get; set; }

        ResponseData _response=new ResponseData();


        public ResponseData EmployeeChecking(DbContext[] db)
        {
            return EmployeeCheck(db);
        }
        public ResponseData EmployeeCheck(DbContext[] db)
        {
            try
            {
                ModelContext glContext = (ModelContext)db[0];

                if (Data.Flag == 1)
                {
                    var PostIds = new List<int> { 1, 10, 198, 136, 197, 199, 240 };
                    var Empcode1 = glContext.EmployeeMasters.Where(x => x.EmpCode == Data.EmployeeCode && PostIds.Contains((int)x.PostId)).Select(x => new { x.EmpCode, x.EmpName }).SingleOrDefault();
                    if (Empcode1 == null)
                    {
                        Console.WriteLine("Please Enter ABH/BH Employee Code");
                        _response.responseCode = 200;
                        var JsonStrings = JsonSerializer.Serialize(new { status = "Please enter valid employee code" });
                        _response.data = JsonSerializer.Deserialize<dynamic>(JsonStrings);
                        return _response;

                    }
                    _response.responseCode = 200;

                    var JsonString3 = JsonSerializer.Serialize(new { status = "Success", employeeCode =Empcode1.EmpName });
                    _response.data = JsonSerializer.Deserialize<dynamic>(JsonString3);
                    return _response;



                }



                else if (Data.Flag == 2)
                {
                    var statusIds = new List<int> { 9, 10 };
                    var Ids = new List<int> { 1, 10, 198, 136, 197, 199, 240 };

                    //var Ids = new List<int> { 136, 197, 199 };
                    //var balanceamount = glContext.TakeoverloanMsts

                    //                    .Where(x => x.CustId == Data.custid && !statusIds.Contains(x.StatusId) &&
                    //                    x.TraDt == DateFunctions.sysdatewithouttime(glContext)).Sum(x => x.TakeoverAmt);

                    //var maxtakeoveramount = glContext.GeneralParameters.Where(x => x.FirmId == 2 && x.ModuleId == 7 && x.ParmtrId == 202).Select(x => x.ParmtrValue).SingleOrDefault();

                    //if (balanceamount + Data.takeoveramount >= Convert.ToDecimal(maxtakeoveramount))
                    //{
                    var Empcode2 = glContext.EmployeeMasters.
                                      Where(x => x.EmpCode == Data.EmployeeCode && Ids.Contains((int)x.PostId)).Select(x => new { x.EmpCode, x.EmpName }).SingleOrDefault();
                        if (Empcode2 == null)
                        {

                            Console.WriteLine("Please Enter AM/AH Employee Code");
                            _response.responseCode = 200;

                            var JsonString2 = JsonSerializer.Serialize(new { status = "Please enter valid employee code or Please Enter AM/AH Employee Code" });
                            _response.data = JsonSerializer.Deserialize<dynamic>(JsonString2);
                            return _response;

                        }
                        _response.responseCode = 200;

                        var JsonString4 = JsonSerializer.Serialize(new { status = "Success" , employeeName=Empcode2.EmpName});
                        _response.data = JsonSerializer.Deserialize<dynamic>(JsonString4);
                        return _response;
                         
                    //}
                    //var employeecode = glContext.EmployeeMasters.Where(x => x.EmpCode == Data.EmployeeCode).Select(x=> new { x.EmpCode ,x.EmpName}).SingleOrDefault();
                    //if (employeecode == null) {

                    //    _response.responseCode = 200;

                    //    var JsonString5 = JsonSerializer.Serialize(new { status = "Please enter valid employee code" });
                    //    _response.data = JsonSerializer.Deserialize<dynamic>(JsonString5);
                    //    return _response;
                    //}
                    //else {
                    //    _response.responseCode = 200;

                    //    var JsonString3 = JsonSerializer.Serialize(new { status = "Success" , employeeName = employeecode.EmpName });
                    //    _response.data = JsonSerializer.Deserialize<dynamic>(JsonString3);
                    //    return _response;

                    //}

                }

                else
                {
                    _response.responseCode = 400;

                    var JsonString4 = JsonSerializer.Serialize(new { status = "Wrong flag"});
                    _response.data = JsonSerializer.Deserialize<dynamic>(JsonString4);
                    return _response;

                }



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
        ResponseData Response = EmployeeChecking(db);
        return Response;
       }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<EmployeeData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }


    }


}

