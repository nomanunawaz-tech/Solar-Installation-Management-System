using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FinalProject_G29.BL
{
    public static class ValidationHelper
    {
        public static string? RequireText(string? value, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
                return field + " is required.";
            return null;
        }

        public static string? RequireCombo(ComboBox cmb, string field)
        {
            if (cmb.SelectedIndex <= 0 || cmb.Text.StartsWith("--"))
                return "Select " + field + ".";
            return null;
        }

        public static string? Email(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            if (!value.Contains('@') || !value.Contains('.'))
                return "Enter a valid email address.";
            return null;
        }

        public static string? Phone(string? value)
        {
            var err = RequireText(value, "Phone");
            if (err != null) return err;
            if (value!.Length < 10)
                return "Phone number is too short.";
            return null;
        }

        public static string? DecimalValue(string? value, string field, out decimal result)
        {
            result = 0;
            var err = RequireText(value, field);
            if (err != null) return err;
            if (!decimal.TryParse(value!.Replace(",", ""), out result))
                return field + " must be a number.";
            if (result < 0)
                return field + " cannot be negative.";
            return null;
        }

        public static string? PositiveDecimal(string? value, string field, out decimal result)
        {
            var err = DecimalValue(value, field, out result);
            if (err != null) return err;
            if (result <= 0)
                return field + " must be greater than zero.";
            return null;
        }

        public static string? IntValue(string? value, string field, out int result)
        {
            result = 0;
            var err = RequireText(value, field);
            if (err != null) return err;
            if (!int.TryParse(value!.Replace(",", ""), out result))
                return field + " must be a whole number.";
            if (result < 0)
                return field + " cannot be negative.";
            return null;
        }

        public static string? PositiveInt(string? value, string field, out int result)
        {
            var err = IntValue(value, field, out result);
            if (err != null) return err;
            if (result <= 0)
                return field + " must be at least 1.";
            return null;
        }

        public static string? DateOrder(DateTime start, DateTime end)
        {
            if (end < start)
                return "End date cannot be before start date.";
            return null;
        }

        public static string? Cnic(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            if (!Regex.IsMatch(value, @"^\d{5}-\d{7}-\d$"))
                return "CNIC format should be 12345-1234567-1.";
            return null;
        }

        public static string? FirstError(params string?[] errors)
        {
            foreach (var e in errors)
                if (e != null) return e;
            return null;
        }
    }
}
