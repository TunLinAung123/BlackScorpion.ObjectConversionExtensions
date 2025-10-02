using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackScorpion.ObjectConversionExtensions
{
    /// <summary>
    /// Object တွေကို နောက်ထပ် Data Type (Int, Short, Long, Boolean, DateTime, Char) တွေသို့ လွယ်ကူစွာ ပြောင်းနိုင်ရန်အတွက်
    /// Extension Method များနှင့် Utility Method များ ပါဝင်သော Helper Class ဖြစ်သည်။
    /// နံပါတ်၊ Boolean၊ DateTime စစ်ခြင်း၊ Format ပြောင်းခြင်း စသည့် အသုံးဝင် Function များပါဝင်သည်။
    /// </summary>
    public static class Helper
    {
        /// <summary>
        /// Object ကနေ Int32 ကို ပြောင်းမယ်။
        /// </summary>
        /// <param name="currentValue">လက်ရှိ object ရဲ့ တန်ဖိုး။</param>
        /// <param name="defaultValue">ပြောင်းလို့မရရင် အသုံးပြုမယ့် default တန်ဖိုး။</param>
        /// <returns>ပြန်ပေးမယ့် Int32 တန်ဖိုး။</returns>
        public static int ToInt(this object currentValue, int defaultValue = 0)
        {
            if (currentValue == null || currentValue == DBNull.Value)
                return defaultValue;

            if (currentValue is int intValue)
                return intValue;

            if (currentValue is IConvertible convertible)
            {
                try
                {
                    return convertible.ToInt32(CultureInfo.InvariantCulture);
                }
                catch { }
            }

            if (int.TryParse(Convert.ToString(currentValue, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out int result))
                return result;

            return defaultValue;
        }

        /// <summary>
        /// Object ကနေ Int16 ကို ပြောင်းမယ်။
        /// </summary>
        /// <param name="currentValue">လက်ရှိ object ရဲ့ တန်ဖိုး။</param>
        /// <param name="defaultValue">ပြောင်းလို့မရရင် အသုံးပြုမယ့် default တန်ဖိုး။</param>
        /// <returns>ပြန်ပေးမယ့် Int16 တန်ဖိုး။</returns>
        public static short ToShort(this object currentValue, short defaultValue)
        {
            if (currentValue == null || currentValue == DBNull.Value)
                return defaultValue;

            if (currentValue is short shortValue)
                return shortValue;

            if (currentValue is IConvertible convertible)
            {
                try
                {
                    return convertible.ToInt16(CultureInfo.InvariantCulture);
                }
                catch { }
            }

            if (short.TryParse(Convert.ToString(currentValue, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out short result))
                return result;

            return defaultValue;
        }

        /// <summary>
        /// Object ကနေ Int64 ကို ပြောင်းမယ်。
        /// </summary>
        /// <param name="currentValue">လက်ရှိ object ရဲ့ တန်ဖိုး။</param>
        /// <param name="defaultValue">ပြောင်းလို့မရရင် အသုံးပြုမယ့် default တန်ဖိုး။</param>
        /// <returns>ပြန်ပေးမယ့် Int64 တန်ဖိုး။</returns>
        public static long ToLong(this object currentValue, long defaultValue)
        {
            if (currentValue == null || currentValue == DBNull.Value)
                return defaultValue;

            if (currentValue is long longValue)
                return longValue;

            if (currentValue is IConvertible convertible)
            {
                try
                {
                    return convertible.ToInt64(CultureInfo.InvariantCulture);
                }
                catch { }
            }

            if (long.TryParse(Convert.ToString(currentValue, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out long result))
                return result;

            return defaultValue;
        }

        /// <summary>
        /// Object ကနေ Boolean ကို ပြောင်းမယ်။
        /// </summary>
        /// <param name="currentValue">လက်ရှိ object ရဲ့ တန်ဖိုး။</param>
        /// <param name="defaultValue">ပြောင်းလို့မရရင် အသုံးပြုမယ့် default တန်ဖိုး။</param>
        /// <returns>ပြန်ပေးမယ့် Boolean တန်ဖိုး။</returns>
        public static bool ToBoolean(this object currentValue, bool defaultValue)
        {
            if (currentValue == null || currentValue == DBNull.Value)
                return defaultValue;

            if (currentValue is bool boolValue)
                return boolValue;

            if (currentValue is string str)
            {
                if (bool.TryParse(str, out bool result))
                    return result;
            }

            try
            {
                return Convert.ToBoolean(currentValue, CultureInfo.InvariantCulture);
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Object ကနေ DateTime ကို ပြောင်းမယ်။
        /// </summary>
        /// <param name="currentValue">လက်ရှိ object ရဲ့ တန်ဖိုး။</param>
        /// <returns>ပြန်ပေးမယ့် DateTime တန်ဖိုး။</returns>
        public static DateTime ToDateTime(this object currentValue)
        {
            if (currentValue == null || currentValue == DBNull.Value)
                throw new InvalidCastException("Can't Cast null or DBNull to DateTime.");

            if (currentValue is DateTime dt)
                return dt;

            if (currentValue is string str)
            {
                if (DateTime.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                    return result;
            }

            try
            {
                return Convert.ToDateTime(currentValue, CultureInfo.InvariantCulture);
            }
            catch
            {
                throw new InvalidCastException($"Can't Cast {currentValue.GetType()} to DateTime.");
            }
        }

        /// <summary>
        /// String ကနေ Char ကို ပြောင်းမယ်။
        /// </summary>
        /// <param name="currentValue">လက်ရှိ string ရဲ့ တန်ဖိုး။</param>
        /// <returns>ပြန်ပေးမယ့် Char တန်ဖိုး။</returns>
        public static char ToChar(this string currentValue)
        {
            if (string.IsNullOrEmpty(currentValue))
                throw new InvalidCastException("Can't Cast null or empty string to Char.");

            if (currentValue.Length == 1)
                return currentValue[0];

            try
            {
                return Convert.ToChar(currentValue, CultureInfo.InvariantCulture);
            }
            catch
            {
                throw new InvalidCastException($"Can't Cast {currentValue} to Char.");
            }
        }

        /// <summary>
        /// Date ကို Database ထဲသို့ သိမ်းရန် Format ပြောင်းမယ်။
        /// </summary>
        /// <param name="date">Date format string</param>
        /// <returns>Database ထဲသို့ သိမ်းရန် string format</returns>
        public static string DateToDB(this string date)
        {
            var dt = date.ToDateTime();
            return dt.ToString("MMddyyyy", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// ယခု DateTime ကို Database Format ပြောင်းမယ်။
        /// </summary>
        /// <param name="currentDate">လက်ရှိ DateTime တန်ဖိုး။</param>
        /// <returns>Database ထဲသို့ သိမ်းရန် string format</returns>
        public static string GetCurrentDate(this DateTime currentDate)
        {
            return currentDate.ToString("MMddyyyy", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// DateTime ကို ပြသရန် Format ပြောင်းမယ်။
        /// </summary>
        /// <param name="date">ပြသရန် DateTime တန်ဖိုး။</param>
        /// <returns>ပြသရန် string format</returns>
        public static string DateToDisp(this string date)
        {
            var dt = date.ToDateTime();
            return dt.ToString("dd MM yyyy", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Database မှ DateTime Format ကို ပြန်ယူမယ်။
        /// </summary>
        /// <param name="date">Database DateTime format string</param>
        /// <returns>ပြန်ပေးမယ့် DateTime string format</returns>
        public static string GetDateFromDBDate(this string date)
        {
            if (string.IsNullOrWhiteSpace(date))
                return string.Empty;

            var padded = date.Trim().PadLeft(8, '0');
            var month = padded.Substring(0, 2);
            var day = padded.Substring(2, 2);
            var year = padded.Substring(4, 4);
            var formatted = $"{month}/{day}/{year}";
            return DateToDisp(formatted);
        }

        /// <summary>
        /// Date မှ Month ကို ပြန်ယူမယ်။
        /// </summary>
        /// <param name="date">Date string</param>
        /// <returns>Month string</returns>
        public static string GetMonth(this string date)
        {
            var dateToDB = DateToDB(date);
            return dateToDB.Substring(0, 2);
        }

        /// <summary>
        /// Date မှ Year ကို ပြန်ယူမယ်။
        /// </summary>
        /// <param name="date">Date string</param>
        /// <returns>Year string</returns>
        public static string GetYear(this string date)
        {
            var dateToDB = DateToDB(date);
            return dateToDB.Substring(4, 4);
        }

        /// <summary>
        /// Date မှ Date ကို ပြန်ယူမယ်။
        /// </summary>
        /// <param name="date">Date string</param>
        /// <returns>Date string</returns>
        public static string GetDate(this string date)
        {
            var dateToDB = DateToDB(date);
            return dateToDB.Substring(2, 2);
        }

        /// <summary>
        /// Object တန်ဖိုးသည် နံပါတ်ဖြစ်/မဖြစ် စစ်မယ်။
        /// </summary>
        /// <param name="value">စစ်ရန် object တန်ဖိုး။</param>
        /// <returns>နံပါတ်ဖြစ်/မဖြစ် boolean တန်ဖိုး</returns>
        public static bool IsNumeric(this object value)
        {
            if (value == null || value == DBNull.Value)
                return false;

            if (value is double || value is float || value is decimal ||
                value is int || value is long || value is short ||
                value is uint || value is ulong || value is ushort ||
                value is byte || value is sbyte)
                return true;

            if (value is string str)
                return str.IsNumeric();

            var strValue = Convert.ToString(value, CultureInfo.InvariantCulture);
            return !string.IsNullOrEmpty(strValue) && strValue.IsNumeric();
        }

        /// <summary>
        /// String တန်ဖိုးသည် နံပါတ်ဖြစ်/မဖြစ် စစ်မယ်။
        /// </summary>
        /// <param name="value">စစ်ရန် string တန်ဖိုး။</param>
        /// <returns>နံပါတ်ဖြစ်/မဖြစ် boolean တန်ဖိုး</returns>
        public static bool IsNumeric(this string value)
        {
            return double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Object တန်ဖိုးသည် Integer ဖြစ်/မဖြစ် စစ်မယ်။
        /// </summary>
        /// <param name="value">စစ်ရန် object တန်ဖိုး။</param>
        /// <returns>Integer ဖြစ်/မဖြစ် boolean တန်ဖိုး</returns>
        public static bool IsInteger(this object value)
        {
            if (value == null || value == DBNull.Value)
                return false;

            if (value is int)
                return true;

            if (value is string str)
                return str.IsInteger();

            // Try to convert to string safely
            var strValue = Convert.ToString(value, CultureInfo.InvariantCulture);
            return !string.IsNullOrEmpty(strValue) && strValue.IsInteger();
        }

        /// <summary>
        /// String တန်ဖိုးသည် Boolean ဖြစ်/မဖြစ် စစ်မယ်။
        /// </summary>
        /// <param name="value">စစ်ရန် string တန်ဖိုး။</param>
        /// <returns>Boolean ဖြစ်/မဖြစ် boolean တန်ဖိုး</returns>
        public static bool IsBoolean(this string value)
        {
            return bool.TryParse(value, out _);
        }

        /// <summary>
        /// Object တန်ဖိုးသည် Boolean ဖြစ်/မဖြစ် စစ်မယ်။
        /// </summary>
        /// <param name="value">စစ်ရန် object တန်ဖိုး။</param>
        /// <returns>Boolean ဖြစ်/မဖြစ် boolean တန်ဖိုး</returns>
        public static bool IsBoolean(this object value)
        {
            var strValue = value?.ToString();
            return !string.IsNullOrEmpty(strValue) && strValue.IsBoolean();
        }

        /// <summary>
        /// String တန်ဖိုး၏ နောက်ဆုံးပိုင်းမှ length အတိုင်း ဖြတ်ယူမယ်။
        /// </summary>
        /// <param name="str">string တန်ဖိုး။</param>
        /// <param name="length">ဖြတ်ယူမယ့် အရှည်။</param>
        /// <returns>ဖြတ်ယူပြီးသော string တန်ဖိုး</returns>
        public static string Right(this string str, int length)
        {
            if (string.IsNullOrEmpty(str) || length <= 0 || length > str.Length)
                return string.Empty;
            return str.Substring(str.Length - length, length);
        }
    }
}
