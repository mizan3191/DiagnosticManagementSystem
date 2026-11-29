using Microsoft.EntityFrameworkCore;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.BIL;
using Diagnostic.Domain.HR;
using Diagnostic.Domain.FIN;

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

        // LAB - Tests
        public DbSet<LAB_TestCategory> LAB_TestCategories { get; set; }
        public DbSet<LAB_Test> LAB_Tests { get; set; }
        public DbSet<LAB_TestOrder> LAB_TestOrders { get; set; }
        public DbSet<LAB_TestOrderItem> LAB_TestOrderItems { get; set; }

        // RPT - Reports
        public DbSet<RPT_ReportTemplate> RPT_ReportTemplates { get; set; }
        public DbSet<RPT_Report> RPT_Reports { get; set; }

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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Keyless DTO types used for Stored Procedure result sets
            modelBuilder.Entity<PT_PatientListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<PT_PatientDetailDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<DoctorListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<APT_AppointmentListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<APT_AppointmentDetailDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<APT_PrescriptionDetailDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<APT_PrescriptionItemDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<LAB_TestListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<LAB_TestOrderListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<LAB_TestOrderItemDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<RPT_ReportListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<RPT_TemplateListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<BIL_InvoiceListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<HR_StaffListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<HR_SalaryRecordListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<FIN_ExpenseListDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<FIN_DailySummaryDTO>().HasNoKey().ToView(null);
            modelBuilder.Entity<FIN_MonthlySummaryDTO>().HasNoKey().ToView(null);
        }
    }
}
