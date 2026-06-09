using MySqlConnector;

namespace FinalProject_G29.DAL
{
    internal static class DalHelper
    {
        internal static DateOnly ReadDateOnly(MySqlDataReader r, string col)
        {
            return DateOnly.FromDateTime(r.GetDateTime(col));
        }

        internal static DateOnly? ReadDateOnlyNull(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : DateOnly.FromDateTime(r.GetDateTime(i));
        }

        internal static TimeOnly? ReadTimeOnlyNull(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            if (r.IsDBNull(i))
                return null;
            return TimeOnly.FromTimeSpan(r.GetTimeSpan(i));
        }

        internal static string? ReadStringNull(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetString(i);
        }

        internal static int? ReadIntNull(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetInt32(i);
        }

        internal static long? ReadLongNull(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetInt64(i);
        }

        internal static decimal? ReadDecimalNull(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetDecimal(i);
        }

        internal static DateTime? ReadDateTimeNull(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetDateTime(i);
        }

        internal static bool ReadBool(MySqlDataReader r, string col)
        {
            return r.GetBoolean(col);
        }

        internal static object DbValue(object? value)
        {
            return value ?? DBNull.Value;
        }
    }
}
