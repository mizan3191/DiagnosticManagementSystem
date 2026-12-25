using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.SET;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTPrescriptionViewModel(
        IAPTPrescription prescriptionMangr,
        ISettings settingsMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        public APT_PrescriptionDetailDTO? Detail { get; set; }
        public SET_CenterSettings Center { get; set; } = new();

        /// <summary>True when opened with ?print=1 (from a "Print" button in a new tab) — triggers the print dialog on load.</summary>
        public bool AutoPrint { get; set; }

        private readonly IAPTPrescription m_Prescription = prescriptionMangr;
        private readonly ISettings m_Settings = settingsMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int id)
        {
            try
            {
                AutoPrint = string.Equals(Request.Query["print"], "1", StringComparison.OrdinalIgnoreCase);
                Center = m_Settings.GetCenterSettings();
                Detail = m_Prescription.GetPrescriptionDetail(id);
                if (Detail != null)
                {
                    if (IsDoctorLogin && Detail.DoctorId != CurrentDoctorId)
                        return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });

                    Detail.Items = m_Prescription.GetPrescriptionItems_ByPrescriptionId(id);
                }
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        /// <summary>Formats a doctor name cleanly as "Dr. Name" (handles stored "Dr_" / "Dr." prefixes).</summary>
        public static string FormatDoctorName(string? rawName)
        {
            string name = (rawName ?? string.Empty).Trim().Replace('_', ' ');
            if (name.StartsWith("Dr. ", StringComparison.OrdinalIgnoreCase))
                name = name[4..].Trim();
            else if (name.StartsWith("Dr ", StringComparison.OrdinalIgnoreCase))
                name = name[3..].Trim();
            return string.IsNullOrWhiteSpace(name) ? "Doctor" : "Dr. " + name;
        }

        /// <summary>Formats frequency in smart Rx notation (e.g. "3x daily" → "1-1-1", "1-0-0" stays "1-0-0").</summary>
        public static string FormatSchedule(string? frequency)
        {
            string f = (frequency ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(f)) return string.Empty;

            return f.ToLowerInvariant() switch
            {
                "once daily" => "1-0-0",
                "twice daily" => "1-0-1",
                "3x daily" => "1-1-1",
                "4x daily" => "1-1-1-1",
                _ => f
            };
        }

        /// <summary>Formats duration cleanly (e.g. "8" → "8 Days", "1" → "1 Day", "3 days" → "3 Days").</summary>
        public static string FormatDuration(string? duration)
        {
            string d = (duration ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(d)) return string.Empty;

            if (int.TryParse(d, out int days) && days > 0)
                return days == 1 ? "1 Day" : $"{days} Days";

            return d;
        }

        /// <summary>
        /// Builds the left side of the smart Rx dosing line:
        /// e.g. "1-1-1-1  ·  After meals" (daily) or "0-0-1  ·  After meals  ·  Every 7 days" (when IntervalDays &gt; 1).
        /// </summary>
        public static string FormatDosingLeft(APT_PrescriptionItemDTO med)
        {
            string sched = FormatSchedule(med.Frequency);
            string inst = (med.Instructions ?? string.Empty).Trim();

            var parts = new List<string>();
            if (!string.IsNullOrEmpty(sched))
                parts.Add(sched);
            if (!string.IsNullOrEmpty(inst))
                parts.Add(inst);
            if (med.IntervalDays is > 1)
                parts.Add($"Every {med.IntervalDays.Value} days");

            return string.Join("  ·  ", parts);
        }
    }
}
