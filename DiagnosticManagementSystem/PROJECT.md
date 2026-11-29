# PROJECT_GUIDE.md — Beraten Hemaiya GRIC (HemaiyaGilaRiverAlpha)

> This guide is for the AI Dev Agent. Follow everything here exactly — architecture, naming, style, patterns. The goal is that no one can tell AI wrote this code.

---

## 1. Solution Structure

```
E:\All Beraten Products\HemaiyaGilaRiverAlpha\
│
├── Beraten.Hemaiya.GRIC\           ← Web App (Razor Pages, Controllers)
│   ├── Pages\                      ← All Razor Pages, organized by module
│   │   ├── FP\                     ← Family Preservation module
│   │   ├── APS\                    ← Adult Protective Services
│   │   ├── CW\                     ← Child Welfare
│   │   ├── Security\               ← Login, Auth (NEVER EDIT)
│   │   └── Shared\                 ← Layout, partials (NEVER EDIT)
│   ├── Controllers\                ← API Controllers
│   ├── DependencyInjection\
│   │   └── WebDependencyInjection.cs   ← Web DI (insert-only)
│   ├── Middleware\                 ← NEVER EDIT
│   ├── Models\                     ← View models only
│   └── Program.cs                  ← NEVER EDIT
│
├── Beraten.Hemaiya.DataAccess\     ← Data layer
│   ├── Ifaces\                     ← Interfaces per module (e.g., IFPCase.cs)
│   │   ├── FP\
│   │   ├── CW\
│   │   └── Common\
│   ├── Managers\                   ← Implementations (e.g., FPCaseManager.cs)
│   │   ├── FP\
│   │   ├── Common\                 ← BaseDataManager — NEVER EDIT
│   │   └── ...
│   ├── DbModel\
│   │   └── BeratenDbConModel .cs   ← EF DbContext — insert-only
│   ├── DependencyInjection\
│   │   └── DependencyInjection.cs  ← Data DI — insert-only
│   └── Migrations\                 ← NEVER EDIT (run manually)
│
├── Beraten.Hemaiya.Domain\         ← Entity classes and DTOs
│   ├── FP\                         ← Family Preservation entities
│   ├── APS\                        ← APS entities
│   └── Global.cs                   ← Shared enums/globals
│
└── Beraten.Hemaiya.Common\         ← Shared utilities
```

---

## 2. Naming Conventions

| Item | Convention | Example |
|---|---|---|
| Module prefix | ALL CAPS prefix | `FP_`, `APS_`, `CW_`, `VS_` |
| Entity class | Prefix + PascalCase | `FP_Referral`, `APS_Case` |
| DTO class | Entity + `DTO` | `FP_CaseDTO`, `FP_AssignedSocialWorkerDTO` |
| Interface | `I` + Module + Name | `IFPCase`, `IAps_Case`, `IFPEventNotes` |
| Manager class | Interface name without `I` + `Manager` | `FPCaseManager`, `Aps_CaseManager` |
| Page model | Descriptive + `Model` | `FPCaseCloseHistoryModel` |
| Page file | Descriptive | `FPCaseCloseHistory.cshtml` |
| Private fields | `m_` prefix | `m_Case`, `m_Log` |
| Method params | camelCase | `referralId`, `caseMangr` |

---

## 3. Solution Namespaces

| Project | Namespace |
|---|---|
| Web app | `Beraten.Hemaiya.GRIC` |
| Pages | `Beraten.Hemaiya.GRIC.Pages.<Module>` |
| Interfaces | `Beraten.Hemaiya.DataAccess` |
| Managers | `Beraten.Hemaiya.DataAccess` |
| Domain entities | `Beraten.Hemaiya.Domain` or `Beraten.Hemaiya.Domain.<Module>` |

---

## 4. Page Model Pattern

Every page model follows this exact pattern:

```csharp
using Beraten.Hemaiya.Domain.FP.Models;

namespace Beraten.Hemaiya.GRIC.Pages.FP.CaseWork
{
    [Authorize]
    public class FPCaseCloseHistoryModel(IFPCase caseMangr, IDbLogger logger) : SecurityPage
    {
        public IList<FP_CloseCaseHistoryListDTO> CaseReOpenHistoryList { get; set; }
        public int ReferralId { get; set; }

        private readonly IFPCase m_Case = caseMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int referralId)
        {
            try
            {
                ReferralId = referralId;
                CaseReOpenHistoryList = m_Case.SearchCloseCaseHistory(referralId);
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

**Rules:**
- Always inherit from `SecurityPage` (not `PageModel`)
- Always use `[Authorize]` attribute
- Always use primary constructor syntax: `Model(IService svc) : SecurityPage`
- Private fields: `m_` prefix, assigned in constructor body
- Always wrap in `try/catch`, log with `m_Log.CriticalEntry(User.Identity.Name, ex.ToString())`
- Always `throw;` after logging (never swallow exceptions)

---

## 5. Razor Page (.cshtml) Pattern

```cshtml
@page "{referralId}"
@model FPCaseCloseHistoryModel
@{
    ViewData["Title"] = "Case Close History";
}

@section SideMenu {
    @{
        await Html.RenderPartialAsync("_FPCaseMenuPartial", new MenuModel { CaseId = Model.ReferralId, Identifier = "Re-OpenCase" });
    }
}

@await Component.InvokeAsync("FPReferralInfoHeader", new { ReferralId = Model.ReferralId })

<partial name="_DataFormTitlePartial" model='new string("Case Close History")' />

@if (Model.SomeList is { } && Model.SomeList?.Count > 0)
{
    @(
        Html.Kendo().Grid(Model.SomeList)
            .Name("GridName")
            .Columns(columns =>
            {
                columns.Bound(c => c.FieldName).Title("Label").Width(120)
                    .HeaderHtmlAttributes(new { @style = "font-weight:bold;" });
            })
            .ToolBar(t => {
                t.Search();
                t.Excel().Text("Export to XL").HtmlAttributes(new { @class = "btn btn-xs btn-brownTwo" });
            })
            .Sortable()
            .Pageable(pageable => pageable.ButtonCount(10))
            .Excel(excel => excel
                .FileName("Export_" + TimeZoneUtility.DateTimeNowString + ".xlsx").AllPages(true))
    )
}
else
{
    <div class="col-md-12">
        <strong>No records were found.</strong>
    </div>
}
```

**Rules:**

- Always include `@section SideMenu { }` (even if empty)
- Use `_DataFormTitlePartial` for page title
- Use `TimeZoneUtility.DateTimeNowString` for file names
- Excel export button: `btn btn-xs btn-brownTwo`
- Empty result: simple `<strong>No records found.</strong>` in a `col-md-12` div
- Date format: `{0:MMM-dd-yyyy}`
- Header style: `new { @style = "font-weight:bold;" }` on every column

---

## 6. Manager Pattern (DataAccess)

```csharp
namespace Beraten.Hemaiya.DataAccess
{
    public class FPCaseManager : BaseDataManager, IFPCase
    {
        public FPCaseManager(BeratenDbConModel context) : base(context) { }

