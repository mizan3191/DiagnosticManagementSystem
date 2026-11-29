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
INSERT INTO GenderLookup (Name) VALUES ('Male'),('Female'),('Other');
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AppointmentStatusLookup')
CREATE TABLE AppointmentStatusLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));
INSERT INTO AppointmentStatusLookup (Name) VALUES ('Pending'),('Confirmed'),('Completed'),('Cancelled');
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TestStatusLookup')
CREATE TABLE TestStatusLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));
INSERT INTO TestStatusLookup (Name) VALUES ('Ordered'),('Sample Collected'),('Processing'),('Done');
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PaymentMethodLookup')
CREATE TABLE PaymentMethodLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));
INSERT INTO PaymentMethodLookup (Name) VALUES ('Cash'),('Card'),('bKash/Nagad'),('Insurance');
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StaffRoleLookup')
CREATE TABLE StaffRoleLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(50));
INSERT INTO StaffRoleLookup (Name) VALUES ('Admin'),('Doctor'),('Receptionist'),('Lab Technician'),('Accountant');
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ExpenseCategoryLookup')
CREATE TABLE ExpenseCategoryLookup (Id INT PRIMARY KEY IDENTITY, Name NVARCHAR(100));
INSERT INTO ExpenseCategoryLookup (Name) VALUES ('Rent'),('Utilities'),('Medical Supplies'),('Equipment'),('Staff Welfare'),('Maintenance'),('Miscellaneous');
GO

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
INSERT INTO AutoGen (GenType, LastNumber) VALUES ('Patient', 0), ('Invoice', 0);
GO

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
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllPatients]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        P.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS FullName,
        P.Phone,
        P.BloodGroup,
        G.Name AS Gender,
        P.DateOfBirth,
        P.RecordedOn
    FROM PT_Patients P
    LEFT JOIN GenderLookup G ON G.Id = P.GenderLookupId
    WHERE P.IsActive <> 0
    ORDER BY P.RecordedOn DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.PT.PTPatientList
Description: Searches patients by name, phone or patient code.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[SearchPatients]
@keyword NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        P.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS FullName,
        P.Phone,
        P.BloodGroup,
        G.Name AS Gender,
        P.DateOfBirth,
        P.RecordedOn
    FROM PT_Patients P
    LEFT JOIN GenderLookup G ON G.Id = P.GenderLookupId
    WHERE P.IsActive <> 0
      AND (P.FirstName LIKE '%' + @keyword + '%'
        OR P.LastName  LIKE '%' + @keyword + '%'
        OR P.Phone     LIKE '%' + @keyword + '%'
        OR P.PatientCode LIKE '%' + @keyword + '%')
    ORDER BY P.RecordedOn DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.PT.PTPatientProfile
Description: Returns full detail of a single patient by Id.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetPatient_ById]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        P.Id,
        P.PatientCode,
        P.FirstName,
        P.LastName,
        P.DateOfBirth,
        G.Name AS Gender,
        P.BloodGroup,
        P.Phone,
        P.Email,
        P.Address,
        P.Photo
    FROM PT_Patients P
    LEFT JOIN GenderLookup G ON G.Id = P.GenderLookupId
    WHERE P.Id = @patientId AND P.IsActive <> 0
END
GO

/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.PT.PTPatientRegister
Description: Generates the next sequential patient code.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetNextPatientCode]
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nextNum INT;
    UPDATE AutoGen WITH (TABLOCKX, HOLDLOCK)
    SET @nextNum = LastNumber + 1, LastNumber = LastNumber + 1
    WHERE GenType = 'Patient';
    SELECT 'DX-' + RIGHT('0000' + CAST(@nextNum AS NVARCHAR), 4) AS PatientCode;
END
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTAppointment
Manager: APTAppointmentManager
Page: Pages.APT.APTAppointmentList
Description: Returns all active appointments with patient and doctor names.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllAppointments]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.RecordedOn
    FROM APT_Appointments A
    INNER JOIN PT_Patients P ON P.Id = A.PatientId
    INNER JOIN Doctors D ON D.Id = A.DoctorId
    LEFT JOIN AppointmentStatusLookup S ON S.Id = A.StatusLookupId
    WHERE A.IsActive <> 0
    ORDER BY A.AppointmentDate DESC, A.AppointmentTime DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTAppointment
