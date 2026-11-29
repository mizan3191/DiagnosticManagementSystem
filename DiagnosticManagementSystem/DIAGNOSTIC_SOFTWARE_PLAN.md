# 🏥 Diagnostic Center Management Software — Full Project Plan

> **For AI Dev Agent:** Follow everything here exactly — architecture, naming, style, patterns. This plan is adapted from the existing Beraten coding pattern. The goal is that no one can tell AI wrote this code.

---

## 1. Solution Structure

```
E:\Our Products\DiagnosticCenter\
│
├── Beraten.Diagnostic.Web\                 ← Web App (Razor Pages, Controllers)
│   ├── Pages\
│   │   ├── PT\                             ← Patient module
│   │   ├── APT\                            ← Appointment module
│   │   ├── LAB\                            ← Lab / Test Orders module
│   │   ├── RPT\                            ← Reports module
│   │   ├── BIL\                            ← Billing & Invoice module
│   │   ├── HR\                             ← Staff & Salary module
│   │   ├── FIN\                            ← Finance & Daily tracking module
│   │   ├── Security\                       ← Login, Auth (NEVER EDIT)
│   │   └── Shared\                         ← Layout, partials (NEVER EDIT)
│   ├── Controllers\                        ← API Controllers
│   ├── DependencyInjection\
│   │   └── WebDependencyInjection.cs       ← Web DI (insert-only)
│   ├── Middleware\                         ← NEVER EDIT
│   ├── Models\                             ← View models only
│   └── Program.cs                          ← NEVER EDIT
│
├── Beraten.Diagnostic.DataAccess\          ← Data layer
│   ├── Ifaces\                             ← Interfaces per module
│   │   ├── PT\
│   │   ├── APT\
│   │   ├── LAB\
│   │   ├── RPT\
│   │   ├── BIL\
│   │   ├── HR\
│   │   ├── FIN\
│   │   └── Common\
│   ├── Managers\                           ← Implementations
│   │   ├── PT\
│   │   ├── APT\
│   │   ├── LAB\
│   │   ├── RPT\
│   │   ├── BIL\
│   │   ├── HR\
│   │   ├── FIN\
│   │   └── Common\                         ← BaseDataManager — NEVER EDIT
│   ├── DbModel\
│   │   └── DiagnosticDbConModel.cs         ← EF DbContext — insert-only
│   ├── DependencyInjection\
│   │   └── DependencyInjection.cs          ← Data DI — insert-only
│   └── Migrations\                         ← NEVER EDIT (run manually)
│
├── Beraten.Diagnostic.Domain\              ← Entity classes and DTOs
│   ├── PT\                                 ← Patient entities
│   ├── APT\                                ← Appointment entities
│   ├── LAB\                                ← Lab/Test entities
│   ├── RPT\                                ← Report entities
│   ├── BIL\                                ← Billing entities
│   ├── HR\                                 ← Staff & Salary entities
│   ├── FIN\                                ← Finance entities
│   └── Global.cs                           ← Shared enums/globals
│
└── Beraten.Diagnostic.Common\             ← Shared utilities
```

---

## 2. Naming Conventions

| Item | Convention | Example |
|---|---|---|
| Module prefix | ALL CAPS prefix | `PT_`, `APT_`, `LAB_`, `RPT_`, `BIL_`, `HR_`, `FIN_` |
| Entity class | Prefix + PascalCase | `PT_Patient`, `APT_Appointment` |
| DTO class | Entity + `DTO` | `PT_PatientDTO`, `APT_AppointmentListDTO` |
| Interface | `I` + Module + Name | `IPTPatient`, `IAPTAppointment` |
| Manager class | Interface without `I` + `Manager` | `PTPatientManager`, `APTAppointmentManager` |
| Page model | Descriptive + `Model` | `PTPatientListModel`, `APTAppointmentDetailModel` |
| Page file | Descriptive | `PTPatientList.cshtml` |
| Private fields | `m_` prefix | `m_Patient`, `m_Log` |
| Method params | camelCase | `patientId`, `appointmentId` |

---

## 3. Solution Namespaces

| Project | Namespace |
|---|---|
| Web app | `Beraten.Diagnostic.Web` |
| Pages | `Beraten.Diagnostic.Web.Pages.<Module>` |
| Interfaces | `Beraten.Diagnostic.DataAccess` |
| Managers | `Beraten.Diagnostic.DataAccess` |
| Domain entities | `Beraten.Diagnostic.Domain` or `Beraten.Diagnostic.Domain.<Module>` |

