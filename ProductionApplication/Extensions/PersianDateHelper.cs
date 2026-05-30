using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionApplication.Helper
{


        public static class PersianDateExtensions
        {
            private static readonly PersianCalendar Pc = new PersianCalendar();
            private static readonly DateTime MinSupported = new DateTime(622, 3, 22); 

            public static string ToShamsiDate(this DateTime date)
            {
                if (date == DateTime.MinValue) return "-";
                if (date < MinSupported) return "-";

                return $"{Pc.GetYear(date)}/{Pc.GetMonth(date):00}/{Pc.GetDayOfMonth(date):00}";
            }

            public static string ToShamsiDate(this DateTime? date)
            {
                if (!date.HasValue) return "-";
                return date.Value.ToShamsiDate();
            }

            public static string ToShamsiDateTime(this DateTime date)
            {
                if (date == DateTime.MinValue) return "-";
                if (date < MinSupported) return "-";

                var y = Pc.GetYear(date);
                var m = Pc.GetMonth(date);
                var d = Pc.GetDayOfMonth(date);

                return $"{y}/{m:00}/{d:00} {date:HH:mm}";
            }
        }
    


}
