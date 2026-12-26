----------------------------------------------------------------------------------------------
-- DiagnosticCenterBD — Stored Procedures
-- Server: DESKTOP-QJN4D7V\SQLEXPRESS
-- LAST RUN ON DEV SERVER: <date>
-- LAST RUN ON PRODUCTION:  <date>
----------------------------------------------------------------------------------------------

-- ============================================================
-- DATABASE & TABLE CREATION
-- ============================================================
USE master;
GO
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'DiagnosticCenterBD')
    CREATE DATABASE DiagnosticCenterBD;
GO
USE DiagnosticCenterBD;
GO

-- ============================================================
-- LOOKUP TABLES
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GenderLookup')
CREATE TABLE GenderLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AppointmentStatusLookup')
CREATE TABLE AppointmentStatusLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TestStatusLookup')
CREATE TABLE TestStatusLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));

-- "Ready For Delivery" is offered once a test's report has been entered (Id = 5)
IF NOT EXISTS (SELECT 1 FROM TestStatusLookup WHERE Name = N'Ready For Delivery')

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PaymentMethodLookup')
CREATE TABLE PaymentMethodLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StaffRoleLookup')
CREATE TABLE StaffRoleLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ExpenseCategoryLookup')
CREATE TABLE ExpenseCategoryLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(100));

-- ============================================================
-- MAIN TABLES
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PT_Patients')
CREATE TABLE PT_Patients (
    Id              INT PRIMARY KEY IDENTITY,
    PatientCode     NVARCHAR(20)  NOT NULL,
    FirstName       NVARCHAR(100) NOT NULL,
    LastName        NVARCHAR(100) NOT NULL,
    DateOfBirth     DATE          NOT NULL,
    GenderLookupId  INT           NULL REFERENCES GenderLookup(Id),
    BloodGroup      NVARCHAR(5)   NULL,
    Phone           NVARCHAR(20)  NOT NULL,
    Email           NVARCHAR(150) NULL,
    Address         NVARCHAR(500) NULL,
    Photo           NVARCHAR(300) NULL,
    IsActive        BIT           NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100) NOT NULL,
    RecordedOn      DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Doctors')
CREATE TABLE Doctors (
    Id              INT PRIMARY KEY IDENTITY,
    FirstName       NVARCHAR(100) NOT NULL,
    LastName        NVARCHAR(100) NOT NULL,
    Specialization  NVARCHAR(200) NULL,
    Phone           NVARCHAR(20)  NULL,
    Email           NVARCHAR(150) NULL,
    ConsultationFee DECIMAL(10,2) NOT NULL DEFAULT 0,
    IsActive        BIT           NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100) NOT NULL,
    RecordedOn      DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'APT_Appointments')
CREATE TABLE APT_Appointments (
    Id                INT PRIMARY KEY IDENTITY,
    PatientId         INT           NOT NULL REFERENCES PT_Patients(Id),
    DoctorId          INT           NOT NULL REFERENCES Doctors(Id),
    AppointmentDate   DATE          NOT NULL,
    AppointmentTime   TIME          NOT NULL,
    StatusLookupId    INT           NOT NULL REFERENCES AppointmentStatusLookup(Id) DEFAULT 1,
    Notes             NVARCHAR(1000) NULL,
    IsActive          BIT           NOT NULL DEFAULT 1,
    RecordedBy        NVARCHAR(100) NOT NULL,
    RecordedOn        DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'APT_Prescriptions')
CREATE TABLE APT_Prescriptions (
    Id              INT PRIMARY KEY IDENTITY,
    AppointmentId   INT            NOT NULL REFERENCES APT_Appointments(Id),
    ChiefComplaint  NVARCHAR(1000) NULL,
    Diagnosis       NVARCHAR(1000) NULL,
    Advice          NVARCHAR(1000) NULL,
    FollowUpDate    DATE           NULL,
    IsActive        BIT            NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100)  NOT NULL,
    RecordedOn      DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'APT_PrescriptionItems')
CREATE TABLE APT_PrescriptionItems (
    Id              INT PRIMARY KEY IDENTITY,
    PrescriptionId  INT            NOT NULL REFERENCES APT_Prescriptions(Id),
    MedicineName    NVARCHAR(200)  NOT NULL,
    Dose            NVARCHAR(100)  NULL,
    Frequency       NVARCHAR(100)  NULL,
    Duration        NVARCHAR(100)  NULL,
    Instructions    NVARCHAR(500)  NULL,
    IsActive        BIT            NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100)  NOT NULL,
    RecordedOn      DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LAB_TestCategories')
