----------------------------------------------------------------------------------------------
-- DiagnosticCenterBD — Delete All Table Data & Reset Primary Keys to Start From 1
-- Server: DESKTOP-QJN4D7V\SQLEXPRESS
--
-- Notes:
--   1. Each table has its own individual DELETE statement ordered child -> parent
--      so all foreign key constraints are respected.
--   2. You can run the entire script OR run any single table block individually.
--   3. After DELETE, DBCC CHECKIDENT (..., RESEED, 0) resets the IDENTITY seed so
--      the next inserted row starts at Id = 1 (guarded by last_value IS NOT NULL so
--      brand-new never-inserted tables also start at Id = 1 instead of Id = 0).
--   4. Tables without IDENTITY (APT_Settings, SET_CenterSettings) use fixed Id = 1
--      and do not require DBCC CHECKIDENT.
--   5. After clearing Sections C & D, re-run LookupData.sql to restore lookup rows,
--      AutoGen sequences, default settings, roles, permissions, and the admin login.
--   6. To clear ONLY transactional/test data without removing logins/settings/lookups,
--      run Section A only (and optionally reset AutoGen with: UPDATE dbo.AutoGen SET LastNumber = 0;).
----------------------------------------------------------------------------------------------

USE DiagnosticCenterBD;
GO

-- ============================================================
-- SECTION A: TRANSACTIONAL / BUSINESS DATA (Child -> Parent)
-- ============================================================

-- 1. RPT_ReportImages
DELETE FROM [dbo].[RPT_ReportImages];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.RPT_ReportImages') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[RPT_ReportImages]', RESEED, 0);
GO

-- 2. RPT_Reports
DELETE FROM [dbo].[RPT_Reports];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.RPT_Reports') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[RPT_Reports]', RESEED, 0);
GO

-- 3. LAB_TestOrderPayments
DELETE FROM [dbo].[LAB_TestOrderPayments];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.LAB_TestOrderPayments') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[LAB_TestOrderPayments]', RESEED, 0);
GO

-- 4. LAB_TestOrderItems
DELETE FROM [dbo].[LAB_TestOrderItems];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.LAB_TestOrderItems') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[LAB_TestOrderItems]', RESEED, 0);
GO

-- 5. LAB_TestOrders
DELETE FROM [dbo].[LAB_TestOrders];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.LAB_TestOrders') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[LAB_TestOrders]', RESEED, 0);
GO

-- 6. BIL_Payments
DELETE FROM [dbo].[BIL_Payments];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.BIL_Payments') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[BIL_Payments]', RESEED, 0);
GO

-- 7. BIL_InvoiceItems
DELETE FROM [dbo].[BIL_InvoiceItems];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.BIL_InvoiceItems') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[BIL_InvoiceItems]', RESEED, 0);
GO

-- 8. BIL_Invoices
DELETE FROM [dbo].[BIL_Invoices];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.BIL_Invoices') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[BIL_Invoices]', RESEED, 0);
GO

-- 9. APT_PrescriptionItems
DELETE FROM [dbo].[APT_PrescriptionItems];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.APT_PrescriptionItems') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[APT_PrescriptionItems]', RESEED, 0);
GO

-- 10. APT_Prescriptions
DELETE FROM [dbo].[APT_Prescriptions];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.APT_Prescriptions') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[APT_Prescriptions]', RESEED, 0);
GO

-- 11. APT_Appointments
DELETE FROM [dbo].[APT_Appointments];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.APT_Appointments') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[APT_Appointments]', RESEED, 0);
GO

-- 12. HR_SalaryRecords
DELETE FROM [dbo].[HR_SalaryRecords];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.HR_SalaryRecords') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[HR_SalaryRecords]', RESEED, 0);
GO

-- 13. FIN_Expenses
DELETE FROM [dbo].[FIN_Expenses];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.FIN_Expenses') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[FIN_Expenses]', RESEED, 0);
GO

-- 14. FIN_Transactions
DELETE FROM [dbo].[FIN_Transactions];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.FIN_Transactions') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[FIN_Transactions]', RESEED, 0);
GO

-- 15. ErrorLogs (optional table present in EF DbContext)
IF OBJECT_ID('dbo.ErrorLogs', 'U') IS NOT NULL
BEGIN
    DELETE FROM [dbo].[ErrorLogs];
    IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.ErrorLogs') AND last_value IS NOT NULL)
        DBCC CHECKIDENT ('[dbo].[ErrorLogs]', RESEED, 0);
END
GO

-- ============================================================
-- SECTION B: MASTER & CATALOG DATA (Child -> Parent)
-- ============================================================

-- 16. RPT_ReportTemplates
DELETE FROM [dbo].[RPT_ReportTemplates];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.RPT_ReportTemplates') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[RPT_ReportTemplates]', RESEED, 0);
GO

