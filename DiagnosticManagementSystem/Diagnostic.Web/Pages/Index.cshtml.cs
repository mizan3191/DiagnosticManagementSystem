using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.FIN;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages
{
    [Authorize]
    public class IndexModel(
        IAPTAppointment aptMangr,
        IPTPatient patientMangr,
        ILABTestOrder testOrderMangr,
        IFINTransaction transMangr,
        IDbLogger logger) : SecurityPage
    {
        // Doctor logins land here after sign-in; they don't need the Dashboard module permission
        protected override string ModuleKey => IsDoctorLogin ? string.Empty : SecurityModules.Dashboard;
        public int TotalPatients { get; set; }
        public int TodayAppointments { get; set; }
        public int PendingTests { get; set; }
        public decimal TodayRevenue { get; set; }
        public IList<APT_AppointmentListDTO> TodayAppointmentList { get; set; } = new List<APT_AppointmentListDTO>();

        /// <summary>True when the signed-in account is a doctor login (doctor-focused dashboard).</summary>
        public bool DoctorMode => IsDoctorLogin;

        public string DoctorName { get; set; } = string.Empty;

        private readonly IAPTAppointment m_Apt = aptMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ILABTestOrder m_TestOrder = testOrderMangr;
        private readonly IFINTransaction m_Trans = transMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                if (IsDoctorLogin)
                {
                    // Doctors only see their own booked patients (nothing else from the clinic)
                    DoctorName = User.FindFirst("fullname")?.Value ?? string.Empty;
                    var myAppointments = m_Apt.GetAppointments_ByDoctorId(CurrentDoctorId!.Value);
                    TodayAppointmentList = myAppointments
                        .Where(a => a.AppointmentDate.Date == DateTime.Today)
                        .ToList();
                    TodayAppointments = TodayAppointmentList.Count;
                    TotalPatients = myAppointments
                        .Select(a => a.PatientCode)
                        .Where(c => !string.IsNullOrWhiteSpace(c))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Count();
                    return;
                }

                TodayAppointmentList = m_Apt.GetAppointments_ByDate(DateTime.Today);
                TodayAppointments = TodayAppointmentList.Count;
                TotalPatients = m_Patient.GetAllPatients().Count;
                PendingTests = m_TestOrder.GetPendingTestCount();
                TodayRevenue = m_Trans.GetDailySummary(DateTime.Today).TotalIncome;
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
