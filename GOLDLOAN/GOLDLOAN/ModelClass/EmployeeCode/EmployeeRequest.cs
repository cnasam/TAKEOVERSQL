

namespace GOLDLOAN.ModelClass.EmployeeCode
{
    public class EmployeeRequest:Request
    {
        public EmployeeRequest()
        {
            Requesttype = "EmployeeRequest";
        }
        public EmployeeApi Data { get => (EmployeeApi)base.Data; set => base.Data = (EmployeeApi)value; }

    }
}
