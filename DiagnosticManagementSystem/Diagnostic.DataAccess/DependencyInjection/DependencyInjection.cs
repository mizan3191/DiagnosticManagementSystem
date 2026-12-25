using Microsoft.Extensions.DependencyInjection;
using Diagnostic.DataAccess.Managers.PT;
using Diagnostic.DataAccess.Managers.APT;
using Diagnostic.DataAccess.Managers.LAB;
using Diagnostic.DataAccess.Managers.RPT;
using Diagnostic.DataAccess.Managers.BIL;
using Diagnostic.DataAccess.Managers.HR;
using Diagnostic.DataAccess.Managers.FIN;
using Diagnostic.DataAccess.Managers.SEC;
using Diagnostic.DataAccess.Managers.Common;
using Diagnostic.DataAccess.Managers.DSB;
using Diagnostic.DataAccess.Managers.SET;

namespace Diagnostic.DataAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services)
        {
            // PT - Patient
            services.AddScoped<IPTPatient, PTPatientManager>();

            // APT - Appointment
            services.AddScoped<IAPTAppointment, APTAppointmentManager>();
            services.AddScoped<IAPTPrescription, APTPrescriptionManager>();

            // LAB - Tests
            services.AddScoped<ILABTest, LABTestManager>();
            services.AddScoped<ILABTestOrder, LABTestOrderManager>();

            // RPT - Reports
            services.AddScoped<IRPTReport, RPTReportManager>();
            services.AddScoped<IRPTTemplate, RPTTemplateManager>();

            // BIL - Billing
            services.AddScoped<IBILInvoice, BILInvoiceManager>();
            services.AddScoped<IBILPayment, BILPaymentManager>();

            // HR - Staff
            services.AddScoped<IHRStaff, HRStaffManager>();
            services.AddScoped<IHRSalary, HRSalaryManager>();

            // FIN - Finance
            services.AddScoped<IFINExpense, FINExpenseManager>();
            services.AddScoped<IFINTransaction, FINTransactionManager>();

            // SEC - Security
            services.AddScoped<ISecurity, SecurityManager>();

            // SET - Center profile / letterhead settings
            services.AddScoped<ISettings, SettingsManager>();

            // Common - Database-driven dropdown lookups
            services.AddScoped<ILookupService, LookupManager>();

            // DSB - User-wise dashboard widgets
            services.AddScoped<IDashboard, DashboardManager>();

            return services;
        }
    }
}
