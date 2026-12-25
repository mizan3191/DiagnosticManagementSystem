using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.SET;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTReportViewModel(IRPTReport reportMangr, IRPTTemplate templateMangr, IPTPatient patientMangr, ILABTestOrder orderMangr, ILABTest testMangr, IAPTAppointment appointmentMangr, ISettings settingsMangr, IDbLogger logger) : SecurityPage
    {
        // Doctor logins may open a patient's old reports (read-only) even without the Reports module
        protected override string ModuleKey => IsDoctorLogin ? string.Empty : SecurityModules.Reports;

        public SET_CenterSettings Center { get; set; } = new();
        public RPT_Report? Report { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientTitle { get; set; } = string.Empty;
        public string PatientCode { get; set; } = string.Empty;
        public string PatientGender { get; set; } = string.Empty;
        public string PatientAge { get; set; } = string.Empty;
        public string AgeSex { get; set; } = string.Empty;
        public string ReferredBy { get; set; } = "—";
        public string TestName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string BarcodeText { get; set; } = string.Empty;
        public DateTime? RegisteredOn { get; set; }
        public DateTime? CollectedOn { get; set; }
        public DateTime? ReceivedOn { get; set; }
        public DateTime? ReportedOn { get; set; }
        public string InterpretationHtml { get; set; } = string.Empty;
        public List<RPT_ReportImage> ReportImages { get; set; } = new();
        public bool AutoPrint { get; set; }
        public List<ReportFieldRow> ReportFields { get; set; } = new();

        private readonly IRPTReport m_Report = reportMangr;
        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly ILABTest m_Test = testMangr;
        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly ISettings m_Settings = settingsMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int id)
        {
            try
            {
                AutoPrint = string.Equals(Request.Query["print"], "1", StringComparison.OrdinalIgnoreCase);
                Center = m_Settings.GetCenterSettings();

                Report = m_Report.GetReport(id);
                if (Report == null) return Page();

                // Doctors may only view reports belonging to patients booked under their own name
                if (IsDoctorLogin)
                {
                    bool isOwnPatient = m_Appointment.GetAppointments_ByPatientId(Report.PatientId)
                        .Any(a => a.DoctorId == CurrentDoctorId!.Value);
                    if (!isOwnPatient)
                        return RedirectToPage("/Security/AccessDenied", new { module = SecurityModules.Appointments });
                }

                var patient = m_Patient.GetPatientDetail(Report.PatientId);
                PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}".Trim() : "—";
                PatientCode = patient?.PatientCode ?? "—";
                PatientGender = string.IsNullOrWhiteSpace(patient?.Gender) ? "—" : patient!.Gender;

                int ageYears = 0;
                if (patient != null && patient.DateOfBirth != default)
                {
                    ageYears = ReportSchema.CalculateAgeYears(patient.DateOfBirth, Report.RecordedOn);
                    PatientAge = ageYears <= 0 ? "Under 1 year" : $"{ageYears} years";
                }
                else
                {
                    PatientAge = "—";
                }

                PatientTitle = PatientGender switch
                {
                    "Male" => "Mr.",
                    "Female" => "Mrs.",
                    _ => string.Empty
                };

                string genderShort = PatientGender switch
                {
                    "Male" => "M",
                    "Female" => "F",
                    _ => "—"
                };

                if (patient != null && patient.DateOfBirth != default)
                {
                    if (ageYears >= 1)
                    {
                        AgeSex = $"{ageYears} YRS / {genderShort}";
                    }
                    else
                    {
                        DateTime asOf = Report.RecordedOn;
                        int months = Math.Max(0, (asOf.Year - patient.DateOfBirth.Year) * 12 + asOf.Month - patient.DateOfBirth.Month);
                        if (patient.DateOfBirth.Day > asOf.Day) months = Math.Max(0, months - 1);
                        AgeSex = $"{months} MONTHS / {genderShort}";
                    }
                }
                else
                {
                    AgeSex = $"— / {genderShort}";
                }

                var template = m_Template.GetTemplate(Report.TemplateId);
                TestName = template?.TemplateName ?? "—";

                // Per-report comments typed at result entry win; otherwise fall back to the template's default comments.
                string reportNotes = ReportNotes.Sanitize(Report.Interpretation);
                InterpretationHtml = !ReportNotes.IsBlank(reportNotes)
                    ? reportNotes
                    : ReportNotes.FromPlainText(template?.Interpretation);

                // Extra images attached to this report (ultrasound, X-ray, scan ...)
                ReportImages = m_Report.GetImages_ByReportId(Report.Id).ToList();

                // Linked lab order / test / doctor (used for the letterhead patient band)
                LAB_TestOrderItem? orderItem = Report.TestOrderItemId > 0 ? m_Order.GetTestOrderItem(Report.TestOrderItemId) : null;
                LAB_TestOrder? order = orderItem != null ? m_Order.GetTestOrder(orderItem.OrderId) : null;
                LAB_Test? test = orderItem != null && orderItem.TestId.HasValue ? m_Test.GetTest(orderItem.TestId.Value) : null;

                if (test != null)
                {
                    string? category = m_Test.GetAllTestCategories().FirstOrDefault(c => c.Id == test.CategoryId)?.Name;
                    CategoryName = string.IsNullOrWhiteSpace(category) ? TestName : category!.ToUpperInvariant();
                }
                else
                {
                    CategoryName = TestName.ToUpperInvariant();
                }

                if (order?.AppointmentId != null && order.AppointmentId > 0)
                {
                    var appt = m_Appointment.GetAppointmentDetail(order.AppointmentId.Value);
                    if (appt != null && !string.IsNullOrWhiteSpace(appt.DoctorName))
                    {
                        ReferredBy = string.IsNullOrWhiteSpace(appt.DoctorSpecialization)
                            ? appt.DoctorName
                            : $"{appt.DoctorName} ({appt.DoctorSpecialization})";
                    }
                }

                DateTime orderDate = order?.OrderDate ?? Report.RecordedOn;
                RegisteredOn = order?.RecordedOn ?? Report.RecordedOn;
                CollectedOn = orderDate;
                ReceivedOn = orderDate;
                ReportedOn = Report.RecordedOn;
                BarcodeText = PatientCode;

                List<ReportTemplateField> fields = ReportSchema.ParseFields(template?.FieldsJson);
                Dictionary<string, JsonElement> data = ParseData(Report.ReportDataJson);

                foreach (ReportTemplateField f in fields)
                {
                    string label = f.Label ?? string.Empty;

                    if (f.IsHeading)
                    {
                        ReportFields.Add(new ReportFieldRow { Label = label, IsHeading = true });
                        continue;
                    }

                    // Reference range for THIS patient (age + sex)
                    ReportReferenceRange? range = ReportSchema.ResolveRange(f, patient?.Gender, ageYears);
                    string rangeText = ReportSchema.FormatRange(range, f.Unit);
                    string value = string.Empty;
                    string flag = string.Empty;

                    if (data.TryGetValue(label, out JsonElement el))
                    {
                        if (el.ValueKind == JsonValueKind.Object)
                        {
                            // New format: { "v": value, "r": reference, "f": flag } stored at entry time
                            if (el.TryGetProperty("v", out JsonElement v) && v.ValueKind == JsonValueKind.String)
                                value = v.GetString() ?? string.Empty;

                            if (el.TryGetProperty("r", out JsonElement r) && r.ValueKind == JsonValueKind.String)
                            {
                                string? storedRange = r.GetString();
                                if (!string.IsNullOrWhiteSpace(storedRange)) rangeText = storedRange!;
                            }

                            if (el.TryGetProperty("f", out JsonElement fl) && fl.ValueKind == JsonValueKind.String)
                                flag = fl.GetString() ?? string.Empty;
                        }
                        else if (el.ValueKind == JsonValueKind.String)
                        {
                            // Legacy reports stored plain values: { "Hemoglobin": "13.5" }
                            value = el.GetString() ?? string.Empty;
                        }
                    }

                    if (string.IsNullOrEmpty(flag))
                        flag = ReportSchema.EvaluateFlag(value, range);

                    ReportFields.Add(new ReportFieldRow
                    {
                        Label = label,
                        Value = string.IsNullOrWhiteSpace(value) ? "—" : value,
                        Unit = f.Unit ?? string.Empty,
                        ReferenceRange = string.IsNullOrWhiteSpace(rangeText) ? "—" : rangeText,
                        Flag = flag
                    });
                }

                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private static Dictionary<string, JsonElement> ParseData(string? json)
        {
            var result = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(json)) return result;

            try
            {
                using JsonDocument doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return result;
                foreach (JsonProperty prop in doc.RootElement.EnumerateObject())
                    result[prop.Name] = prop.Value.Clone();
            }
            catch (JsonException)
            {
                // Ignore malformed data — the report will show fields with "—" values
            }
            return result;
        }
    }

    public class ReportFieldRow
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string ReferenceRange { get; set; } = string.Empty;
        public string Flag { get; set; } = string.Empty;
        public bool IsHeading { get; set; }
    }
}