---

## 4. Module Map

| Module Code | Description | Pages prefix |
|---|---|---|
| `PT` | Patient / Client management | `PT` |
| `APT` | Appointments + Consultation + Prescription | `APT` |
| `LAB` | Lab test catalog + test orders | `LAB` |
| `RPT` | Report entry + templates + PDF | `RPT` |
| `BIL` | Billing & invoices | `BIL` |
| `HR` | Staff management + salary | `HR` |
| `FIN` | Daily finance + expenses + dashboard | `FIN` |

---

## 5. Page Model Pattern (same as Beraten pattern)

```csharp
using Beraten.Diagnostic.Domain.PT.Models;

namespace Beraten.Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientListModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        public IList<PT_PatientListDTO> PatientList { get; set; }

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                PatientList = m_Patient.GetAllPatients();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity.Name, ex.ToString());
                throw;
            }
        }
    }
}
```

**Rules:** Same as Beraten — `SecurityPage`, `[Authorize]`, primary constructor, `m_` prefix, try/catch + log + throw.

---

## 6. Domain Entity Pattern (same as Beraten)

```csharp
namespace Beraten.Diagnostic.Domain.PT
{
    public class PT_Patient
    {
        public int Id { get; set; }
        public string PatientCode { get; set; }   // Auto-generated e.g. DX-2024-00001
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int? GenderLookupId { get; set; }
        public string BloodGroup { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public string RecordedBy { get; set; }
        public DateTime RecordedOn { get; set; }
    }

    public class PT_PatientListDTO
    {
        public int Id { get; set; }
        public string PatientCode { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string BloodGroup { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}
```

**Rules:** Module prefix, `IsActive` soft-delete, always `RecordedBy` + `RecordedOn`, DTOs only carry display fields.

---

## 7. Manager Pattern (same as Beraten)

```csharp
namespace Beraten.Diagnostic.DataAccess
{
    public class PTPatientManager : BaseDataManager, IPTPatient
    {
        public PTPatientManager(DiagnosticDbConModel context) : base(context) { }

        #region Patient

        public IList<PT_PatientListDTO> GetAllPatients()
        {
            try
            {
                return GetListData<PT_PatientListDTO>("EXEC GetAllPatients");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public PT_Patient GetPatient(int patientId)
        {
            try
            {
                return FindEntity<PT_Patient>(patientId);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public int CreatePatient(PT_Patient entity)
        {
            AddUpdateEntity<PT_Patient>(entity);
            return entity.Id;
        }

        public bool UpdatePatient(PT_Patient entity)
        {
            var toBeArchived = FindEntity<PT_Patient>(entity.Id);
            return UpdateAndArchiveEntity(entity, toBeArchived);
        }

        #endregion Patient
    }
}
```

---

## 8. Interface Pattern (same as Beraten)

```csharp
namespace Beraten.Diagnostic.DataAccess
{
    public interface IPTPatient
    {
        #region Patient
        IList<PT_PatientListDTO> GetAllPatients();
        PT_Patient GetPatient(int patientId);
        int CreatePatient(PT_Patient entity);
        bool UpdatePatient(PT_Patient entity);
        #endregion Patient
    }
}
```

---

## 9. Razor Page Pattern (same as Beraten)

```cshtml
@page
@model PTPatientListModel
@{
    ViewData["Title"] = "Patient List";
}

@section SideMenu {
    @{
        await Html.RenderPartialAsync("_PTMenuPartial", new MenuModel { Identifier = "PatientList" });
    }
}

<partial name="_DataFormTitlePartial" model='new string("Patient List")' />

@if (Model.PatientList is { } && Model.PatientList?.Count > 0)
{
    @(
        Html.Kendo().Grid(Model.PatientList)
            .Name("PatientGrid")
            .Columns(columns =>
            {
                columns.Bound(c => c.PatientCode).Title("Patient ID").Width(120)
                    .HeaderHtmlAttributes(new { @style = "font-weight:bold;" });
                columns.Bound(c => c.FullName).Title("Name").Width(200)
                    .HeaderHtmlAttributes(new { @style = "font-weight:bold;" });
                columns.Bound(c => c.Phone).Title("Phone").Width(130)
                    .HeaderHtmlAttributes(new { @style = "font-weight:bold;" });
                columns.Bound(c => c.BloodGroup).Title("Blood").Width(80)
                    .HeaderHtmlAttributes(new { @style = "font-weight:bold;" });
            })
            .ToolBar(t => {
                t.Search();
                t.Excel().Text("Export to XL").HtmlAttributes(new { @class = "btn btn-xs btn-brownTwo" });
            })
            .Sortable()
            .Pageable(pageable => pageable.ButtonCount(10))
            .Excel(excel => excel
                .FileName("Patients_" + TimeZoneUtility.DateTimeNowString + ".xlsx").AllPages(true))
    )
}
else
{
    <div class="col-md-12">
        <strong>No records were found.</strong>
    </div>
}
```