CREATE TABLE LAB_TestCategories (
    Id          INT PRIMARY KEY IDENTITY,
    Name        NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    IsActive    BIT           NOT NULL DEFAULT 1,
    RecordedBy  NVARCHAR(100) NOT NULL,
    RecordedOn  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LAB_Tests')
CREATE TABLE LAB_Tests (
    Id              INT PRIMARY KEY IDENTITY,
    CategoryId      INT            NOT NULL REFERENCES LAB_TestCategories(Id),
    TestName        NVARCHAR(200)  NOT NULL,
    TestCode        NVARCHAR(50)   NOT NULL,
    Price           DECIMAL(10,2)  NOT NULL DEFAULT 0,
    SampleType      NVARCHAR(100)  NULL,
    TurnaroundHours INT            NOT NULL DEFAULT 24,
    IsActive        BIT            NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100)  NOT NULL,
    RecordedOn      DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LAB_TestOrders')
CREATE TABLE LAB_TestOrders (
    Id              INT PRIMARY KEY IDENTITY,
    PatientId       INT            NOT NULL REFERENCES PT_Patients(Id),
    AppointmentId   INT            NULL REFERENCES APT_Appointments(Id),
    OrderDate       DATETIME       NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(10,2)  NOT NULL DEFAULT 0,
    StatusLookupId  INT            NOT NULL REFERENCES TestStatusLookup(Id) DEFAULT 1,
    IsActive        BIT            NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100)  NOT NULL,
    RecordedOn      DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LAB_TestOrderItems')
CREATE TABLE LAB_TestOrderItems (
    Id              INT PRIMARY KEY IDENTITY,
    OrderId         INT            NOT NULL REFERENCES LAB_TestOrders(Id),
    TestId          INT            NOT NULL REFERENCES LAB_Tests(Id),
    StatusLookupId  INT            NOT NULL REFERENCES TestStatusLookup(Id) DEFAULT 1,
    TechnicianId    INT            NULL REFERENCES HR_Staff(Id),
    IsActive        BIT            NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100)  NOT NULL,
    RecordedOn      DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RPT_ReportTemplates')
CREATE TABLE RPT_ReportTemplates (
    Id                  INT PRIMARY KEY IDENTITY,
    TestId              INT            NOT NULL REFERENCES LAB_Tests(Id),
    TemplateName        NVARCHAR(200)  NOT NULL,
    FieldsJson          NVARCHAR(MAX)  NOT NULL DEFAULT '[]',
    ReferenceRangesJson NVARCHAR(MAX)  NOT NULL DEFAULT '[]',
    IsActive            BIT            NOT NULL DEFAULT 1,
    RecordedBy          NVARCHAR(100)  NOT NULL,
    RecordedOn          DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RPT_Reports')
CREATE TABLE RPT_Reports (
    Id              INT PRIMARY KEY IDENTITY,
    PatientId       INT            NOT NULL REFERENCES PT_Patients(Id),
    TestOrderItemId INT            NOT NULL REFERENCES LAB_TestOrderItems(Id),
    TemplateId      INT            NOT NULL REFERENCES RPT_ReportTemplates(Id),
    ReportDataJson  NVARCHAR(MAX)  NOT NULL DEFAULT '{}',
    IsActive        BIT            NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100)  NOT NULL,
    RecordedOn      DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BIL_Invoices')
CREATE TABLE BIL_Invoices (
    Id                      INT PRIMARY KEY IDENTITY,
    InvoiceNo               NVARCHAR(50)   NOT NULL,
    PatientId               INT            NOT NULL REFERENCES PT_Patients(Id),
    AppointmentId           INT            NULL REFERENCES APT_Appointments(Id),
    InvoiceDate             DATE           NOT NULL DEFAULT GETDATE(),
    TotalAmount             DECIMAL(10,2)  NOT NULL DEFAULT 0,
    PaidAmount              DECIMAL(10,2)  NOT NULL DEFAULT 0,
    DueAmount               DECIMAL(10,2)  NOT NULL DEFAULT 0,
    PaymentMethodLookupId   INT            NULL REFERENCES PaymentMethodLookup(Id),
    IsActive                BIT            NOT NULL DEFAULT 1,
    RecordedBy              NVARCHAR(100)  NOT NULL,
    RecordedOn              DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BIL_InvoiceItems')
CREATE TABLE BIL_InvoiceItems (
    Id          INT PRIMARY KEY IDENTITY,
    InvoiceId   INT            NOT NULL REFERENCES BIL_Invoices(Id),
    Description NVARCHAR(300)  NOT NULL,
    Quantity    INT            NOT NULL DEFAULT 1,
    UnitPrice   DECIMAL(10,2)  NOT NULL DEFAULT 0,
    Total       DECIMAL(10,2)  NOT NULL DEFAULT 0,
    IsActive    BIT            NOT NULL DEFAULT 1,
    RecordedBy  NVARCHAR(100)  NOT NULL,
    RecordedOn  DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BIL_Payments')
CREATE TABLE BIL_Payments (
    Id                      INT PRIMARY KEY IDENTITY,
    InvoiceId               INT            NOT NULL REFERENCES BIL_Invoices(Id),
    Amount                  DECIMAL(10,2)  NOT NULL DEFAULT 0,
    PaymentDate             DATETIME       NOT NULL DEFAULT GETDATE(),
    PaymentMethodLookupId   INT            NULL REFERENCES PaymentMethodLookup(Id),
    Notes                   NVARCHAR(500)  NULL,
    IsActive                BIT            NOT NULL DEFAULT 1,
    RecordedBy              NVARCHAR(100)  NOT NULL,
    RecordedOn              DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'HR_Staff')
CREATE TABLE HR_Staff (
    Id              INT PRIMARY KEY IDENTITY,
    FirstName       NVARCHAR(100) NOT NULL,
    LastName        NVARCHAR(100) NOT NULL,
    RoleLookupId    INT           NOT NULL REFERENCES StaffRoleLookup(Id),
    Department      NVARCHAR(100) NULL,
    JoiningDate     DATE          NOT NULL,
    BasicSalary     DECIMAL(10,2) NOT NULL DEFAULT 0,
    Phone           NVARCHAR(20)  NULL,
    NID             NVARCHAR(50)  NULL,
    Email           NVARCHAR(150) NULL,
    IsActive        BIT           NOT NULL DEFAULT 1,
    RecordedBy      NVARCHAR(100) NOT NULL,
    RecordedOn      DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'HR_SalaryRecords')
CREATE TABLE HR_SalaryRecords (
    Id          INT PRIMARY KEY IDENTITY,
    StaffId     INT           NOT NULL REFERENCES HR_Staff(Id),
    Month       INT           NOT NULL,
    Year        INT           NOT NULL,
    BasicSalary DECIMAL(10,2) NOT NULL DEFAULT 0,
    Allowances  DECIMAL(10,2) NOT NULL DEFAULT 0,
    Deductions  DECIMAL(10,2) NOT NULL DEFAULT 0,
    NetPay      DECIMAL(10,2) NOT NULL DEFAULT 0,
    PaidOn      DATETIME      NULL,
    IsActive    BIT           NOT NULL DEFAULT 1,
    RecordedBy  NVARCHAR(100) NOT NULL,
    RecordedOn  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'FIN_Expenses')
CREATE TABLE FIN_Expenses (
    Id                  INT PRIMARY KEY IDENTITY,
    CategoryLookupId    INT            NOT NULL REFERENCES ExpenseCategoryLookup(Id),
    Amount              DECIMAL(10,2)  NOT NULL DEFAULT 0,
    Description         NVARCHAR(500)  NULL,
    ExpenseDate         DATE           NOT NULL DEFAULT GETDATE(),
    PaidBy              NVARCHAR(100)  NULL,
    IsActive            BIT            NOT NULL DEFAULT 1,
    RecordedBy          NVARCHAR(100)  NOT NULL,
    RecordedOn          DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'FIN_Transactions')
CREATE TABLE FIN_Transactions (
    Id                  INT PRIMARY KEY IDENTITY,
    TransactionType     INT            NOT NULL, -- 1=Income, 2=Expense
    Amount              DECIMAL(10,2)  NOT NULL DEFAULT 0,
    ReferenceId         NVARCHAR(50)   NULL,
    ReferenceType       NVARCHAR(50)   NULL,
    TransactionDate     DATETIME       NOT NULL DEFAULT GETDATE(),
    Notes               NVARCHAR(500)  NULL,
    IsActive            BIT            NOT NULL DEFAULT 1,
    RecordedBy          NVARCHAR(100)  NOT NULL,
    RecordedOn          DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- AUTO-NUMBER TABLE
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AutoGen')
CREATE TABLE AutoGen (
    Id          INT PRIMARY KEY IDENTITY,
    GenType     NVARCHAR(50)  NOT NULL,
    LastNumber  INT           NOT NULL DEFAULT 0
);

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ============================================================
-- STORED PROCEDURES
-- ============================================================

/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.PT.PTPatientList
Description: Returns the full list of active patients for the grid.
Change History:
Date of Check-in: 29-Nov-26    Developer: AI
*************************************************************/
