namespace Diagnostic.Web.Pages
{
    /// <summary>
    /// Central route constants for all Razor Pages.
    /// Never hardcode page URLs — always use Navigator.
    /// </summary>
    public static class Navigator
    {
        // Security
        public const string Login = "/Security/Login";
        public const string Logout = "/Security/Logout";
        public const string AccessDenied = "/Security/AccessDenied";
        public const string SECUserList = "/Security/UserList";
        public const string SECUserEdit = "/Security/UserEdit";
        public const string SECRoleList = "/Security/RoleList";
        public const string SECRoleEdit = "/Security/RoleEdit";
        public const string SECManageUserPermissions = "/Security/ManageUserPermissions";
        public const string SECManageUserWidgets = "/Security/ManageUserWidgets";

        // Dashboard
        public const string Dashboard = "/Index";

        // PT - Patient
        public const string PTPatientList = "/PT/PTPatientList";
        public const string PTPatientRegister = "/PT/PTPatientRegister";
        public const string PTPatientEdit = "/PT/PTPatientEdit";
        public const string PTPatientProfile = "/PT/PTPatientProfile";
        public const string PTDoctorList = "/PT/PTDoctorList";
        public const string PTDoctorEdit = "/PT/PTDoctorEdit";

        // APT - Appointment
        public const string APTAppointmentList = "/APT/APTAppointmentList";
        public const string APTAppointmentNew = "/APT/APTAppointmentNew";
        public const string APTAppointmentDetail = "/APT/APTAppointmentDetail";
        public const string APTConsultation = "/APT/APTConsultation";
        public const string APTPrescriptionView = "/APT/APTPrescriptionView";
        public const string APTSettings = "/APT/APTSettings";
        public const string APTAppointmentSlip = "/APT/APTAppointmentSlip";

        // LAB - Lab Tests
        public const string LABTestCatalog = "/LAB/LABTestCatalog";
        public const string LABTestOrderList = "/LAB/LABTestOrderList";
        public const string LABTestOrderNew = "/LAB/LABTestOrderNew";
        public const string LABTestOrderDetail = "/LAB/LABTestOrderDetail";

        // RPT - Reports
        public const string RPTReportList = "/RPT/RPTReportList";
        public const string RPTReportEntry = "/RPT/RPTReportEntry";
        public const string RPTReportView = "/RPT/RPTReportView";
        public const string RPTTemplateList = "/RPT/RPTTemplateList";
        public const string RPTTemplateEditor = "/RPT/RPTTemplateEditor";

        // BIL - Billing
        public const string BILInvoiceList = "/BIL/BILInvoiceList";
        public const string BILInvoiceNew = "/BIL/BILInvoiceNew";
        public const string BILInvoiceDetail = "/BIL/BILInvoiceDetail";

        // HR - Human Resources
        public const string HRStaffList = "/HR/HRStaffList";
        public const string HRStaffRegister = "/HR/HRStaffRegister";
        public const string HRStaffEdit = "/HR/HRStaffEdit";
        public const string MyProfile = "/HR/MyProfile";
        public const string HRSalaryList = "/HR/HRSalaryList";
        public const string HRSalaryGenerate = "/HR/HRSalaryGenerate";

        // FIN - Finance
        public const string FINDashboard = "/FIN/FINDashboard";
        public const string FINExpenseList = "/FIN/FINExpenseList";
        public const string FINExpenseNew = "/FIN/FINExpenseNew";
        public const string FINExpenseEdit = "/FIN/FINExpenseEdit";
    }
}