---

## 10. Stored Procedure Naming (Diagnostic style)

| Pattern | Example |
|---|---|
| Get list | `GetPatients_BySearch` |
| Get by parent | `GetAppointments_ByPatientId` |
| Get single | `GetPatient_ById` |
| Create/update | Use EF (`AddUpdateEntity`) — SP only for set-based |
| Generate code | `GetNextPatientCode` |
| Module-prefixed | `PT_GetPatientTimeline` |

---

## 11. Modules — Features & Pages

### Module PT — Patient / Client

| Page | File | Description |
|---|---|---|
| Patient List | `PTPatientList.cshtml` | Kendo grid, search, export |
| Patient Register | `PTPatientRegister.cshtml` | New patient form |
| Patient Edit | `PTPatientEdit.cshtml` | Edit patient info |
| Patient Profile | `PTPatientProfile.cshtml` | Timeline: visits, prescriptions, reports |

**Entities:** `PT_Patient`, `PT_PatientDTO`, `PT_PatientListDTO`

**Interface:** `IPTPatient`

**Manager:** `PTPatientManager`

---

### Module APT — Appointment + Consultation + Prescription

| Page | File | Description |
|---|---|---|
| Appointment List | `APTAppointmentList.cshtml` | All appointments, Kendo grid |
| Book Appointment | `APTAppointmentNew.cshtml` | Select patient + doctor + date/time |
| Appointment Detail | `APTAppointmentDetail.cshtml` | View + status update |
| Consultation | `APTConsultation.cshtml` | Doctor writes prescription here |
| Prescription View | `APTPrescriptionView.cshtml` | View + print prescription |

**Entities:** `APT_Appointment`, `APT_Prescription`, `APT_PrescriptionItem`, DTOs

**Interface:** `IAPTAppointment`, `IAPTPrescription`

**Manager:** `APTAppointmentManager`, `APTPrescriptionManager`

---

### Module LAB — Test Catalog + Orders

| Page | File | Description |
|---|---|---|
| Test Catalog | `LABTestCatalog.cshtml` | Manage test names, codes, prices |
| Test Category | `LABTestCategory.cshtml` | Manage test categories |
| Test Order New | `LABTestOrderNew.cshtml` | Create order for patient |
| Test Order List | `LABTestOrderList.cshtml` | All orders with status |
| Test Order Detail | `LABTestOrderDetail.cshtml` | Order items + sample tracking |

**Entities:** `LAB_TestCategory`, `LAB_Test`, `LAB_TestOrder`, `LAB_TestOrderItem`, DTOs

**Interface:** `ILABTest`, `ILABTestOrder`

**Manager:** `LABTestManager`, `LABTestOrderManager`

---

### Module RPT — Reports + Templates

| Page | File | Description |
|---|---|---|
| Report List | `RPTReportList.cshtml` | All reports, patient-based |
| Report Entry | `RPTReportEntry.cshtml` | Enter test results (dynamic fields) |
| Report View | `RPTReportView.cshtml` | View + print report (PDF) |
| Template List | `RPTTemplateList.cshtml` | Manage report templates |
| Template Editor | `RPTTemplateEditor.cshtml` | Add/edit template fields |

**Entities:** `RPT_Report`, `RPT_ReportTemplate`, DTOs

**Interface:** `IRPTReport`, `IRPTTemplate`

**Manager:** `RPTReportManager`, `RPTTemplateManager`

---

### Module BIL — Billing & Invoices

| Page | File | Description |
|---|---|---|
| Invoice List | `BILInvoiceList.cshtml` | All invoices |
| Invoice New | `BILInvoiceNew.cshtml` | Create invoice for patient visit |
| Invoice Detail | `BILInvoiceDetail.cshtml` | View + print invoice |
| Payment Entry | `BILPaymentEntry.cshtml` | Record payment / partial payment |

