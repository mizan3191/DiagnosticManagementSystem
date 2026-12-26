using Diagnostic.DataAccess.Managers.BIL;
using Diagnostic.DataAccess.Managers.LAB;
using Diagnostic.DataAccess.Managers.PT;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.BIL;
using Diagnostic.Domain.Common;
using Diagnostic.Domain.DSB;
using Diagnostic.Domain.FIN;
using Diagnostic.Domain.HR;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.Security;
using Diagnostic.Domain.SET;
using Microsoft.EntityFrameworkCore;

namespace Diagnostic.DataAccess
{
    public class DiagnosticDbConModel : DbContext
    {
        public DiagnosticDbConModel(DbContextOptions<DiagnosticDbConModel> options) : base(options) { }

        // PT - Patient
        public DbSet<PT_Patient> PT_Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }

        // APT - Appointment
        public DbSet<APT_Appointment> APT_Appointments { get; set; }
        public DbSet<APT_Prescription> APT_Prescriptions { get; set; }
        public DbSet<APT_PrescriptionItem> APT_PrescriptionItems { get; set; }
        public DbSet<APT_Settings> APT_Settings { get; set; }
        public DbSet<APT_DoctorSchedule> APT_DoctorSchedules { get; set; }
        public DbSet<APT_DoctorLeave> APT_DoctorLeaves { get; set; }

        // LAB - Tests
        public DbSet<LAB_TestCategory> LAB_TestCategories { get; set; }
        public DbSet<LAB_Test> LAB_Tests { get; set; }
        public DbSet<LAB_TestOrder> LAB_TestOrders { get; set; }
        public DbSet<LAB_TestOrderItem> LAB_TestOrderItems { get; set; }
        public DbSet<LAB_TestOrderPayment> LAB_TestOrderPayments { get; set; }

        // RPT - Reports
        public DbSet<RPT_ReportTemplate> RPT_ReportTemplates { get; set; }
        public DbSet<RPT_Report> RPT_Reports { get; set; }
        public DbSet<RPT_ReportImage> RPT_ReportImages { get; set; }
        public DbSet<ErrorLog> ErrorLogs { get; set; }

        // BIL - Billing
        public DbSet<BIL_Invoice> BIL_Invoices { get; set; }
        public DbSet<BIL_InvoiceItem> BIL_InvoiceItems { get; set; }
        public DbSet<BIL_Payment> BIL_Payments { get; set; }

        // HR - Staff
        public DbSet<HR_Staff> HR_Staff { get; set; }
        public DbSet<HR_SalaryRecord> HR_SalaryRecords { get; set; }

        // FIN - Finance
        public DbSet<FIN_Expense> FIN_Expenses { get; set; }
        public DbSet<FIN_Transaction> FIN_Transactions { get; set; }

        // SEC - Security (dynamic login, roles & permissions)
        public DbSet<SEC_User> SEC_Users { get; set; }
        public DbSet<SEC_Role> SEC_Roles { get; set; }
        public DbSet<SEC_RolePermission> SEC_RolePermissions { get; set; }
        public DbSet<SEC_UserPermission> SEC_UserPermissions { get; set; }

        // SET - Center profile / letterhead settings
        public DbSet<SET_CenterSettings> SET_CenterSettings { get; set; }

        // DSB - User-wise dashboard widgets
        public DbSet<Widget> DSB_Widgets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Keyless DTO types used for Stored Procedure result sets
            modelBuilder.Entity<PT_PatientListDTO>().HasNoKey().ToView("PT_PatientListDTO");
            modelBuilder.Entity<PT_PatientDetailDTO>().HasNoKey().ToView("PT_PatientDetailDTO");
            modelBuilder.Entity<DoctorListDTO>().HasNoKey().ToView("DoctorListDTO");
            modelBuilder.Entity<APT_AppointmentListDTO>().HasNoKey().ToView("APT_AppointmentListDTO");
            modelBuilder.Entity<APT_AppointmentDetailDTO>().HasNoKey().ToView("APT_AppointmentDetailDTO");
            modelBuilder.Entity<APT_PrescriptionDetailDTO>().HasNoKey().ToView("APT_PrescriptionDetailDTO");
            modelBuilder.Entity<APT_PrescriptionItemDTO>().HasNoKey().ToView("APT_PrescriptionItemDTO");
            modelBuilder.Entity<APT_PrescriptionListDTO>().HasNoKey().ToView("APT_PrescriptionListDTO");
            modelBuilder.Entity<LAB_TestListDTO>().HasNoKey().ToView("LAB_TestListDTO");
            modelBuilder.Entity<LAB_TestOrderListDTO>().HasNoKey().ToView("LAB_TestOrderListDTO");
            modelBuilder.Entity<LAB_TestOrderItemDTO>().HasNoKey().ToView("LAB_TestOrderItemDTO");
            modelBuilder.Entity<RPT_ReportListDTO>().HasNoKey().ToView("RPT_ReportListDTO");
            modelBuilder.Entity<RPT_TemplateListDTO>().HasNoKey().ToView("RPT_TemplateListDTO");
            modelBuilder.Entity<BIL_InvoiceListDTO>().HasNoKey().ToView("BIL_InvoiceListDTO");
            modelBuilder.Entity<HR_StaffListDTO>().HasNoKey().ToView("HR_StaffListDTO");
            modelBuilder.Entity<HR_SalaryRecordListDTO>().HasNoKey().ToView("HR_SalaryRecordListDTO");
            modelBuilder.Entity<FIN_ExpenseListDTO>().HasNoKey().ToView("FIN_ExpenseListDTO");
            modelBuilder.Entity<FIN_DailySummaryDTO>().HasNoKey().ToView("FIN_DailySummaryDTO");
            modelBuilder.Entity<FIN_MonthlySummaryDTO>().HasNoKey().ToView("FIN_MonthlySummaryDTO");
            modelBuilder.Entity<FIN_RangeSummaryDTO>().HasNoKey().ToView("FIN_RangeSummaryDTO");
            modelBuilder.Entity<PT_PatientCodeDTO>().HasNoKey().ToView("PT_PatientCodeDTO");
            modelBuilder.Entity<BIL_InvoiceNoDTO>().HasNoKey().ToView("BIL_InvoiceNoDTO");
            modelBuilder.Entity<LAB_OrderNoDTO>().HasNoKey().ToView("LAB_OrderNoDTO");
            modelBuilder.Entity<SEC_UserListDTO>().HasNoKey().ToView("SEC_UserListDTO");
            modelBuilder.Entity<SEC_RoleListDTO>().HasNoKey().ToView("SEC_RoleListDTO");
        }
    }
}