Manager: APTAppointmentManager
Page: Pages.APT.APTAppointmentList
Description: Returns appointments for a specific patient.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAppointments_ByPatientId]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.RecordedOn
    FROM APT_Appointments A
    INNER JOIN PT_Patients P ON P.Id = A.PatientId
    INNER JOIN Doctors D ON D.Id = A.DoctorId
    LEFT JOIN AppointmentStatusLookup S ON S.Id = A.StatusLookupId
    WHERE A.IsActive <> 0 AND A.PatientId = @patientId
    ORDER BY A.AppointmentDate DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTAppointment
Manager: APTAppointmentManager
Page: Pages.Index (Dashboard)
Description: Returns all appointments for a given date.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAppointments_ByDate]
@date DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.RecordedOn
    FROM APT_Appointments A
    INNER JOIN PT_Patients P ON P.Id = A.PatientId
    INNER JOIN Doctors D ON D.Id = A.DoctorId
    LEFT JOIN AppointmentStatusLookup S ON S.Id = A.StatusLookupId
    WHERE A.IsActive <> 0 AND A.AppointmentDate = @date
    ORDER BY A.AppointmentTime ASC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTAppointment
Manager: APTAppointmentManager
Page: Pages.APT.APTAppointmentDetail
Description: Returns full detail of a single appointment.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAppointmentDetail_ById]
@appointmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        A.PatientId,
        A.DoctorId,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        D.Specialization AS DoctorSpecialization,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.StatusLookupId,
        A.Notes
    FROM APT_Appointments A
    INNER JOIN PT_Patients P ON P.Id = A.PatientId
    INNER JOIN Doctors D ON D.Id = A.DoctorId
    LEFT JOIN AppointmentStatusLookup S ON S.Id = A.StatusLookupId
    WHERE A.Id = @appointmentId AND A.IsActive <> 0
END
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTPrescription
Manager: APTPrescriptionManager
Page: Pages.APT.APTConsultation
Description: Returns full prescription detail with patient and doctor info.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetPrescriptionDetail_ById]
@prescriptionId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        PR.Id,
        PR.AppointmentId,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        P.PatientCode,
        DATEDIFF(YEAR, P.DateOfBirth, GETDATE()) AS PatientAge,
        G.Name AS Gender,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        D.Specialization AS DoctorSpecialization,
        A.AppointmentDate,
        PR.ChiefComplaint,
        PR.Diagnosis,
        PR.Advice,
        PR.FollowUpDate
    FROM APT_Prescriptions PR
    INNER JOIN APT_Appointments A ON A.Id = PR.AppointmentId
    INNER JOIN PT_Patients P ON P.Id = A.PatientId
    INNER JOIN Doctors D ON D.Id = A.DoctorId
    LEFT JOIN GenderLookup G ON G.Id = P.GenderLookupId
    WHERE PR.Id = @prescriptionId AND PR.IsActive <> 0
