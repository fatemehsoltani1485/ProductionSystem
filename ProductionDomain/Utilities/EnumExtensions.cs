using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace ProductionDomain.Utilities
{
    public static class EnumExtensions
    {
        public static int ToValue<T>(this T input) where T : struct
        {
            return Convert.ToInt32(input);
        }

        public static string ToDisplay(this Enum value)
        {
            if (value == null)
                return "-";

            var type = value.GetType();

            var member = type.GetMember(value.ToString()).FirstOrDefault();

            if (member == null)
                return value.ToString();

            var attr = member.GetCustomAttribute<DisplayAttribute>();

            if (attr != null && !string.IsNullOrWhiteSpace(attr.Name))
                return attr.Name;

            return value.ToString();
        }
    }
}