**Entities:** `BIL_Invoice`, `BIL_InvoiceItem`, `BIL_Payment`, DTOs

**Interface:** `IBILInvoice`, `IBILPayment`

**Manager:** `BILInvoiceManager`, `BILPaymentManager`

---

### Module HR — Staff & Salary

| Page | File | Description |
|---|---|---|
| Staff List | `HRStaffList.cshtml` | All staff, Kendo grid |
| Staff Register | `HRStaffRegister.cshtml` | New staff form |
| Staff Edit | `HRStaffEdit.cshtml` | Edit staff profile |
| Salary List | `HRSalaryList.cshtml` | Monthly salary records |
| Salary Generate | `HRSalaryGenerate.cshtml` | Generate monthly salary |
| Salary Detail | `HRSalaryDetail.cshtml` | Salary slip view + print |

**Entities:** `HR_Staff`, `HR_SalaryRecord`, DTOs

**Interface:** `IHRStaff`, `IHRSalary`

**Manager:** `HRStaffManager`, `HRSalaryManager`

---

### Module FIN — Finance + Expenses + Dashboard

| Page | File | Description |
|---|---|---|
| Finance Dashboard | `FINDashboard.cshtml` | Daily/monthly income, expense, net |
| Daily Summary | `FINDailySummary.cshtml` | Day-level breakdown |
| Expense List | `FINExpenseList.cshtml` | All expenses |
| Expense New | `FINExpenseNew.cshtml` | Record new expense |
| Monthly Report | `FINMonthlyReport.cshtml` | Month-level financial report |

**Entities:** `FIN_Expense`, `FIN_Transaction`, DTOs

**Interface:** `IFINExpense`, `IFINTransaction`

**Manager:** `FINExpenseManager`, `FINTransactionManager`

---

## 12. Database Tables (SQL Server)

```sql
-- Patient
PT_Patients          (Id, PatientCode, FirstName, LastName, DateOfBirth, GenderLookupId, BloodGroup, Phone, Address, Photo, IsActive, RecordedBy, RecordedOn)

-- Doctors
Doctors              (Id, FirstName, LastName, Specialization, Phone, Email, ConsultationFee, IsActive, RecordedBy, RecordedOn)

-- Appointments
APT_Appointments     (Id, PatientId, DoctorId, AppointmentDate, AppointmentTime, StatusLookupId, Notes, IsActive, RecordedBy, RecordedOn)
APT_Prescriptions    (Id, AppointmentId, ChiefComplaint, Diagnosis, Advice, FollowUpDate, IsActive, RecordedBy, RecordedOn)
APT_PrescriptionItems(Id, PrescriptionId, MedicineName, Dose, Frequency, Duration, IsActive, RecordedBy, RecordedOn)

-- Lab
LAB_TestCategories   (Id, Name, Description, IsActive, RecordedBy, RecordedOn)
LAB_Tests            (Id, CategoryId, TestName, TestCode, Price, SampleType, TurnaroundHours, IsActive, RecordedBy, RecordedOn)
LAB_TestOrders       (Id, PatientId, AppointmentId, OrderDate, TotalAmount, StatusLookupId, IsActive, RecordedBy, RecordedOn)
LAB_TestOrderItems   (Id, OrderId, TestId, StatusLookupId, TechnicianId, IsActive, RecordedBy, RecordedOn)

-- Reports
RPT_ReportTemplates  (Id, TestId, TemplateName, FieldsJson, ReferenceRangesJson, IsActive, RecordedBy, RecordedOn)
RPT_Reports          (Id, PatientId, TestOrderItemId, TemplateId, ReportDataJson, IsActive, RecordedBy, RecordedOn)

-- Billing
BIL_Invoices         (Id, PatientId, AppointmentId, InvoiceDate, TotalAmount, PaidAmount, DueAmount, PaymentMethodLookupId, IsActive, RecordedBy, RecordedOn)
BIL_InvoiceItems     (Id, InvoiceId, Description, Quantity, UnitPrice, Total, IsActive, RecordedBy, RecordedOn)
BIL_Payments         (Id, InvoiceId, Amount, PaymentDate, PaymentMethodLookupId, Notes, IsActive, RecordedBy, RecordedOn)

-- HR
HR_Staff             (Id, FirstName, LastName, RoleLookupId, Department, JoiningDate, BasicSalary, Phone, NID, IsActive, RecordedBy, RecordedOn)
HR_SalaryRecords     (Id, StaffId, Month, Year, BasicSalary, Allowances, Deductions, NetPay, PaidOn, IsActive, RecordedBy, RecordedOn)

-- Finance
FIN_Expenses         (Id, CategoryLookupId, Amount, Description, ExpenseDate, PaidBy, IsActive, RecordedBy, RecordedOn)
FIN_Transactions     (Id, TransactionType, Amount, ReferenceId, ReferenceType, TransactionDate, Notes, IsActive, RecordedBy, RecordedOn)

-- Lookups
GenderLookup         (Id, Name)
AppointmentStatusLookup (Id, Name)
TestStatusLookup     (Id, Name)
PaymentMethodLookup  (Id, Name)
StaffRoleLookup      (Id, Name)
ExpenseCategoryLookup(Id, Name)
```