END
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTPrescription
Manager: APTPrescriptionManager
Page: Pages.APT.APTConsultation
Description: Returns all medicine items for a prescription.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetPrescriptionItems_ByPrescriptionId]
@prescriptionId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        I.Id,
        I.MedicineName,
        I.Dose,
        I.Frequency,
        I.Duration,
        I.Instructions
    FROM APT_PrescriptionItems I
    WHERE I.PrescriptionId = @prescriptionId AND I.IsActive <> 0
    ORDER BY I.Id ASC
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTest
Manager: LABTestManager
Page: Pages.LAB.LABTestCatalog
Description: Returns all active tests with category name.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllTests]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        T.Id,
        C.Name AS CategoryName,
        T.TestName,
        T.TestCode,
        T.Price,
        T.SampleType,
        T.TurnaroundHours
    FROM LAB_Tests T
    INNER JOIN LAB_TestCategories C ON C.Id = T.CategoryId
    WHERE T.IsActive <> 0
    ORDER BY C.Name, T.TestName
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTest
Manager: LABTestManager
Page: Pages.LAB.LABTestOrderNew
Description: Returns tests filtered by category.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetTests_ByCategoryId]
@categoryId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        T.Id,
        C.Name AS CategoryName,
        T.TestName,
        T.TestCode,
        T.Price,
        T.SampleType,
        T.TurnaroundHours
    FROM LAB_Tests T
    INNER JOIN LAB_TestCategories C ON C.Id = T.CategoryId
    WHERE T.IsActive <> 0 AND T.CategoryId = @categoryId
    ORDER BY T.TestName
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTestOrder
Manager: LABTestOrderManager
Page: Pages.LAB.LABTestOrderList
Description: Returns all test orders with patient info and item count.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllTestOrders]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        O.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        O.OrderDate,
        O.TotalAmount,
        S.Name AS Status,
        (SELECT COUNT(*) FROM LAB_TestOrderItems I WHERE I.OrderId = O.Id AND I.IsActive <> 0) AS ItemCount
    FROM LAB_TestOrders O
    INNER JOIN PT_Patients P ON P.Id = O.PatientId
    LEFT JOIN TestStatusLookup S ON S.Id = O.StatusLookupId
    WHERE O.IsActive <> 0
    ORDER BY O.OrderDate DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTestOrder
Manager: LABTestOrderManager
Page: Pages.LAB.LABTestOrderDetail
Description: Returns all test order items for an order.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetTestOrderItems_ByOrderId]
@orderId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        I.Id,
        I.OrderId,
        T.TestName,
        T.TestCode,
        T.Price,
        T.SampleType,
        S.Name AS Status,
        COALESCE(ST.FirstName + ' ', '') + COALESCE(ST.LastName, '') AS TechnicianName
    FROM LAB_TestOrderItems I
    INNER JOIN LAB_Tests T ON T.Id = I.TestId
    LEFT JOIN TestStatusLookup S ON S.Id = I.StatusLookupId
    LEFT JOIN HR_Staff ST ON ST.Id = I.TechnicianId
    WHERE I.OrderId = @orderId AND I.IsActive <> 0
    ORDER BY I.Id ASC
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTestOrder
Manager: LABTestOrderManager
Page: Pages.PT.PTPatientProfile
Description: Returns all test orders for a patient.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetTestOrders_ByPatientId]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        O.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        O.OrderDate,
        O.TotalAmount,
        S.Name AS Status,
        (SELECT COUNT(*) FROM LAB_TestOrderItems I WHERE I.OrderId = O.Id AND I.IsActive <> 0) AS ItemCount
    FROM LAB_TestOrders O
    INNER JOIN PT_Patients P ON P.Id = O.PatientId
    LEFT JOIN TestStatusLookup S ON S.Id = O.StatusLookupId
    WHERE O.IsActive <> 0 AND O.PatientId = @patientId
    ORDER BY O.OrderDate DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IRPTReport
Manager: RPTReportManager
Page: Pages.RPT.RPTReportList
Description: Returns all reports with patient and test info.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllReports]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        R.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        T.TestName,
        RT.TemplateName,
        R.RecordedOn
    FROM RPT_Reports R
    INNER JOIN PT_Patients P ON P.Id = R.PatientId
    INNER JOIN RPT_ReportTemplates RT ON RT.Id = R.TemplateId
    INNER JOIN LAB_TestOrderItems OI ON OI.Id = R.TestOrderItemId
    INNER JOIN LAB_Tests T ON T.Id = OI.TestId
    WHERE R.IsActive <> 0
    ORDER BY R.RecordedOn DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IRPTReport
Manager: RPTReportManager
Page: Pages.PT.PTPatientProfile
Description: Returns all reports for a patient.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetReports_ByPatientId]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        R.Id,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        T.TestName,
        RT.TemplateName,
        R.RecordedOn
    FROM RPT_Reports R
    INNER JOIN PT_Patients P ON P.Id = R.PatientId
    INNER JOIN RPT_ReportTemplates RT ON RT.Id = R.TemplateId
    INNER JOIN LAB_TestOrderItems OI ON OI.Id = R.TestOrderItemId
    INNER JOIN LAB_Tests T ON T.Id = OI.TestId
    WHERE R.IsActive <> 0 AND R.PatientId = @patientId
    ORDER BY R.RecordedOn DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IRPTTemplate
