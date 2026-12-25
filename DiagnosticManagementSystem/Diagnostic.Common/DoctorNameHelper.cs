namespace Diagnostic.Common
{
    /// <summary>Normalizes doctor names before storing in dbo.Doctors so the UI renders "Dr. Name" without doubling "Dr.".</summary>
    public static class DoctorNameHelper
    {
        public static (string FirstName, string LastName) StripTitle(string? firstName, string? lastName)
        {
            string first = (firstName ?? string.Empty).Trim();
            string last = (lastName ?? string.Empty).Trim();

            if (string.Equals(first, "Dr", StringComparison.OrdinalIgnoreCase)
                || string.Equals(first, "Dr.", StringComparison.OrdinalIgnoreCase))
            {
                return string.IsNullOrEmpty(last) ? (first, string.Empty) : (last, string.Empty);
            }

            if (first.StartsWith("Dr. ", StringComparison.OrdinalIgnoreCase))
                first = first[4..].Trim();
            else if (first.StartsWith("Dr ", StringComparison.OrdinalIgnoreCase))
                first = first[3..].Trim();

            return (first, last);
        }
    }
}
