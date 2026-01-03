
using GOLDLOAN.GLModel;
using Microsoft.EntityFrameworkCore;
namespace GOLDLOAN.ModelClass.DateFormat
{
    public static class DateFunctions
    {

        public static DateTime sysdatewithtime(ModelContext db)
        {
            var date = db.Duals.FromSqlRaw("Select sysdate from dual;").ToListAsync();
            var timeonly = date.Result.Select(x => x.SysDate).SingleOrDefault();
            return timeonly;
        }


        public static DateTime sysdatewithouttime(ModelContext db)
        {
            var dateTimeResult = db.Duals.FromSqlRaw("SELECT SYSDATE FROM DUAL;").ToListAsync();

            // Extract the date part from the first (and only) result
            var dateOnly = dateTimeResult.Result.Select(x => x.SysDate).SingleOrDefault();
            var date = dateOnly.Date;
            return (DateTime)date;
        }

        public static string trimIP(string input)
        {
            string result = input.Split('!')[0];
            return result;
        }


 }
}