---

## 13. Roles & Permissions

| Role | Access |
|---|---|
| Admin | Everything — full access |
| Doctor | Appointments, Consultation, Prescriptions, Reports (read) |
| Receptionist | Patient reg, Appointments, Billing, Invoices |
| Lab Technician | Test orders, Report entry |
| Accountant | Billing, Finance, Salary, Expenses |

---

## 14. UI / Frontend Rules

- **UI Library:** TypeScript + Tailwind CSS + shadcn/ui (for client-side interactive components only — date pickers, modals, tabs)
- **Grid:** Telerik Kendo UI (all list/data grids — same as existing Beraten pattern)
- **Charts:** Telerik Charts or Kendo Charts for FIN dashboard
- **Print/PDF:** Telerik Reporting (.trdp) for prescriptions, reports, invoices, salary slips
- **CSS classes:** Same Beraten conventions (`btn-blueTwo`, `btn-sliverOne`, `btn-redOne`, `btn-brownTwo`)
- **Partials:** `_DataFormTitlePartial`, `_SaveCancelPartial`, `_DeletePartial`, `_UpdateCancelPartial`
- **Layout:** Same `_Layout.cshtml` shell — sidebar + topbar pattern

---

## 15. Build Phases

### ✅ Phase 0 — Project Setup
- [ ] Create .NET solution with 4 projects (Web, DataAccess, Domain, Common)
- [ ] Setup EF DbContext (`DiagnosticDbConModel`)
- [ ] Setup BaseDataManager
- [ ] Setup SecurityPage base class
- [ ] Setup Auth (login/logout)
- [ ] Configure DI
- [ ] Setup Tailwind CSS + shadcn/ui in the web project
- [ ] Create shared layout (sidebar, topbar, menus)

### 🔄 Phase 1 — Patient Module (PT)
- [ ] `PT_Patient` entity + DTO
- [ ] `IPTPatient` interface
- [ ] `PTPatientManager`
- [ ] Stored procedures
- [ ] `PTPatientList`, `PTPatientRegister`, `PTPatientEdit`, `PTPatientProfile` pages

### 🔄 Phase 2 — Appointment + Consultation (APT)
- [ ] Entities + DTOs
- [ ] Interface + Manager
- [ ] SPs
- [ ] All APT pages + prescription builder

### 🔄 Phase 3 — Lab Tests + Orders (LAB)
- [ ] Test catalog entities + Manager
- [ ] Test order workflow pages

### 🔄 Phase 4 — Reports + Templates (RPT)
- [ ] Template builder
- [ ] Report entry + PDF

### 🔄 Phase 5 — Billing (BIL)
- [ ] Invoice + payment pages

### 🔄 Phase 6 — Staff + Salary (HR)
- [ ] Staff CRUD + salary generation

### 🔄 Phase 7 — Finance Dashboard (FIN)
- [ ] Expense management + daily/monthly charts

---

## 16. Agent File Access Rules

| Action | Allowed Paths |
|---|---|
| **Create new** | `Web/Pages/` (except Security/, Shared/), `DataAccess/Ifaces/`, `DataAccess/Managers/`, `Domain/` |
| **Edit existing** | Same as above, plus `DataAccess/Misc/*.sql` |
| **Insert-only** | `DataAccess/DependencyInjection/DependencyInjection.cs`, `DataAccess/DbModel/DiagnosticDbConModel.cs`, `Web/DependencyInjection/WebDependencyInjection.cs` |
| **NEVER touch** | `Pages/Security/`, `Pages/Shared/`, `Middleware/`, `Program.cs`, `*.csproj`, `Migrations/`, `Common/`, `BaseDataManager`, `appsettings*`, `bin/`, `obj/` |

---

*Last updated: 2026-11-29*