        public SomeEntity GetSomething(int id)
        {
            try
            {
                return FindEntity<SomeEntity>(id);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public IList<SomeDTO> GetListBySomething(int referralId)
        {
            try
            {
                return GetListData<SomeDTO>($"EXEC SP_Name @referralId={referralId}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public int CreateSomething(SomeEntity entity)
        {
            AddUpdateEntity<SomeEntity>(entity);
            return entity.Id;
        }

        public bool UpdateSomething(SomeEntity entity)
        {
            var toBeArchived = FindEntity<SomeEntity>(entity.Id);
            return UpdateAndArchiveEntity(entity, toBeArchived);
        }
    }
}
```

**Rules:**
- Always inherit `BaseDataManager`, implement interface
- Constructor: single param `BeratenDbConModel context`, pass to `base(context)`
- Use `dbModel.EntitySet` for LINQ queries
- Use `GetListData<DTO>("EXEC StoredProcName @param=val")` for stored procedures
- Use `FindEntity<T>(id)` for single record by PK
- Use `GetEntityFirstRowData<T>(x => ...)` for single with filter
- Use `GetEntityListDataNoTracking<T>(x => ...)` for list with filter
- Use `AddUpdateEntity<T>(entity)` to insert (sets Id on entity)
- Use `UpdateAndArchiveEntity(entity, original)` to update (archives old version)
- Always `Debug.WriteLine(ex.ToString()); throw;` in catch
- Use `#region / #endregion` to group methods by feature

---

## 7. Interface Pattern

```csharp
namespace Beraten.Hemaiya.DataAccess
{
    public interface IFPCase
    {
        #region CaseSomething
        IList<SomeDTO> GetSomethingList(int referralId);
        int CreateSomething(SomeEntity entity);
        bool UpdateSomething(SomeEntity entity);
        SomeEntity GetSomething(int id);
        #endregion CaseSomething
    }
}
```

**Rules:**
- Namespace: `Beraten.Hemaiya.DataAccess` (same for all interfaces)
- Use `#region / #endregion` to group methods
- No implementation — interface only

---

## 8. Domain Entity Pattern

```csharp
namespace Beraten.Hemaiya.Domain
{
    public class FP_SomeEntity
    {
        public int Id { get; set; }
        public int? ReferralId { get; set; }
        public string FieldName { get; set; }
        public bool IsActive { get; set; }
        public string RecordedBy { get; set; }
        public DateTime RecordedOn { get; set; }
    }

    // DTO for list views
    public class FP_SomeEntityDTO
    {
        public int Id { get; set; }
        public string FieldName { get; set; }
    }
}
```

**Rules:**
- Prefix with module: `FP_`, `APS_`, `CW_`
- Always include `Id`, `RecordedBy`, `RecordedOn` on main entities
- Soft-delete: use `IsActive` bool (never hard delete)
- DTOs are separate classes, suffix `DTO`, only the fields needed for display

---

## 9. DI Registration Steps (for a new module)

**Step 1 — Interface + Manager** in `Beraten.Hemaiya.DataAccess\DependencyInjection\DependencyInjection.cs` (insert-only):

```csharp
// Under the relevant section:
services.AddScoped<INewModule, NewModuleManager>();
```

**Step 2 — DbSet** in `Beraten.Hemaiya.DataAccess\DbModel\BeratenDbConModel .cs` (insert-only):

```csharp
public DbSet<NewEntity> NewEntities { get; set; }
```

**Step 3 — Page** in `Beraten.Hemaiya.GRIC\Pages\<Module>\`

---

## 10. Agent File Access Rules

| Action | Allowed Paths |
|---|---|
| **Create new file** | `Beraten.Hemaiya.GRIC/Pages/` (except Security/), `Beraten.Hemaiya.DataAccess/Ifaces/`, `Beraten.Hemaiya.DataAccess/Managers/`, `Beraten.Hemaiya.Domain/`, `.agent/` |
| **Edit existing** | Same as above, plus stored procedure scripts in `Beraten.Hemaiya.DataAccess/Misc/` (see Section 21) |
| **Read only** | `Beraten.Hemaiya.DataAccess/Misc/` lookup data and shared scripts (read to understand; edit only the SP scripts, Section 21) |
| **Insert-only edit** | `Beraten.Hemaiya.DataAccess/DependencyInjection/DependencyInjection.cs`, `Beraten.Hemaiya.DataAccess/DbModel/BeratenDbConModel .cs`, `Beraten.Hemaiya.GRIC/DependencyInjection/WebDependencyInjection.cs` |
| **NEVER touch** | `Pages/Security/`, `Pages/Shared/`, `Middleware/`, `Program.cs`, `*.csproj`, `Migrations/`, `Common/`, `BaseDataManager`, `appsettings*`, `bin/`, `obj/` |

---

## 11. Key Utilities

| Utility | Usage |
|---|---|
| `TimeZoneUtility.DateTimeNowString` | Current date/time string for file names |
| `m_Log.CriticalEntry(username, exception)` | Log errors |
| `User.Identity.Name` | Current logged-in user |
| `IDbLogger` | Inject for logging |
| `SecurityPage` | Base class for all page models |
| `dbModel` | EF DbContext (from BaseDataManager) |

---

## 12. Module Detection System (ModuleService)

This project has a **shared page** pattern where one page is reused across multiple modules. The module is detected from the URL path.

### How it works:

`ModuleService` (in `Beraten.Hemaiya.GRIC.Communications`) reads the current HTTP request path and returns the correct `ModuleId` enum:

```csharp
public ModuleId GetModuleId()
{
    var path = _httpContextAccessor.HttpContext?.Request?.Path.Value ?? string.Empty;

    if (path.Contains("/FP/", StringComparison.OrdinalIgnoreCase))
        return ModuleId.FP;
    else if (path.Contains("/APS/", StringComparison.OrdinalIgnoreCase))
        return ModuleId.APS;
    // ... etc
    return ModuleId.CW; // default
}
```

### Module ID → URL path mapping:

| ModuleId | URL path segment |
|---|---|
| `FP` | `/FP/` or `/FamilyPreservation/` |
| `APS` | `/APS/` or `/AdultProtective/` |
| `FC` | `/FC/` or `/FosterCare/` |
| `CT` | `/CT/` |
| `MH` | `/MH/` or `/MentalHealth/` |
| `ICWA` | `/ICWA/` |
| `FGDM` | `/FGDM/` |
| `Inventory` | `/Inventory/` |
| `VS` | `/VS/` |
| `CW` | default (everything else) |

### Shared/Common page route pattern:

Pages that are shared across modules use a catch-all route:

```cshtml
@page "{planId}/{**path}"
```

- `{planId}` — the record ID (e.g., referralId, caseId)
- `{**path}` — catch-all, captures the remaining URL so `ModuleService` can detect the module

This means the **same .cshtml page** handles requests from `/FP/CasePlan/123/something` and `/CW/CasePlan/123/something` — the page uses `ModuleService` to know which module it's in and renders accordingly.

### Also available as a static helper:

```csharp
// Use when you don't have DI available
var moduleId = ModuleHelper.GetModuleId(HttpContext);
```

### When creating a new shared page:

1. Use `@page "{planId}/{**path}"` route
2. Inject `IModuleService` in the page model constructor
3. Call `m_ModuleService.GetModuleId()` to determine context
4. Place the page under a neutral folder (e.g., `Pages/Shared/` or `Pages/Components/`)
5. Do NOT place it under a module-specific folder like `Pages/FP/`

### When creating a module-specific page:

- Place under the correct module folder: `Pages/FP/`, `Pages/APS/`, etc.
- No need for `ModuleService` — the module is implied by the folder

---

## 13. Side Menu Pattern

Every module has its own side menu partial in `Pages/Shared/`. The menu partial receives a `MenuModel` with `CaseId` and `Identifier`.

### How to render the side menu in a page:

```cshtml
@section SideMenu {
    @{
        await Html.RenderPartialAsync("_FPCaseMenuPartial", new MenuModel { CaseId = Model.ReferralId, Identifier = "Re-OpenCase" });
    }
}
```

- `CaseId` — the referral/case ID passed to all menu links
- `Identifier` — the `id` attribute of the `<li>` to highlight as active (e.g., `"Re-OpenCase"`)

### Available side menu partials per module:

| Module | Partial name |
|---|---|
| Family Preservation | `_FPCaseMenuPartial` |
| FP Dashboard | `_FPDashboardMenuPartial` |
| FP Read-Only | `_FPReadOnlyCaseMenuPartial` |
| Child Welfare | `_CaseMenuPartial` |
| CW Read-Only | `_ReadOnlyCaseMenuPartial` |
| APS | `_APSCaseMenuPartial` |
| APS Dashboard | `_APSDashboardMenuPartial` |
| Foster Care | `_FCDashboardMenuPartial` |
| ICWA | `_ICWACaseMenuPartial` |
| Mental Health | `_MHDashboardMenuPartial` |
| VS | `_VSCaseMenuPartial` |

### How to add a new item to a side menu:

Add a `<li>` with a unique `id` matching the `Identifier` you will pass from pages:

```html
<li id="MyNewFeature">
    <a asp-Page="@Navigator.MyNewPage" asp-route-referralId="@Model.CaseId">My New Feature</a>
</li>
```

---

## 14. Navigator (Page Routes)

**Never hardcode page URLs.** Always use constants from `Navigator` class (`Beraten.Hemaiya.GRIC.Pages.Navigator`).

```csharp
// Good ✅
asp-Page="@Navigator.FPReferral"
href="@Navigator.FPTCMCasePLan/@Model.CaseId"

// Bad ❌
asp-Page="/FP/Intake/FPReferral"
href="/FP/CasePlan/123"
```

### When adding a new page, register its path in Navigator:

```csharp
// In PageNavigator.cs — insert-only
#region FP
// ... existing entries ...
public const string MyNewFPPage = "/FP/SomeFolder/MyNewPage";
#endregion FP
```

---

## 15. Common Partial Views

### `_DataFormTitlePartial` — Page heading
```cshtml
<partial name="_DataFormTitlePartial" model='new string("My Page Title")' />
```

### `_SaveCancelPartial` — Save + Cancel buttons (with ReadOnly privilege check)
```cshtml
<partial name="_SaveCancelPartial" model="new CommitCancelModel { CancelUrl = Navigator.SomePage }" />
```
- Automatically checks `EnforceReadOnly` privilege per module
- Uses `ModuleHelper.GetModuleId()` internally — no extra code needed

### `_DeletePartial` — Delete confirmation
```cshtml
<partial name="_DeletePartial" model="new DeleteCancelModel { ListId = Model.Id, CancelUrl = Navigator.SomeList }" />
```
- Renders "Confirm Delete" and "Cancel" buttons
- Uses `preventMultipleClicks()` to avoid double-submit

### `_UpdateCancelPartial` — Update + Cancel buttons
```cshtml
<partial name="_UpdateCancelPartial" model="new CommitCancelModel { CancelUrl = Navigator.SomePage }" />
```

---

## 16. ViewComponent (Header Info)

Case/referral header info is rendered using ViewComponents, not partials:

```cshtml
@await Component.InvokeAsync("FPReferralInfoHeader", new { ReferralId = Model.ReferralId })
```

### Available header components:

| Component | Usage |
|---|---|
| `FPReferralInfoHeader` | FP referral header |
| `CaseInfoHeader` | CW case header |
| `APSCaseInfoHeader` | APS case header |
| `ICWAReferralInfoHeader` | ICWA referral header |
| `FamilyInfoHeader` | Family info header |
| `ChildInfoHeader` | Child info header |
| `ClientHeader` | Client support header |

---

## 17. Privilege / Authorization System

### `PrivilegedResource` enum

Controls which users can access which features. Each resource has a hex value. The agent **cannot** add new enum values — these must be done manually by the developer.

### Checking privileges in a page:

```csharp
// In page model (SecurityPage has Context)
bool canEdit = Context.CheckUserPrivilege(PrivilegedResource.FP_EnforceReadOnly);
```

### Module-level ReadOnly:

Each module has an `EnforceReadOnly` privilege:
- `PrivilegedResource.EnforceReadOnly` → CW
- `PrivilegedResource.FP_EnforceReadOnly` → FP
- `PrivilegedResource.APS_EnforceReadOnly` → APS
- `PrivilegedResource.ICWA_EnforceReadOnly` → ICWA
- `PrivilegedResource.CT_EnforceReadOnly` → CT
- `PrivilegedResource.FC_EnforceReadOnly` → FC
- `PrivilegedResource.MH_EnforceReadOnly` → MH
- `PrivilegedResource.FGDM_EnforceReadOnly` → FGDM

`_SaveCancelPartial` handles this check automatically — no extra code needed in page models.

### `[Authorize]` attribute:

Always put `[Authorize]` on every page model. The app-level policy requires authentication globally, but `[Authorize]` is still added per page as an explicit marker.

---

## 18. Button / CSS Class Conventions

| Element | Class |
|---|---|
| Save button | `btn btn-blueTwo` |
| Update button | `btn btn-blueTwo` |
| Cancel button | `btn btn-sliverOne` |
| Delete/Danger | `btn btn-redOne` |
| Export Excel | `btn btn-xs btn-brownTwo` |
| Gray action | `btn btn-grayOne` |

---

## 19. Not Verified

- Stored procedure conventions were taken from one script (`StoredProcedures.sql`, CW-style SPs). Module SP files and lookup data scripts in `Misc/` have not been reviewed (see Section 21)
- Partial views and components in Shared folder
- Authorization/privilege system (PrivilegedResource enum)
- SignalR Hubs

---

### 20.1 Where things live

| Item | Location |
|---|---|
| `.trdp` report files | `<Reports folder, e.g. Beraten.Hemaiya.GRIC\Reports\<Module>\>` |
| Report viewer page | `Beraten.Hemaiya.GRIC\Pages\<Module>\Reports\` (module-specific) |
| Reports REST service controller/config | `<existing Reports controller or service registration — NEVER EDIT>` |
| Report data | Stored procedures, same as other lists (`EXEC SP_Name @param=val`) |

### 20.2 How to link (show) a report on a page

1. Put the `.trdp` file in the Reports folder above (developer does this; the agent does not edit `.trdp` binaries).
2. Create the viewer page under `Pages\<Module>\Reports\` (same page model pattern as Section 4: `[Authorize]`, `SecurityPage`, try/catch + `m_Log`).
3. The page passes the report name/path and parameters (e.g. `ReferralId`) to the Report Viewer.
4. Register the page path in `Navigator` (Section 14), then link to it with `asp-Page="@Navigator.<ReportPage>"` and `asp-route-referralId="@Model.CaseId"`.
5. Add a side menu item if needed (Section 13).


```cshtml
@page "{referralId}"
@model FPSomeReportModel
@{
    ViewData["Title"] = "Some Report";
}

@section SideMenu { }

<partial name="_DataFormTitlePartial" model='new string("Some Report")' />

```

**Rules:**
- One viewer page per report (or one shared page that receives the report name; use Section 12 only if it must serve several modules)
- Pass only IDs/parameters from the URL; the report's data source runs the stored procedure
- Never hardcode the report page URL; use `Navigator`
- Report parameter names must match the parameter names defined inside the `.trdp` exactly

### 20.3 Access control

- `[Authorize]` on every report viewer page model (Section 17)
- The Reports REST service endpoint must stay authenticated (configured in existing service setup — do not change)
- If a report needs its own privilege, the developer adds a `PrivilegedResource` value manually (agent cannot)

### 20.4 Agent boundaries for reports

| Action | Allowed |
|---|---|
| Create/edit viewer page + page model under `Pages/<Module>/Reports/` | Yes |
| Add `Navigator` constant and side menu `<li>` | Yes (insert-only for Navigator) |
| Register services in `WebDependencyInjection.cs` | Insert-only, only if an existing report page does the same |
| Create or edit `.trdp` files | **No** — design in Report Designer, developer adds the file |
| Edit `Program.cs`, `appsettings*`, `*.csproj` (reporting packages, service config) | **No** — developer does manually |
| Add new stored procedures | **No** — developer creates in SQL Server (migrations are run manually) |
| Add `PrivilegedResource` enum values | **No** |

---

## 21. Stored Procedures (`Beraten.Hemaiya.DataAccess\Misc`)

All stored procedures (SPs) are SQL scripts kept in `Beraten.Hemaiya.DataAccess\Misc\`. They are **not** EF migrations: the developer runs them manually on the database. The agent only writes or fixes the `.sql` text. It never runs it and never connects to the database.

> This section was written from `StoredProcedures.sql` (about 17,000 lines, 276 SPs). Fill in the real file names in 21.1 and check that the module files follow the same pattern before relying on it.

### 21.1 What is in the Misc folder

| Kind | File(s) | Agent may |
|---|---|---|
| Main / CW stored procedures | `StoredProcedures.sql` | Read, fix, add SPs |
| Module-wise SPs | `<e.g. FP SP file>`, `<APS SP file>`, ... | Read, fix, add SPs |
| Shared SPs (used by more than one module) | `<file name>` | Read, fix, add SPs (check which modules call it first) |
| Lookup data scripts | `<file name>` | **Read only.** Use them to learn lookup table/column names and Ids. Do not change them unless the developer asks |

### 21.2 Fix vs new SP: workflow

1. Search all SP files in `Misc\` for the SP name before doing anything (`CREATE OR ALTER PROCEDURE [dbo].[<Name>]`).
2. **SP exists** → edit it in place in the file where it lives. Keep the name and parameters unless the Manager/DTO is changed too. Add one line to its Change History.
3. **SP does not exist** → add it to the correct module file. If the SP is used by several modules, put it in the shared file.
4. Check who calls it: the Manager method (`GetListData<DTO>("EXEC <Name> @param=val")`) and the page. A changed column list means the DTO and the page must be changed too.
5. Place the new/updated SP under the right ANSI section marker (21.3).
6. Tell the developer which SP files changed so they can run them.

### 21.3 Script layout

```sql
----------------------------------------------------------------------------------------------
-- LAST RUN ON TEST SERVER: <date>
-- LAST RUN ON PRODUCTION:  <date>
----------------------------------------------------------------------------------------------
-- DROP STATEMENTS GOES BELOW HERE
DROP PROCEDURE IF EXISTS [dbo].[<Name>]
GO
-- ANSI AND QUOTED OFF STORED PROCS
SET ANSI_NULLS OFF
GO
SET QUOTED_IDENTIFIER OFF
GO
-- ALL NEW AND UPDATED ANSI AND QUOTED OFF PROCS GOES BELOW
-- ... SPs ...
-- ANSI AND QUOTED ON STORED PROCS
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ALL NEW AND UPDATED ANSI AND QUOTED ON PROCS GOES BELOW
-- ... SPs ...
```

- Every SP ends with `GO`
- Use the **ANSI ON** section for normal SPs (the default for new SPs). The **ANSI OFF** section is used by the old dynamic-SQL search SPs that build strings with double quotes (`"SELECT "`). Put an SP there only if it must be built the same way
- Do not touch the "LAST RUN ON" dates; the developer updates them after running
- The DROP list at the top is not complete (237 DROP lines vs 276 SPs). Add a `DROP PROCEDURE IF EXISTS` line only when removing or renaming an SP. A new SP only needs `CREATE OR ALTER`
- To retire an SP, comment it out (`--`) and keep its DROP line; do not delete the text

### 21.4 Header comment (above every SP)

```sql
/************************************************************
Original Script Date: <year or date>

References
API: <IInterfaceName>
Manager: <ManagerName>
Page: <Pages.Module.PageName>

Description: <one or two lines: what it returns/does and where the result is shown>

Change History:
Date of Check-in:<dd-MMM-yy>    Developer: <developer name>
*****************************************************************/
```

- `References` lists the C# interface, manager and page that use the SP. Leave a field empty if there is none (some SPs have an empty `Page:`)
- Description says what it does in plain words (e.g. "To get and display the list of ... in the grid.")
- New SP: one Change History line. Fix: **add a new line** at the bottom, never overwrite old lines
- Date format in new entries: `15-Apr-26`. Developer is the real developer's name; ask the developer which name to write, do not invent one

### 21.5 Naming

| Item | Pattern | Example |
|---|---|---|
| List by key | `Get<Things>_By<Key>` | `GetFamilyNetworks_ByCaseId` |
| List all (no parent key) | `GetAll<Things>` | `GetAllCourtActions_ByChildId` |
| Search page | `<Thing>Search` | `ParentSearch`, `CaseNoteSearch` |
| Next number generator | `GetNext<Thing>Number` | `GetNextChildNumber` |
| Newer module-prefixed | `<Module>_<Name>` | `CW_GetMyCaseAlerts` |
| Table / column / alias | PascalCase | `AssessmentStartedDate` |
| Parameters | `@camelCase` (older) or `@PascalCase` (newer); follow the neighbouring SPs in the same file | `@caseId int`, `@UserId INT` |

- Always `CREATE OR ALTER PROCEDURE [dbo].[Name]`
- Parameter type is mostly `int`/`INT`; text search params are `NVARCHAR(100)`
- Parameter names are what the Manager passes in `EXEC Name @caseId=...`, so they must match exactly

### 21.6 Read (list) SP template

```sql
CREATE OR ALTER PROCEDURE [dbo].[GetSomethings_ByCaseId]
@caseId int
AS
BEGIN
	SET NOCOUNT ON;
	SELECT
		A.Id,
		A.SomeDate,
		COALESCE (C.FirstName + ' ', '') + COALESCE (C.LastName + ' ', '') AS ChildName,
		A.IsCompleted
	FROM [Somethings] A
	LEFT JOIN Children C ON C.Id = A.ChildId
	WHERE A.IsDeleted <> 1 AND A.CaseId = @caseId
	ORDER BY A.SomeDate DESC
END
GO
```

**Rules (seen across the script):**
- `SET NOCOUNT ON;` first
- Explicit column list with short table aliases (`A`, `C`, `CC`); avoid `SELECT *` (use it only for a final select from a temp table)
- Output column aliases are what the C# DTO reads (`GetListData<DTO>`), so alias them to the DTO property names. Verify against the DTO
- Soft delete filter: `WHERE X.IsDeleted <> 1` (used most). Some tables use `IsActive = 1`. Check the table's real column; the entity pattern in Section 8 says `IsActive`, but this script uses `IsDeleted` more often
- Full name: `COALESCE (C.FirstName + ' ', '') + COALESCE (C.MiddleName + ' ', '') + COALESCE (C.LastName + ' ', '')`
- Current date: `dbo.GetLocalDate()` (not `GETDATE()`) for local "today"
- Lookup text: `LEFT JOIN <Name>Lookup L ON L.Id = T.<Name>LookupId` (for example `GenderLookup`, `RaceLookup`, `LocationLookup`)
- Configurable days/limits: read from `SystemConfigurations` (by `Code`, `IsActive = 1`) with an `ISNULL(..., <default>)` fallback. Do not hardcode new thresholds
- Multi-select filters: pass a comma-separated string and split it with `STRING_SPLIT(@Ids, ',')` into a table variable; skip the filter when the parameter is NULL or empty
- Several-step logic: build a `#BaseData` temp table, then run one final `SELECT` with `ORDER BY`
- Use `-- comment` blocks to label each step in long SPs

### 21.7 Write SP template (insert/update/delete)

Use the transaction pattern from `ResetUserPrivileges`:

```sql
CREATE OR ALTER PROCEDURE [dbo].[DoSomething]
@AppRoleId int
AS
BEGIN TRY
	DECLARE @TranStarted bit
	SET @TranStarted = 0

	IF( @@TRANCOUNT = 0 )
	BEGIN
		BEGIN TRANSACTION
		SET @TranStarted = 1
	END
	ELSE
		SET @TranStarted = 0

	-- INSERT / UPDATE / DELETE here

	IF( @TranStarted = 1 )
	BEGIN
		SET @TranStarted = 0
		COMMIT TRANSACTION
	END
END TRY
BEGIN CATCH
	IF( @@ERROR <> 0 )
	BEGIN
		IF( @TranStarted = 1 )
		BEGIN
			SET @TranStarted = 0
			RAISERROR('ERROR OCCURE',1,1)
			ROLLBACK TRANSACTION
		END
	END
END CATCH
GO
```

- Most data writes go through EF (`AddUpdateEntity`, `UpdateAndArchiveEntity`, Section 6). Write SPs are rare; use them only for set-based work or number generation
- Number generators (`GetNextChildNumber` etc.) use an `OUTPUT` parameter (`@p nvarchar(100) output`) and lock `AutoGen` with `WITH (TABLOCKX, HOLDLOCK)`. Do not change these

### 21.8 Do / Do not

| Do | Do not |
|---|---|
| Search the SP files first, fix in place | Create a second copy of an SP with a new name to "fix" it |
| Keep the old Change History lines and add a new one | Rewrite or remove an old header |
| Match the parameter names the Manager already passes | Rename a parameter without changing the Manager call |
| Follow the style of the neighbouring SPs in the same file | Reformat or reorder untouched SPs (it makes the diff unreadable) |
| Use `CREATE OR ALTER` | Use plain `CREATE` / `ALTER` |
| Read lookup data scripts to get table/column names | Edit lookup data or run any SQL against the database |
| Tell the developer to run the changed script | Edit `Migrations/` for SP changes |

### 21.9 Table joins

Observed in `StoredProcedures.sql` (about 407 `INNER JOIN`, 370 `LEFT JOIN`, 15 `OUTER APPLY`, 5 `CROSS APPLY`). No `RIGHT`, `FULL` or `CROSS JOIN`, and no old `FROM A, B WHERE` joins.

| Need | Use |
|---|---|
| Related row must exist (e.g. `CaseChildren` → `Children`) | `INNER JOIN` |
| Related row may be missing (optional lookup, `Parents`, `AppUsers`, `TransferLogs`) | `LEFT JOIN` |
| Latest / top 1 related row | `OUTER APPLY (SELECT TOP 1 ... ORDER BY ... DESC) X` |
| Comma-separated Ids in a column | `STRING_SPLIT(col, ',')` |
| JSON column | `OUTER APPLY OPENJSON(...)` |

```sql
FROM [CaseChildren] CC
INNER JOIN Children C ON C.Id = CC.ChildId
INNER JOIN GenderLookup G ON G.Id = C.GenderLookupId
WHERE CC.CaseId = @caseId
```

**Rules:**
- Main table in `FROM`, then one join per line with its `ON` on the same line
- Condition is `ForeignKey = PrimaryKey` (`C.Id = CC.ChildId`)
- Short aliases (`CC`, `C`, `P`, `AU`, `T`). The same table gets different aliases in different SPs (`Cases C`, `Cas`, `Cs`), so keep one alias per table inside an SP and follow the neighbouring SPs
- Lookup tables: `LEFT JOIN <Name>Lookup L ON L.Id = T.<Name>LookupId` (`GenderLookup`, `RaceLookup`, `LocationLookup`, `CaseEventLookup`). Use `INNER JOIN` only if the lookup value is always set
- Soft-delete filter of the main table goes in `WHERE` (`A.IsDeleted <> 1`)
- Soft-delete filter of a `LEFT JOIN`ed table goes in its `ON`, otherwise the `LEFT JOIN` turns into an `INNER JOIN`:
  `LEFT JOIN CourtActions Act ON Act.PetitionId = Pet.Id AND Act.IsDeleted <> 1`
- Most-joined tables: `Cases`, `Children`, `CaseChildren`, `CaseParents`, `Parents`, `AppUsers`, `FamilyStructures`, `Report_SupervisorDecisions`, `TransferLogs`
- Do not build joins as strings (`@SQLFrom = @SQLFrom + " LEFT JOIN ..."`). That is only in the old search SPs; write new SPs with normal static joins