-- 17. LAB_Tests
DELETE FROM [dbo].[LAB_Tests];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.LAB_Tests') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[LAB_Tests]', RESEED, 0);
GO

-- 18. LAB_TestCategories
DELETE FROM [dbo].[LAB_TestCategories];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.LAB_TestCategories') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[LAB_TestCategories]', RESEED, 0);
GO

-- 19. APT_DoctorLeaves
DELETE FROM [dbo].[APT_DoctorLeaves];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.APT_DoctorLeaves') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[APT_DoctorLeaves]', RESEED, 0);
GO

-- 20. APT_DoctorSchedules
DELETE FROM [dbo].[APT_DoctorSchedules];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.APT_DoctorSchedules') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[APT_DoctorSchedules]', RESEED, 0);
GO

-- 21. HR_Staff
DELETE FROM [dbo].[HR_Staff];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.HR_Staff') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[HR_Staff]', RESEED, 0);
GO

-- 22. PT_Patients
DELETE FROM [dbo].[PT_Patients];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.PT_Patients') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[PT_Patients]', RESEED, 0);
GO

-- ============================================================
-- SECTION C: DASHBOARD, SECURITY, DOCTORS & SETTINGS
-- (After deleting these, re-run LookupData.sql to restore admin login)
-- ============================================================

-- 23. DSB_Widgets
DELETE FROM [dbo].[DSB_Widgets];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.DSB_Widgets') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[DSB_Widgets]', RESEED, 0);
GO

-- 24. SEC_UserPermissions
DELETE FROM [dbo].[SEC_UserPermissions];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.SEC_UserPermissions') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[SEC_UserPermissions]', RESEED, 0);
GO

-- 25. SEC_Users
DELETE FROM [dbo].[SEC_Users];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.SEC_Users') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[SEC_Users]', RESEED, 0);
GO

-- 26. SEC_RolePermissions
DELETE FROM [dbo].[SEC_RolePermissions];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.SEC_RolePermissions') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[SEC_RolePermissions]', RESEED, 0);
GO

-- 27. SEC_Roles
DELETE FROM [dbo].[SEC_Roles];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.SEC_Roles') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[SEC_Roles]', RESEED, 0);
GO

-- 28. Doctors
DELETE FROM [dbo].[Doctors];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.Doctors') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[Doctors]', RESEED, 0);
GO

-- 29. APT_Settings (Non-IDENTITY table — fixed Id = 1)
DELETE FROM [dbo].[APT_Settings];
GO

-- 30. SET_CenterSettings (Non-IDENTITY table — fixed Id = 1)
DELETE FROM [dbo].[SET_CenterSettings];
GO

-- ============================================================
-- SECTION D: AUTO-NUMBER & LOOKUP TABLES
-- (After deleting these, re-run LookupData.sql to restore defaults)
-- ============================================================

-- 31. AutoGen
-- Tip: To only reset counters without deleting rows, run:
--      UPDATE [dbo].[AutoGen] SET LastNumber = 0;
DELETE FROM [dbo].[AutoGen];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.AutoGen') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[AutoGen]', RESEED, 0);
GO

-- 32. PrescriptionFrequencyLookup
DELETE FROM [dbo].[PrescriptionFrequencyLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.PrescriptionFrequencyLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[PrescriptionFrequencyLookup]', RESEED, 0);
GO

-- 33. BloodGroupLookup
DELETE FROM [dbo].[BloodGroupLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.BloodGroupLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[BloodGroupLookup]', RESEED, 0);
GO

-- 34. ExpenseCategoryLookup
DELETE FROM [dbo].[ExpenseCategoryLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.ExpenseCategoryLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[ExpenseCategoryLookup]', RESEED, 0);
GO

-- 35. StaffRoleLookup
DELETE FROM [dbo].[StaffRoleLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.StaffRoleLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[StaffRoleLookup]', RESEED, 0);
GO

-- 36. PaymentMethodLookup
DELETE FROM [dbo].[PaymentMethodLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.PaymentMethodLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[PaymentMethodLookup]', RESEED, 0);
GO

-- 37. TestStatusLookup
DELETE FROM [dbo].[TestStatusLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.TestStatusLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[TestStatusLookup]', RESEED, 0);
GO

-- 38. AppointmentStatusLookup
DELETE FROM [dbo].[AppointmentStatusLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.AppointmentStatusLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[AppointmentStatusLookup]', RESEED, 0);
GO

-- 39. GenderLookup
DELETE FROM [dbo].[GenderLookup];
IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.GenderLookup') AND last_value IS NOT NULL)
    DBCC CHECKIDENT ('[dbo].[GenderLookup]', RESEED, 0);
GO
