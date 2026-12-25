using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Diagnostic.Domain.RPT
{
    /// <summary>
    /// One parameter of a report template. Stored in RPT_ReportTemplates.FieldsJson as a JSON array.
    /// Each field carries its own age/sex-specific reference values so every test's report is fully dynamic.
    /// </summary>
    public class ReportTemplateField
    {
        public string Label { get; set; } = string.Empty;

        /// <summary>number | text | textarea | select | heading</summary>
        public string Type { get; set; } = "text";

        public string Unit { get; set; } = string.Empty;

        /// <summary>Comma-separated choices, used when Type = select.</summary>
        public string Options { get; set; } = string.Empty;

        public List<ReportReferenceRange> Ranges { get; set; } = new();

        [JsonIgnore]
        public bool IsHeading => string.Equals(Type, "heading", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Normal (reference) value for one sex and one age band (completed years, both bounds inclusive).
    /// Either numeric Min/Max (auto High/Low flagging) or free Text (e.g. "Negative").
    /// </summary>
    public class ReportReferenceRange
    {
        /// <summary>Any | Male | Female</summary>
        public string Gender { get; set; } = "Any";

        public decimal? MinAge { get; set; } = 0;

        public decimal? MaxAge { get; set; } = 120;

        public decimal? Min { get; set; }

        public decimal? Max { get; set; }

        public string? Text { get; set; }
    }

    /// <summary>Saved result for one field in RPT_Reports.ReportDataJson: { "v": value, "r": reference, "f": flag }.</summary>
    public class ReportFieldValue
    {
        public string? V { get; set; }
        public string? R { get; set; }
        public string? F { get; set; }
    }

    /// <summary>Shared helpers for template JSON, age calculation, range resolution and flagging.</summary>
    public static class ReportSchema
    {
        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static List<ReportTemplateField> ParseFields(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<ReportTemplateField>();
            try
            {
                return JsonSerializer.Deserialize<List<ReportTemplateField>>(json, JsonOptions) ?? new List<ReportTemplateField>();
            }
            catch (JsonException)
            {
                return new List<ReportTemplateField>();
            }
        }

        public static string SerializeFields(IEnumerable<ReportTemplateField> fields)
        {
            return JsonSerializer.Serialize(fields, JsonOptions);
        }

        /// <summary>Completed years between date of birth and the given date.</summary>
        public static int CalculateAgeYears(DateTime dateOfBirth, DateTime asOf)
        {
            if (dateOfBirth == default || dateOfBirth.Date > asOf.Date) return 0;
            int years = asOf.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > asOf.Date.AddYears(-years)) years--;
            return Math.Max(0, years);
        }

        /// <summary>
        /// Picks the reference range for the patient: gender + age match first, then Any-gender + age,
        /// then gender only, then Any, then the first range defined.
        /// </summary>
        public static ReportReferenceRange? ResolveRange(ReportTemplateField field, string? gender, int ageYears)
        {
            List<ReportReferenceRange>? ranges = field.Ranges;
            if (ranges == null || ranges.Count == 0) return null;

            string g = (gender ?? string.Empty).Trim();
            bool hasGender = g.Length > 0 && !string.Equals(g, "Any", StringComparison.OrdinalIgnoreCase);

            bool MatchesGender(ReportReferenceRange r) =>
                hasGender && string.Equals((r.Gender ?? "Any").Trim(), g, StringComparison.OrdinalIgnoreCase);

            bool IsAny(ReportReferenceRange r)
            {
                string rg = (r.Gender ?? "Any").Trim();
                return rg.Length == 0 || string.Equals(rg, "Any", StringComparison.OrdinalIgnoreCase);
            }

            bool MatchesAge(ReportReferenceRange r) =>
                ageYears >= (r.MinAge ?? 0) && ageYears <= (r.MaxAge ?? 120);

            return ranges.FirstOrDefault(r => MatchesGender(r) && MatchesAge(r))
                ?? ranges.FirstOrDefault(r => IsAny(r) && MatchesAge(r))
                ?? ranges.FirstOrDefault(MatchesGender)
                ?? ranges.FirstOrDefault(IsAny)
                ?? ranges[0];
        }

        public static string FormatRange(ReportReferenceRange? range, string? unit)
        {
            if (range == null) return string.Empty;

            string numeric = string.Empty;
            if (range.Min.HasValue && range.Max.HasValue)
                numeric = $"{FormatNumber(range.Min.Value)} – {FormatNumber(range.Max.Value)}";
            else if (range.Min.HasValue)
                numeric = $"≥ {FormatNumber(range.Min.Value)}";
            else if (range.Max.HasValue)
                numeric = $"≤ {FormatNumber(range.Max.Value)}";

            string text = (range.Text ?? string.Empty).Trim();

            if (numeric.Length > 0)
            {
                string result = numeric;
                if (!string.IsNullOrWhiteSpace(unit)) result += " " + unit.Trim();
                if (text.Length > 0) result += $" ({text})";
                return result;
            }

            return text;
        }

        /// <summary>Returns "High", "Low", "Normal" or empty when the value is not numeric or the range is text-only.</summary>
        public static string EvaluateFlag(string? value, ReportReferenceRange? range)
        {
            if (range == null || string.IsNullOrWhiteSpace(value)) return string.Empty;
            if (!range.Min.HasValue && !range.Max.HasValue) return string.Empty;

            if (!decimal.TryParse(value.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal num))
                return string.Empty;

            if (range.Min.HasValue && num < range.Min.Value) return "Low";
            if (range.Max.HasValue && num > range.Max.Value) return "High";
            return "Normal";
        }

        public static string FormatNumber(decimal value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }
    }
}