Manager: RPTTemplateManager
Page: Pages.RPT.RPTTemplateList
Description: Returns all report templates with test name.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllReportTemplates]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        RT.Id,
        T.TestName,
        RT.TemplateName,
        RT.RecordedOn
    FROM RPT_ReportTemplates RT
    INNER JOIN LAB_Tests T ON T.Id = RT.TestId
    WHERE RT.IsActive <> 0
    ORDER BY T.TestName, RT.TemplateName
END
GO

/************************************************************
Original Script Date: 2026
References
API: IBILInvoice
Manager: BILInvoiceManager
Page: Pages.BIL.BILInvoiceList
Description: Returns all invoices with patient info and payment status.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllInvoices]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        I.Id,
        I.InvoiceNo,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        P.PatientCode,
        I.InvoiceDate,
        I.TotalAmount,
        I.PaidAmount,
        I.DueAmount,
        PM.Name AS PaymentMethod
    FROM BIL_Invoices I
    INNER JOIN PT_Patients P ON P.Id = I.PatientId
    LEFT JOIN PaymentMethodLookup PM ON PM.Id = I.PaymentMethodLookupId
    WHERE I.IsActive <> 0
    ORDER BY I.InvoiceDate DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IBILInvoice
Manager: BILInvoiceManager
Page: Pages.BIL.BILInvoiceNew
Description: Generates the next invoice number.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetNextInvoiceNo]
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nextNum INT;
    UPDATE AutoGen WITH (TABLOCKX, HOLDLOCK)
    SET @nextNum = LastNumber + 1, LastNumber = LastNumber + 1
    WHERE GenType = 'Invoice';
    SELECT 'INV-' + FORMAT(GETDATE(), 'yyyyMM') + '-' + RIGHT('000' + CAST(@nextNum AS NVARCHAR), 3) AS InvoiceNo;
END
GO

/************************************************************
Original Script Date: 2026
References
API: IBILInvoice
Manager: BILInvoiceManager
Page: Pages.PT.PTPatientProfile
Description: Returns all invoices for a patient.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetInvoices_ByPatientId]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        I.Id,
        I.InvoiceNo,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        P.PatientCode,
        I.InvoiceDate,
        I.TotalAmount,
        I.PaidAmount,
        I.DueAmount,
        PM.Name AS PaymentMethod
    FROM BIL_Invoices I
    INNER JOIN PT_Patients P ON P.Id = I.PatientId
    LEFT JOIN PaymentMethodLookup PM ON PM.Id = I.PaymentMethodLookupId
    WHERE I.IsActive <> 0 AND I.PatientId = @patientId
    ORDER BY I.InvoiceDate DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IHRStaff
Manager: HRStaffManager
Page: Pages.HR.HRStaffList
Description: Returns all active staff members with role name.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllStaff]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        S.Id,
        COALESCE(S.FirstName + ' ', '') + COALESCE(S.LastName, '') AS FullName,
        R.Name AS Role,
        S.Department,
        S.Phone,
        S.JoiningDate,
        S.BasicSalary
    FROM HR_Staff S
    LEFT JOIN StaffRoleLookup R ON R.Id = S.RoleLookupId
    WHERE S.IsActive <> 0
    ORDER BY S.FirstName, S.LastName
END
GO

/************************************************************
Original Script Date: 2026
References
API: IHRSalary
Manager: HRSalaryManager
Page: Pages.HR.HRSalaryList
Description: Returns salary records for a specific staff member.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetSalaryRecords_ByStaffId]
@staffId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        SR.Id,
        COALESCE(S.FirstName + ' ', '') + COALESCE(S.LastName, '') AS StaffName,
        R.Name AS Role,
        SR.Month,
        SR.Year,
        SR.BasicSalary,
        SR.Allowances,
        SR.Deductions,
        SR.NetPay,
        SR.PaidOn
    FROM HR_SalaryRecords SR
    INNER JOIN HR_Staff S ON S.Id = SR.StaffId
    LEFT JOIN StaffRoleLookup R ON R.Id = S.RoleLookupId
    WHERE SR.IsActive <> 0 AND SR.StaffId = @staffId
    ORDER BY SR.Year DESC, SR.Month DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IHRSalary
Manager: HRSalaryManager
Page: Pages.HR.HRSalaryList
Description: Returns salary records for a specific month and year.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetSalaryRecords_ByMonth]
@month INT,
@year  INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        SR.Id,
        COALESCE(S.FirstName + ' ', '') + COALESCE(S.LastName, '') AS StaffName,
        R.Name AS Role,
        SR.Month,
        SR.Year,
        SR.BasicSalary,
        SR.Allowances,
        SR.Deductions,
        SR.NetPay,
        SR.PaidOn
    FROM HR_SalaryRecords SR
    INNER JOIN HR_Staff S ON S.Id = SR.StaffId
    LEFT JOIN StaffRoleLookup R ON R.Id = S.RoleLookupId
    WHERE SR.IsActive <> 0 AND SR.Month = @month AND SR.Year = @year
    ORDER BY S.FirstName, S.LastName
END
GO

/************************************************************
Original Script Date: 2026
References
API: IFINExpense
Manager: FINExpenseManager
Page: Pages.FIN.FINExpenseList
Description: Returns all expenses with category name.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllExpenses]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        E.Id,
        C.Name AS Category,
        E.Amount,
        E.Description,
        E.ExpenseDate,
        E.PaidBy
    FROM FIN_Expenses E
    LEFT JOIN ExpenseCategoryLookup C ON C.Id = E.CategoryLookupId
    WHERE E.IsActive <> 0
    ORDER BY E.ExpenseDate DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IFINExpense
Manager: FINExpenseManager
Page: Pages.FIN.FINDashboard
Description: Returns expenses for a specific date.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetExpenses_ByDate]
@date DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        E.Id,
        C.Name AS Category,
        E.Amount,
        E.Description,
        E.ExpenseDate,
        E.PaidBy
    FROM FIN_Expenses E
    LEFT JOIN ExpenseCategoryLookup C ON C.Id = E.CategoryLookupId
    WHERE E.IsActive <> 0 AND E.ExpenseDate = @date
    ORDER BY E.Id DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IFINTransaction
Manager: FINTransactionManager
Page: Pages.FIN.FINDashboard
Description: Returns income, expense and net total for a specific date.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetDailySummary]
@date DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        @date AS Date,
        ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE 0 END), 0) AS TotalIncome,
        ISNULL(SUM(CASE WHEN TransactionType = 2 THEN Amount ELSE 0 END), 0) AS TotalExpense,
        ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE -Amount END), 0) AS NetAmount,
        0 AS TotalAppointments,
        0 AS TotalTests
    FROM FIN_Transactions
    WHERE IsActive <> 0 AND CAST(TransactionDate AS DATE) = @date
END
GO

/************************************************************
Original Script Date: 2026
References
API: IFINTransaction
Manager: FINTransactionManager
Page: Pages.FIN.FINDashboard
Description: Returns monthly income/expense summary.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetMonthlySummary]
@month INT,
@year  INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        @month AS Month,
        @year  AS Year,
        ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE 0 END), 0) AS TotalIncome,
        ISNULL(SUM(CASE WHEN TransactionType = 2 THEN Amount ELSE 0 END), 0) AS TotalExpense,
        ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE -Amount END), 0) AS NetAmount
    FROM FIN_Transactions
    WHERE IsActive <> 0
      AND MONTH(TransactionDate) = @month
      AND YEAR(TransactionDate)  = @year
END
GO

-- ============================================================
-- SAMPLE DATA (Optional - for testing)
-- ============================================================
-- INSERT INTO Doctors (FirstName, LastName, Specialization, Phone, ConsultationFee, IsActive, RecordedBy)
-- VALUES ('Rafiq', 'Ahmed', 'General Physician', '01700000001', 500, 1, 'admin'),
--        ('Nasrin', 'Akter', 'Gynecologist', '01700000002', 800, 1, 'admin');
