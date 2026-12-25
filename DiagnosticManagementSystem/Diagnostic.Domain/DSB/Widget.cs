using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Diagnostic.Domain.DSB
{
    /// <summary>Per-user dashboard widget assignment stored in dbo.DSB_Widgets.</summary>
    public class Widget
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public WidgetComponents WidgetComponentId { get; set; }
        public WidgetType WidgetType { get; set; }
        public int WidgetOrder { get; set; }
        public bool IsMyStuff { get; set; }
    }

    /// <summary>
    /// Each enum name matches its ViewComponent class name (minus the "ViewComponent" suffix)
    /// and view folder: Pages/Shared/Components/{Name}/Default.cshtml.
    /// </summary>
    public enum WidgetComponents
    {
        [Display(GroupName = "Overview", Name = "Total Patients (Stat Card)"), Category("Admin,Receptionist,Nurse,Accountant")]
        TotalPatientsStatWidget = 1,

        [Display(GroupName = "Overview", Name = "Appointments Today (Stat Card)"), Category("Admin,Receptionist,Nurse")]
        TodayAppointmentsStatWidget = 2,

        [Display(GroupName = "Laboratory", Name = "Pending Lab Tests (Stat Card)"), Category("Admin,Lab Technician")]
        PendingLabTestsStatWidget = 3,

        [Display(GroupName = "Finance", Name = "Revenue Today (Stat Card)"), Category("Admin,Accountant")]
        TodayRevenueStatWidget = 4,

        [Display(GroupName = "Doctor", Name = "My Patients Today (Stat Card)"), Category("Doctor")]
        DoctorTodayPatientsStatWidget = 5,

        [Display(GroupName = "Doctor", Name = "My Total Patients (Stat Card)"), Category("Doctor")]
        DoctorTotalPatientsStatWidget = 6,

        [Display(GroupName = "Overview", Name = "Quick Actions (Staff)"), Category("Admin,Receptionist,Nurse,Accountant")]
        StaffQuickActionsWidget = 10,

        [Display(GroupName = "Doctor", Name = "Quick Actions (Doctor)"), Category("Doctor")]
        DoctorQuickActionsWidget = 11,

        [Display(GroupName = "Appointments", Name = "Today's Appointments Table"), Category("Admin,Receptionist,Nurse,Lab Technician")]
        TodayAppointmentsListWidget = 20,

        [Display(GroupName = "Doctor", Name = "My Patients Today Table"), Category("Doctor")]
        DoctorTodayPatientsListWidget = 21
    }

    public enum WidgetType
    {
        [Display(Name = "Essential", GroupName = "#0DCAF0")]
        Essentials = 0,

        [Display(Name = "Alerts", GroupName = "#DC3545")]
        Alert = 1,

        [Display(Name = "Notifications", GroupName = "#FFC107")]
        Notification = 2
    }

    public static class WidgetExtensions
    {
        public static string GetDisplayName(this WidgetComponents widget)
        {
            var member = typeof(WidgetComponents).GetField(widget.ToString());
            return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? widget.ToString();
        }

        public static string GetGroupName(this WidgetComponents widget)
        {
            var member = typeof(WidgetComponents).GetField(widget.ToString());
            return member?.GetCustomAttribute<DisplayAttribute>()?.GroupName ?? "General";
        }

        public static string GetDisplayName(this WidgetType type)
        {
            var member = typeof(WidgetType).GetField(type.ToString());
            return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? type.ToString();
        }

        public static bool IsDoctorScoped(this WidgetComponents widget)
        {
            return widget is WidgetComponents.DoctorTodayPatientsStatWidget
                or WidgetComponents.DoctorTotalPatientsStatWidget
                or WidgetComponents.DoctorQuickActionsWidget
                or WidgetComponents.DoctorTodayPatientsListWidget;
        }

        public static string GetColumnClass(this WidgetComponents widget)
        {
            return widget switch
            {
                WidgetComponents.StaffQuickActionsWidget => "col-lg-4",
                WidgetComponents.DoctorQuickActionsWidget => "col-lg-4",
                WidgetComponents.TodayAppointmentsListWidget => "col-lg-8",
                WidgetComponents.DoctorTodayPatientsListWidget => "col-lg-8",
                _ => "col-sm-6 col-xl-3"
            };
        }

        public static IList<(WidgetComponents Component, WidgetType Type)> GetRoleDefaults(string? roleName)
        {
            string role = (roleName ?? string.Empty).Trim().ToLowerInvariant();
            return role switch
            {
                "admin" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.TotalPatientsStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayAppointmentsStatWidget, WidgetType.Essentials),
                    (WidgetComponents.PendingLabTestsStatWidget, WidgetType.Alert),
                    (WidgetComponents.TodayRevenueStatWidget, WidgetType.Essentials),
                    (WidgetComponents.StaffQuickActionsWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayAppointmentsListWidget, WidgetType.Essentials)
                },
                "doctor" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.DoctorTodayPatientsStatWidget, WidgetType.Essentials),
                    (WidgetComponents.DoctorTotalPatientsStatWidget, WidgetType.Essentials),
                    (WidgetComponents.DoctorQuickActionsWidget, WidgetType.Essentials),
                    (WidgetComponents.DoctorTodayPatientsListWidget, WidgetType.Essentials)
                },
                "receptionist" or "nurse" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.TotalPatientsStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayAppointmentsStatWidget, WidgetType.Essentials),
                    (WidgetComponents.StaffQuickActionsWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayAppointmentsListWidget, WidgetType.Essentials)
                },
                "lab technician" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.PendingLabTestsStatWidget, WidgetType.Alert),
                    (WidgetComponents.TodayAppointmentsListWidget, WidgetType.Essentials)
                },
                "accountant" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.TodayRevenueStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TotalPatientsStatWidget, WidgetType.Essentials),
                    (WidgetComponents.StaffQuickActionsWidget, WidgetType.Essentials)
                },
                _ => new List<(WidgetComponents, WidgetType)>()
            };
        }
    }
}
