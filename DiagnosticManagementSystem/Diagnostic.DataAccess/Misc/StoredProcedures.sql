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

-- "Ready For Delivery" is offered once a test's report has been entered (Id = 5)
IF NOT EXISTS (SELECT 1 FROM TestStatusLookup WHERE Name = N'Ready For Delivery')
INSERT INTO TestStatusLookup (Name) VALUES (N'Ready For Delivery');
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
@increment BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nextNum INT;
    IF @increment = 1
    BEGIN
        UPDATE AutoGen WITH (TABLOCKX, HOLDLOCK)
        SET @nextNum = LastNumber + 1, LastNumber = LastNumber + 1
        WHERE GenType = 'Patient';
    END
    ELSE
    BEGIN
        -- Preview only: do not consume the number
        SELECT @nextNum = LastNumber + 1 FROM AutoGen WHERE GenType = 'Patient';
    END
    SELECT 'DX-' + RIGHT('0000' + CAST(@nextNum AS NVARCHAR), 4) AS PatientCode;
END
GO

/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.APT.APTAppointmentNew
Description: Returns all active doctors for the appointment booking dropdown.
Change History:
Date of Check-in: 23-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllDoctors]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        D.Id,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS FullName,
        D.Specialization,
        D.Phone,
        D.ConsultationFee
    FROM Doctors D
    WHERE D.IsActive <> 0
    ORDER BY D.FirstName, D.LastName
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
        D.Degree AS DoctorDegree,
        D.Designation AS DoctorDesignation,
        D.CurrentWorkplace AS DoctorWorkplace,
        D.BMDCRegNo AS DoctorBMDCRegNo,
        A.AppointmentDate,
        PR.ChiefComplaint,
        PR.Temperature,
        PR.BloodPressure,
        PR.Pulse,
        PR.Diagnosis,
        PR.Advice,
        PR.FollowUpDate,
        PR.FollowUpNote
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
        I.Instructions,
        I.IntervalDays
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
        RT.TestId,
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
@increment BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nextNum INT;
    IF @increment = 1
    BEGIN
        UPDATE AutoGen WITH (TABLOCKX, HOLDLOCK)
        SET @nextNum = LastNumber + 1, LastNumber = LastNumber + 1
        WHERE GenType = 'Invoice';
    END
    ELSE
    BEGIN
        -- Preview only: do not consume the number
        SELECT @nextNum = LastNumber + 1 FROM AutoGen WHERE GenType = 'Invoice';
    END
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
        SR.StaffId,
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
        SR.StaffId,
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
Description: Returns income (payments received), expense and net total for a specific date.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
Date of Check-in: 23-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetDailySummary]
@date DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @income DECIMAL(18,2), @expense DECIMAL(18,2);
    SELECT @income = ISNULL(SUM(Amount), 0) FROM BIL_Payments WHERE IsActive <> 0 AND CAST(PaymentDate AS DATE) = @date;
    SELECT @expense = ISNULL(SUM(Amount), 0) FROM FIN_Expenses WHERE IsActive <> 0 AND CAST(ExpenseDate AS DATE) = @date;
    SELECT
        @date AS Date,
        @income AS TotalIncome,
        @expense AS TotalExpense,
        @income - @expense AS NetAmount,
        (SELECT COUNT(*) FROM APT_Appointments A WHERE A.IsActive <> 0 AND CAST(A.AppointmentDate AS DATE) = @date) AS TotalAppointments,
        (SELECT COUNT(*) FROM LAB_TestOrders O WHERE O.IsActive <> 0 AND CAST(O.OrderDate AS DATE) = @date) AS TotalTests
END
GO

/************************************************************
Original Script Date: 2026
References
API: IFINTransaction
Manager: FINTransactionManager
Page: Pages.FIN.FINDashboard
Description: Returns monthly income (payments received), expense and net summary.
Change History:
Date of Check-in: 29-Nov-26    Developer: <developer name>
Date of Check-in: 23-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetMonthlySummary]
@month INT,
@year  INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @income DECIMAL(18,2), @expense DECIMAL(18,2);
    SELECT @income = ISNULL(SUM(Amount), 0) FROM BIL_Payments WHERE IsActive <> 0 AND MONTH(PaymentDate) = @month AND YEAR(PaymentDate) = @year;
    SELECT @expense = ISNULL(SUM(Amount), 0) FROM FIN_Expenses WHERE IsActive <> 0 AND MONTH(ExpenseDate) = @month AND YEAR(ExpenseDate) = @year;
    SELECT
        @month AS Month,
        @year  AS Year,
        @income AS TotalIncome,
        @expense AS TotalExpense,
        @income - @expense AS NetAmount
END
GO

-- ============================================================
-- SAMPLE DATA (Optional - for testing)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Doctors)
INSERT INTO Doctors (FirstName, LastName, Specialization, Phone, ConsultationFee, IsActive, RecordedBy, RecordedOn)
VALUES ('Rafiq', 'Ahmed', 'General Physician', '01700000001', 500, 1, 'admin', GETDATE()),
       ('Nasrin', 'Akter', 'Gynecologist', '01700000002', 800, 1, 'admin', GETDATE());
GO

-- ============================================================
-- SECURITY: DYNAMIC LOGIN, ROLES & PAGE PERMISSIONS
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SEC_Roles')
CREATE TABLE SEC_Roles (
    Id          INT PRIMARY KEY IDENTITY,
    RoleName    NVARCHAR(50)  NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL,
    IsActive    BIT           NOT NULL DEFAULT 1,
    RecordedBy  NVARCHAR(100) NULL,
    RecordedOn  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SEC_RolePermissions')
CREATE TABLE SEC_RolePermissions (
    Id        INT PRIMARY KEY IDENTITY,
    RoleId    INT          NOT NULL REFERENCES SEC_Roles(Id) ON DELETE CASCADE,
    ModuleKey NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_SEC_RolePermissions UNIQUE (RoleId, ModuleKey)
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SEC_Users')
CREATE TABLE SEC_Users (
    Id           INT PRIMARY KEY IDENTITY,
    UserName     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    FullName     NVARCHAR(100) NULL,
    RoleId       INT           NOT NULL REFERENCES SEC_Roles(Id),
    IsActive     BIT           NOT NULL DEFAULT 1,
    LastLoginOn  DATETIME      NULL,
    RecordedBy   NVARCHAR(100) NULL,
    RecordedOn   DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- Default roles
IF NOT EXISTS (SELECT 1 FROM SEC_Roles)
BEGIN
    INSERT INTO SEC_Roles (RoleName, Description, RecordedBy) VALUES
    ('Admin',         'Full access to every module',                  'system'),
    ('Doctor',        'Patients, appointments, laboratory & reports', 'system'),
    ('Receptionist',  'Patients, appointments & billing',             'system'),
    ('Lab Technician','Laboratory & reports',                         'system'),
    ('Accountant',    'Billing, salary & finance',                    'system');
END
GO

-- Default permissions per role (only for roles that have none yet)
DECLARE @DefaultPerms TABLE (RoleName NVARCHAR(50), ModuleKey NVARCHAR(50));
INSERT INTO @DefaultPerms (RoleName, ModuleKey) VALUES
    ('Admin','Dashboard'), ('Admin','Patients'), ('Admin','Appointments'), ('Admin','Laboratory'), ('Admin','Reports'),
    ('Admin','Billing'), ('Admin','Staff'), ('Admin','Salary'), ('Admin','Finance'), ('Admin','Users'),
    ('Doctor','Dashboard'), ('Doctor','Patients'), ('Doctor','Appointments'), ('Doctor','Laboratory'), ('Doctor','Reports'),
    ('Receptionist','Dashboard'), ('Receptionist','Patients'), ('Receptionist','Appointments'), ('Receptionist','Billing'),
    ('Lab Technician','Dashboard'), ('Lab Technician','Laboratory'), ('Lab Technician','Reports'),
    ('Accountant','Dashboard'), ('Accountant','Billing'), ('Accountant','Salary'), ('Accountant','Finance');

INSERT INTO SEC_RolePermissions (RoleId, ModuleKey)
SELECT R.Id, D.ModuleKey
FROM @DefaultPerms D
INNER JOIN SEC_Roles R ON R.RoleName = D.RoleName
WHERE NOT EXISTS (SELECT 1 FROM SEC_RolePermissions P WHERE P.RoleId = R.Id);
GO

-- Default admin user (admin / admin123 — PBKDF2-SHA256 hash, change the password from the UI)
IF NOT EXISTS (SELECT 1 FROM SEC_Users)
INSERT INTO SEC_Users (UserName, PasswordHash, FullName, RoleId, IsActive, RecordedBy)
SELECT 'admin', 'PBKDF2$100000$KQKF1zyNMomeSfzpuAH40w==$k+8rNG6gI0uGCQBkpT9ysgGyCkoD3OBhahdbEL1keAo=', 'System Administrator', R.Id, 1, 'system'
FROM SEC_Roles R WHERE R.RoleName = 'Admin';
GO

/************************************************************
Original Script Date: 2026
References
API: ISecurity
Manager: SecurityManager
Page: Pages.Security.UserList
Description: Returns all users with their role name for the user management grid.
Change History:
Date of Check-in: 23-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllUsers]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        U.Id,
        U.UserName,
        ISNULL(U.FullName, '') AS FullName,
        U.RoleId,
        ISNULL(R.RoleName, '') AS RoleName,
        U.IsActive,
        U.LastLoginOn
    FROM SEC_Users U
    LEFT JOIN SEC_Roles R ON R.Id = U.RoleId
    ORDER BY U.UserName;
END
GO

/************************************************************
Original Script Date: 2026
References
API: ISecurity
Manager: SecurityManager
Page: Pages.Security.RoleList
Description: Returns all roles with user and permission counts for the role management grid.
Change History:
Date of Check-in: 23-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllRoles]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        R.Id,
        R.RoleName,
        ISNULL(R.Description, '') AS Description,
        R.IsActive,
        (SELECT COUNT(*) FROM SEC_Users U WHERE U.RoleId = R.Id) AS UserCount,
        (SELECT COUNT(*) FROM SEC_RolePermissions P WHERE P.RoleId = R.Id) AS PermissionCount
    FROM SEC_Roles R
    ORDER BY R.Id;
END
GO

-- ============================================================
-- SAMPLE DATA: UPAZILA-LEVEL DIAGNOSTIC TEST CATALOG
-- 5 common categories, 4-6 tests each (Bangladesh upazila level)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM LAB_TestCategories WHERE Name = N'Hematology')
    INSERT INTO LAB_TestCategories (Name, Description, IsActive, RecordedBy, RecordedOn) VALUES
    (N'Hematology', N'Blood counts, hemoglobin, ESR and related blood tests', 1, 'system', GETDATE());
IF NOT EXISTS (SELECT 1 FROM LAB_TestCategories WHERE Name = N'Biochemistry')
    INSERT INTO LAB_TestCategories (Name, Description, IsActive, RecordedBy, RecordedOn) VALUES
    (N'Biochemistry', N'Blood sugar, creatinine, bilirubin, liver enzymes and other chemistry tests', 1, 'system', GETDATE());
IF NOT EXISTS (SELECT 1 FROM LAB_TestCategories WHERE Name = N'Serology')
    INSERT INTO LAB_TestCategories (Name, Description, IsActive, RecordedBy, RecordedOn) VALUES
    (N'Serology', N'Antigen/antibody tests: typhoid, ASO, CRP, hepatitis, dengue', 1, 'system', GETDATE());
IF NOT EXISTS (SELECT 1 FROM LAB_TestCategories WHERE Name = N'Clinical Pathology (Urine & Stool)')
    INSERT INTO LAB_TestCategories (Name, Description, IsActive, RecordedBy, RecordedOn) VALUES
    (N'Clinical Pathology (Urine & Stool)', N'Routine urine, stool and pregnancy tests', 1, 'system', GETDATE());
IF NOT EXISTS (SELECT 1 FROM LAB_TestCategories WHERE Name = N'Microbiology')
    INSERT INTO LAB_TestCategories (Name, Description, IsActive, RecordedBy, RecordedOn) VALUES
    (N'Microbiology', N'Culture & sensitivity, AFB and Gram stain', 1, 'system', GETDATE());
GO

UPDATE LAB_TestCategories SET Description = N'Blood counts, hemoglobin, ESR and related blood tests'
WHERE Name = N'Hematology' AND Description IS NULL;
UPDATE LAB_TestCategories SET Description = N'Blood sugar, creatinine, bilirubin, liver enzymes and other chemistry tests'
WHERE Name = N'Biochemistry' AND Description = N'Chemistry tests';
UPDATE LAB_TestCategories SET Description = N'Antigen/antibody tests: typhoid, ASO, CRP, hepatitis, dengue'
WHERE Name = N'Serology' AND Description = N'Antigen/antibody tests';
GO

DECLARE @Tests TABLE (
    CategoryName    NVARCHAR(200),
    TestName        NVARCHAR(200),
    TestCode        NVARCHAR(50),
    Price           DECIMAL(10,2),
    SampleType      NVARCHAR(100),
    TurnaroundHours INT
);

INSERT INTO @Tests (CategoryName, TestName, TestCode, Price, SampleType, TurnaroundHours) VALUES
-- Hematology
(N'Hematology', N'Complete Blood Count (CBC)',            N'CBC',   400, N'Blood', 4),
(N'Hematology', N'Hemoglobin (Hb)',                       N'HGB',   150, N'Blood', 2),
(N'Hematology', N'ESR (Erythrocyte Sedimentation Rate)',  N'ESR',   150, N'Blood', 2),
(N'Hematology', N'Blood Grouping & Rh Factor',            N'BGRH',  200, N'Blood', 1),
(N'Hematology', N'Platelet Count',                        N'PLT',   300, N'Blood', 4),
-- Biochemistry
(N'Biochemistry', N'Blood Sugar (Fasting)',               N'FBS',   100, N'Blood', 2),
(N'Biochemistry', N'Blood Sugar (Random)',                N'RBS',   100, N'Blood', 1),
(N'Biochemistry', N'Serum Creatinine',                    N'SCR',   300, N'Serum', 4),
(N'Biochemistry', N'Serum Bilirubin (Total)',             N'BILT',  250, N'Serum', 4),
(N'Biochemistry', N'SGPT (ALT)',                          N'SGPT',  250, N'Serum', 4),
-- Serology
(N'Serology', N'Widal Test (Typhoid)',                    N'WIDAL', 300, N'Serum', 6),
(N'Serology', N'ASO Titre',                               N'ASO',   450, N'Serum', 24),
(N'Serology', N'CRP (C-Reactive Protein)',                N'CRP',   450, N'Serum', 6),
(N'Serology', N'HBsAg (Hepatitis B Surface Antigen)',     N'HBSAG', 350, N'Serum', 6),
(N'Serology', N'Anti-HCV (Hepatitis C Antibody)',         N'HCV',   450, N'Serum', 6),
(N'Serology', N'Dengue NS1 Antigen (ICT)',                N'DNS1',  500, N'Serum', 2),
-- Clinical Pathology (Urine & Stool)
(N'Clinical Pathology (Urine & Stool)', N'Urine R/M/E (Routine Examination)', N'URME', 150, N'Urine', 2),
(N'Clinical Pathology (Urine & Stool)', N'Urine Pregnancy Test (UPT)',       N'UPT',  150, N'Urine', 1),
(N'Clinical Pathology (Urine & Stool)', N'Stool R/M/E',                      N'SRME', 150, N'Stool', 2),
(N'Clinical Pathology (Urine & Stool)', N'Urine Sugar & Albumin',            N'USA',  100, N'Urine', 1),
(N'Clinical Pathology (Urine & Stool)', N'Stool Occult Blood Test',          N'SOBT', 200, N'Stool', 4),
-- Microbiology
(N'Microbiology', N'Pus Culture & Sensitivity',           N'PCULT', 1000, N'Pus',    72),
(N'Microbiology', N'Urine Culture & Sensitivity',         N'UCULT',  900, N'Urine',  72),
(N'Microbiology', N'Blood Culture & Sensitivity',         N'BCULT', 1200, N'Blood',  72),
(N'Microbiology', N'Sputum AFB (Ziehl-Neelsen Stain)',    N'AFB',    300, N'Sputum', 24),
(N'Microbiology', N'Gram Stain',                          N'GRAM',   200, N'Pus / Sputum', 4);

-- Normalise the three legacy QA test rows (only when they still carry their original names)
UPDATE LAB_Tests SET TestName = N'Complete Blood Count (CBC)', Price = 400, SampleType = N'Blood', TurnaroundHours = 4
WHERE TestCode = N'CBC' AND TestName = N'CBC';
UPDATE LAB_Tests SET TestName = N'Hemoglobin (Hb)', Price = 150, SampleType = N'Blood', TurnaroundHours = 2
WHERE TestCode = N'HGB' AND TestName = N'Hemoglobin';
UPDATE LAB_Tests SET TestName = N'Widal Test (Typhoid)', Price = 300, SampleType = N'Serum', TurnaroundHours = 6
WHERE TestCode = N'WIDAL' AND TestName = N'Widal Test';

INSERT INTO LAB_Tests (CategoryId, TestName, TestCode, Price, SampleType, TurnaroundHours, IsActive, RecordedBy, RecordedOn)
SELECT C.Id, T.TestName, T.TestCode, T.Price, T.SampleType, T.TurnaroundHours, 1, 'system', GETDATE()
FROM @Tests T
INNER JOIN LAB_TestCategories C ON C.Name = T.CategoryName
WHERE NOT EXISTS (SELECT 1 FROM LAB_Tests X WHERE X.TestCode = T.TestCode);
GO

-- ============================================================
-- SAMPLE DATA: REPORT TEMPLATES WITH AGE & SEX REFERENCE RANGES
-- One template per lab test (26 tests). Each parameter carries its own
-- reference values: gender (Any/Male/Female) + age band in completed
-- years (minAge..maxAge, inclusive) + normal min/max or free text.
-- Stored in RPT_ReportTemplates.FieldsJson.
-- ============================================================
DECLARE @Templates TABLE (
    TestCode     NVARCHAR(50),
    TemplateName NVARCHAR(200),
    FieldsJson   NVARCHAR(MAX)
);

INSERT INTO @Templates (TestCode, TemplateName, FieldsJson) VALUES
(N'CBC', N'Complete Blood Count (CBC)', N'[{"label":"Total Count","type":"heading","unit":"","options":"","ranges":[]},{"label":"Hemoglobin","type":"number","unit":"g/dL","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":13.0,"max":17.0},{"gender":"Female","minAge":18,"maxAge":120,"min":12.0,"max":15.5},{"gender":"Any","minAge":13,"maxAge":17,"min":12.0,"max":16.0},{"gender":"Any","minAge":6,"maxAge":12,"min":11.5,"max":15.5},{"gender":"Any","minAge":2,"maxAge":5,"min":11.0,"max":14.0},{"gender":"Any","minAge":0,"maxAge":1,"min":10.0,"max":14.0}]},{"label":"Total WBC","type":"number","unit":"x10^3/uL","options":"","ranges":[{"gender":"Any","minAge":18,"maxAge":120,"min":4.0,"max":11.0},{"gender":"Any","minAge":0,"maxAge":17,"min":5.0,"max":15.0}]},{"label":"Platelet Count","type":"number","unit":"x10^3/uL","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":150,"max":400}]},{"label":"RBC","type":"number","unit":"million/uL","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":4.5,"max":5.5},{"gender":"Female","minAge":18,"maxAge":120,"min":4.0,"max":5.0},{"gender":"Any","minAge":0,"maxAge":17,"min":4.0,"max":5.5}]},{"label":"PCV (Hematocrit)","type":"number","unit":"%","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":40,"max":50},{"gender":"Female","minAge":18,"maxAge":120,"min":36,"max":46},{"gender":"Any","minAge":0,"maxAge":17,"min":35,"max":45}]},{"label":"MCV","type":"number","unit":"fL","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":80,"max":100}]},{"label":"MCH","type":"number","unit":"pg","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":27,"max":32}]},{"label":"MCHC","type":"number","unit":"g/dL","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":32,"max":36}]},{"label":"Differential Count","type":"heading","unit":"","options":"","ranges":[]},{"label":"Neutrophils","type":"number","unit":"%","options":"","ranges":[{"gender":"Any","minAge":18,"maxAge":120,"min":40,"max":75},{"gender":"Any","minAge":0,"maxAge":17,"min":30,"max":65}]},{"label":"Lymphocytes","type":"number","unit":"%","options":"","ranges":[{"gender":"Any","minAge":18,"maxAge":120,"min":20,"max":45},{"gender":"Any","minAge":0,"maxAge":17,"min":30,"max":65}]},{"label":"Eosinophils","type":"number","unit":"%","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":1,"max":6}]},{"label":"Monocytes","type":"number","unit":"%","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":2,"max":10}]},{"label":"Basophils","type":"number","unit":"%","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0,"max":1}]},{"label":"Others","type":"heading","unit":"","options":"","ranges":[]},{"label":"ESR","type":"number","unit":"mm in 1st hour","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":0,"max":15},{"gender":"Female","minAge":18,"maxAge":120,"min":0,"max":20},{"gender":"Any","minAge":0,"maxAge":17,"min":0,"max":10}]}]'),
(N'HGB', N'Hemoglobin (Hb)', N'[{"label":"Hemoglobin","type":"number","unit":"g/dL","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":13.0,"max":17.0},{"gender":"Female","minAge":18,"maxAge":120,"min":12.0,"max":15.5},{"gender":"Any","minAge":13,"maxAge":17,"min":12.0,"max":16.0},{"gender":"Any","minAge":6,"maxAge":12,"min":11.5,"max":15.5},{"gender":"Any","minAge":2,"maxAge":5,"min":11.0,"max":14.0},{"gender":"Any","minAge":0,"maxAge":1,"min":10.0,"max":14.0}]}]'),
(N'ESR', N'ESR (Erythrocyte Sedimentation Rate)', N'[{"label":"ESR","type":"number","unit":"mm in 1st hour","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":0,"max":15},{"gender":"Female","minAge":18,"maxAge":120,"min":0,"max":20},{"gender":"Any","minAge":0,"maxAge":17,"min":0,"max":10}]}]'),
(N'BGRH', N'Blood Grouping & Rh Factor', N'[{"label":"Blood Group","type":"select","unit":"","options":"A+, A-, B+, B-, AB+, AB-, O+, O-","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"A+, A-, B+, B-, AB+, AB-, O+, O-"}]},{"label":"Rh Factor","type":"select","unit":"","options":"Positive, Negative","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Positive or Negative"}]}]'),
(N'PLT', N'Platelet Count', N'[{"label":"Platelet Count","type":"number","unit":"x10^3/uL","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":150,"max":400}]},{"label":"Remarks","type":"text","unit":"","options":"","ranges":[]}]'),
(N'FBS', N'Blood Sugar (Fasting)', N'[{"label":"Fasting Blood Sugar","type":"number","unit":"mmol/L","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":3.9,"max":5.6,"text":"Normal"}]},{"label":"Remarks","type":"text","unit":"","options":"","ranges":[]}]'),
(N'RBS', N'Blood Sugar (Random)', N'[{"label":"Random Blood Sugar","type":"number","unit":"mmol/L","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":3.9,"max":7.8,"text":"Normal"}]},{"label":"Remarks","type":"text","unit":"","options":"","ranges":[]}]'),
(N'SCR', N'Serum Creatinine', N'[{"label":"Serum Creatinine","type":"number","unit":"mg/dL","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":0.7,"max":1.3},{"gender":"Female","minAge":18,"maxAge":120,"min":0.6,"max":1.1},{"gender":"Any","minAge":13,"maxAge":17,"min":0.5,"max":1.0},{"gender":"Any","minAge":0,"maxAge":12,"min":0.3,"max":0.7}]}]'),
(N'BILT', N'Serum Bilirubin (Total)', N'[{"label":"Total Bilirubin","type":"number","unit":"mg/dL","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0.2,"max":1.2}]}]'),
(N'SGPT', N'SGPT (ALT)', N'[{"label":"SGPT (ALT)","type":"number","unit":"U/L","options":"","ranges":[{"gender":"Male","minAge":18,"maxAge":120,"min":0,"max":45},{"gender":"Female","minAge":18,"maxAge":120,"min":0,"max":35},{"gender":"Any","minAge":0,"maxAge":17,"min":0,"max":40}]}]'),
(N'WIDAL', N'Widal Test (Typhoid)', N'[{"label":"S. Typhi O","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"< 1:80 (Not significant)"}]},{"label":"S. Typhi H","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"< 1:80 (Not significant)"}]},{"label":"S. Paratyphi AH","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"< 1:80 (Not significant)"}]},{"label":"S. Paratyphi BH","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"< 1:80 (Not significant)"}]},{"label":"Remarks","type":"text","unit":"","options":"","ranges":[]}]'),
(N'ASO', N'ASO Titre', N'[{"label":"ASO Titre","type":"number","unit":"IU/mL","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0,"max":200}]}]'),
(N'CRP', N'CRP (C-Reactive Protein)', N'[{"label":"CRP","type":"number","unit":"mg/L","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0,"max":6,"text":"Normal"}]}]'),
(N'HBSAG', N'HBsAg (Hepatitis B Surface Antigen)', N'[{"label":"HBsAg (ICT)","type":"select","unit":"","options":"Negative, Positive","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Negative"}]}]'),
(N'HCV', N'Anti-HCV (Hepatitis C Antibody)', N'[{"label":"Anti-HCV (ICT)","type":"select","unit":"","options":"Negative, Positive","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Negative"}]}]'),
(N'DNS1', N'Dengue NS1 Antigen (ICT)', N'[{"label":"Dengue NS1 Antigen","type":"select","unit":"","options":"Negative, Positive","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Negative"}]}]'),
(N'URME', N'Urine R/M/E (Routine Examination)', N'[{"label":"Colour","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Pale yellow"}]},{"label":"Appearance","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Clear"}]},{"label":"Specific Gravity","type":"number","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":1.005,"max":1.03}]},{"label":"pH","type":"number","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":4.6,"max":8.0}]},{"label":"Albumin","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Absent"}]},{"label":"Sugar","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Absent"}]},{"label":"Pus Cells","type":"number","unit":"/HPF","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0,"max":5}]},{"label":"RBC","type":"number","unit":"/HPF","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0,"max":2}]},{"label":"Epithelial Cells","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Few"}]},{"label":"Casts / Crystals","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Absent"}]}]'),
(N'UPT', N'Urine Pregnancy Test (UPT)', N'[{"label":"Urine Pregnancy Test","type":"select","unit":"","options":"Negative, Positive","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Negative"}]}]'),
(N'SRME', N'Stool R/M/E', N'[{"label":"Colour","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Brown"}]},{"label":"Consistency","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Soft / Formed"}]},{"label":"Ova","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Not found"}]},{"label":"Cyst","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Not found"}]},{"label":"Occult Blood","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Negative"}]},{"label":"Pus Cells","type":"number","unit":"/HPF","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0,"max":5}]},{"label":"RBC","type":"number","unit":"/HPF","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"min":0,"max":2}]}]'),
(N'USA', N'Urine Sugar & Albumin', N'[{"label":"Urine Sugar","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Absent"}]},{"label":"Urine Albumin","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Absent"}]}]'),
(N'SOBT', N'Stool Occult Blood Test', N'[{"label":"Occult Blood","type":"select","unit":"","options":"Negative, Positive","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Negative"}]}]'),
(N'PCULT', N'Pus Culture & Sensitivity', N'[{"label":"Organism Grown","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"No growth"}]},{"label":"Colony Count","type":"text","unit":"","options":"","ranges":[]},{"label":"Antibiotic Sensitivity","type":"textarea","unit":"","options":"","ranges":[]}]'),
(N'UCULT', N'Urine Culture & Sensitivity', N'[{"label":"Organism Grown","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"No significant growth (below 10^5 CFU/mL)"}]},{"label":"Colony Count","type":"text","unit":"","options":"","ranges":[]},{"label":"Antibiotic Sensitivity","type":"textarea","unit":"","options":"","ranges":[]}]'),
(N'BCULT', N'Blood Culture & Sensitivity', N'[{"label":"Organism Grown","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"No growth after 72 hours"}]},{"label":"Antibiotic Sensitivity","type":"textarea","unit":"","options":"","ranges":[]}]'),
(N'AFB', N'Sputum AFB (Ziehl-Neelsen Stain)', N'[{"label":"AFB Result","type":"select","unit":"","options":"Negative for AFB, Positive for AFB (1+), Positive for AFB (2+), Positive for AFB (3+)","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Negative for AFB"}]},{"label":"Remarks","type":"text","unit":"","options":"","ranges":[]}]'),
(N'GRAM', N'Gram Stain', N'[{"label":"Sample","type":"text","unit":"","options":"","ranges":[]},{"label":"Gram Positive Cocci","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Not seen"}]},{"label":"Gram Negative Bacilli","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Not seen"}]},{"label":"Pus Cells","type":"text","unit":"","options":"","ranges":[{"gender":"Any","minAge":0,"maxAge":120,"text":"Few"}]},{"label":"Remarks","type":"text","unit":"","options":"","ranges":[]}]');

-- Upgrade the two legacy QA templates in place (keeps their Id so existing reports keep working)
UPDATE RT
SET TemplateName = T.TemplateName,
    FieldsJson = T.FieldsJson,
    ReferenceRangesJson = N'[]',
    IsActive = 1,
    RecordedBy = 'system',
    RecordedOn = GETDATE()
FROM RPT_ReportTemplates RT
INNER JOIN LAB_Tests LT ON LT.Id = RT.TestId
INNER JOIN @Templates T ON T.TestCode = LT.TestCode
WHERE (LT.TestCode = N'CBC' AND RT.TemplateName = N'CBC Report v2')
   OR (LT.TestCode = N'HGB' AND RT.TemplateName = N'Hemoglobin Report');

-- Create templates for the remaining tests
INSERT INTO RPT_ReportTemplates (TestId, TemplateName, FieldsJson, ReferenceRangesJson, IsActive, RecordedBy, RecordedOn)
SELECT LT.Id, T.TemplateName, T.FieldsJson, N'[]', 1, 'system', GETDATE()
FROM @Templates T
INNER JOIN LAB_Tests LT ON LT.TestCode = T.TestCode
WHERE NOT EXISTS (SELECT 1 FROM RPT_ReportTemplates RT WHERE RT.TestId = LT.Id);
GO

-- ============================================================
-- CENTER PROFILE (LETTERHEAD) SETTINGS + REPORT INTERPRETATION
-- Used by the printed report letterhead (RPTReportView) and the
-- money receipt (BILMoneyReceipt). Single row: SET_CenterSettings.Id = 1.
-- ============================================================
IF OBJECT_ID('dbo.SET_CenterSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SET_CenterSettings (
        Id                       INT PRIMARY KEY,
        CenterName               NVARCHAR(200) NOT NULL,
        Tagline                  NVARCHAR(200) NULL,
        RegNo                    NVARCHAR(100) NULL,
        Address                  NVARCHAR(300) NULL,
        Phone                    NVARCHAR(100) NULL,
        Email                    NVARCHAR(150) NULL,
        Website                  NVARCHAR(200) NULL,
        LogoPath                 NVARCHAR(300) NULL,
        LabInchargeName          NVARCHAR(150) NULL,
        LabInchargeDesignation   NVARCHAR(100) NULL,
        PathologistName          NVARCHAR(150) NULL,
        PathologistDesignation   NVARCHAR(100) NULL,
        WorkTimings              NVARCHAR(200) NULL,
        FooterNote               NVARCHAR(300) NULL,
        Disclaimer               NVARCHAR(1000) NULL,
        ReceiptNote              NVARCHAR(500) NULL,
        UpdatedBy                NVARCHAR(100) NULL,
        UpdatedOn                DATETIME2 NULL
    );
END
GO

IF COL_LENGTH('dbo.SET_CenterSettings', 'ReceiptNote') IS NULL
BEGIN
    ALTER TABLE dbo.SET_CenterSettings ADD ReceiptNote NVARCHAR(500) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SET_CenterSettings WHERE Id = 1)
BEGIN
    INSERT INTO dbo.SET_CenterSettings
        (Id, CenterName, Tagline, RegNo, Address, Phone, Email, Website, LogoPath,
         LabInchargeName, LabInchargeDesignation, PathologistName, PathologistDesignation,
         WorkTimings, FooterNote, Disclaimer, ReceiptNote, UpdatedBy, UpdatedOn)
    VALUES
        (1, N'Your Diagnostic Center', N'Diagnostic & Consultation Center', N'XXXX-XXXX',
         N'123, Main Road, Dhaka', N'+880 1XXX-XXXXXX', N'info@yourcenter.com', N'www.yourcenter.com', N'',
         N'Lab Incharge', N'Lab Incharge', N'Dr. Pathologist', N'MBBS, MD (Pathology)',
         N'Monday to Sunday, 8 am to 8 pm', N'NOT VALID FOR MEDICO LEGAL PURPOSE',
         N'Please correlate clinically. Although the test results are checked thoroughly, in case of any unexpected test results which could be due to machine error or typing error or any other reason please contact the lab immediately for a free evaluation.',
         N'This is a computer generated money receipt. Please keep it for future reference.',
         N'system', GETDATE());
END
GO

UPDATE dbo.SET_CenterSettings
SET ReceiptNote = N'This is a computer generated money receipt. Please keep it for future reference.'
WHERE Id = 1 AND (ReceiptNote IS NULL OR ReceiptNote = N'');
GO

-- Optional interpretation / comments block printed under the result table
IF COL_LENGTH('dbo.RPT_ReportTemplates', 'Interpretation') IS NULL
BEGIN
    ALTER TABLE dbo.RPT_ReportTemplates ADD Interpretation NVARCHAR(MAX) NULL;
END
GO

-- Seed interpretation text for the CBC template (only when still empty)
UPDATE RPT_ReportTemplates
SET Interpretation = N'**Physiologic Basis**
The complete blood count (CBC) is a panel of tests that evaluates the three cellular components of blood: red blood cells, white blood cells and platelets.
**Interpretation**
**Increased in:** Polycythemia, dehydration, chronic hypoxia, smoking.
**Decreased in:** Anemia (iron deficiency, thalassemia, hemolytic), bone marrow failure, blood loss.
- High WBC (leukocytosis): bacterial infection, inflammation, leukemia.
- Low WBC (leukopenia): viral infection, bone marrow suppression.
**Comments**
Results should always be interpreted in the clinical context. A peripheral blood smear examination is recommended when any parameter is significantly abnormal.'
WHERE TemplateName = N'Complete Blood Count (CBC)' AND (Interpretation IS NULL OR Interpretation = N'');
GO

/************************************************************
BILLING: DISCOUNT, REFERRER, TEST-LINK AND RECEIPT BARCODE
Adds the columns used by the reworked New Invoice page and the
money receipt (discount breakdown, referred-by, prepared-by,
test link per line item).
Safe to re-run: every change is guarded by COL_LENGTH.
************************************************************/

-- Invoice header: referrer, discount, preparer (login full name)
IF COL_LENGTH('dbo.BIL_Invoices', 'ReferredBy') IS NULL
BEGIN
    ALTER TABLE dbo.BIL_Invoices ADD ReferredBy NVARCHAR(200) NULL;
END
GO

IF COL_LENGTH('dbo.BIL_Invoices', 'DiscountAmount') IS NULL
BEGIN
    ALTER TABLE dbo.BIL_Invoices ADD DiscountAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_BIL_Invoices_DiscountAmount DEFAULT(0);
END
GO

IF COL_LENGTH('dbo.BIL_Invoices', 'DiscountPercent') IS NULL
BEGIN
    ALTER TABLE dbo.BIL_Invoices ADD DiscountPercent DECIMAL(9,2) NULL;
END
GO

IF COL_LENGTH('dbo.BIL_Invoices', 'DiscountReason') IS NULL
BEGIN
    ALTER TABLE dbo.BIL_Invoices ADD DiscountReason NVARCHAR(200) NULL;
END
GO

IF COL_LENGTH('dbo.BIL_Invoices', 'PreparedBy') IS NULL
BEGIN
    ALTER TABLE dbo.BIL_Invoices ADD PreparedBy NVARCHAR(200) NULL;
END
GO

-- Invoice line: optional link to LAB_Tests + line level discount amount
IF COL_LENGTH('dbo.BIL_InvoiceItems', 'TestId') IS NULL
BEGIN
    ALTER TABLE dbo.BIL_InvoiceItems ADD TestId INT NULL;
END
GO

IF COL_LENGTH('dbo.BIL_InvoiceItems', 'Discount') IS NULL
BEGIN
    ALTER TABLE dbo.BIL_InvoiceItems ADD Discount DECIMAL(18,2) NOT NULL CONSTRAINT DF_BIL_InvoiceItems_Discount DEFAULT(0);
END
GO

-- Lookup an invoice by its invoice number (used when scanning the receipt barcode)
CREATE OR ALTER PROCEDURE [dbo].[GetInvoiceByNo]
    @invoiceNo NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1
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
    WHERE I.InvoiceNo = @invoiceNo AND I.IsActive <> 0
END
GO


/************************************************************
TEST ORDER BILLING: ORDER NO, REFERRER, DISCOUNT AND PARTIAL PAYMENT
Reworks the lab test order like the invoice (discount on lines and
on the order, partial payment with due, referred-by, prepared-by,
custom non-test items) and adds the order payment ledger used by
the order money receipt.
Safe to re-run: columns are guarded by COL_LENGTH and legacy rows
are backfilled only when a column is first added.
************************************************************/

-- Order header: order number, referrer, discount, payment and preparer
IF COL_LENGTH('dbo.LAB_TestOrders', 'OrderNo') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD OrderNo NVARCHAR(50) NULL;
    EXEC sp_executesql N'UPDATE dbo.LAB_TestOrders SET OrderNo = ''ORD-'' + FORMAT(OrderDate, ''yyyyMM'') + ''-'' + RIGHT(''000'' + CAST(Id AS NVARCHAR(10)), 3) WHERE OrderNo IS NULL;';
END
GO

IF COL_LENGTH('dbo.LAB_TestOrders', 'ReferredBy') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD ReferredBy NVARCHAR(200) NULL;
END
GO

IF COL_LENGTH('dbo.LAB_TestOrders', 'DiscountAmount') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD DiscountAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_LAB_TestOrders_DiscountAmount DEFAULT(0);
END
GO

IF COL_LENGTH('dbo.LAB_TestOrders', 'DiscountPercent') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD DiscountPercent DECIMAL(9,2) NULL;
END
GO

IF COL_LENGTH('dbo.LAB_TestOrders', 'DiscountReason') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD DiscountReason NVARCHAR(200) NULL;
END
GO

IF COL_LENGTH('dbo.LAB_TestOrders', 'PaymentMethodLookupId') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD PaymentMethodLookupId INT NULL;
END
GO

IF COL_LENGTH('dbo.LAB_TestOrders', 'PreparedBy') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD PreparedBy NVARCHAR(200) NULL;
END
GO

IF COL_LENGTH('dbo.LAB_TestOrders', 'PaidAmount') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrders ADD PaidAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_LAB_TestOrders_PaidAmount DEFAULT(0);
    ALTER TABLE dbo.LAB_TestOrders ADD DueAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_LAB_TestOrders_DueAmount DEFAULT(0);
    -- Orders created before payment tracking have no ledger: treat them as settled.
    EXEC sp_executesql N'UPDATE dbo.LAB_TestOrders SET PaidAmount = TotalAmount, DueAmount = 0;';
END
GO

-- Order lines: allow custom (non-test) lines and store billed qty / price / discount / total
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'LAB_TestOrderItems' AND COLUMN_NAME = 'TestId' AND IS_NULLABLE = 'NO')
BEGIN
    ALTER TABLE dbo.LAB_TestOrderItems ALTER COLUMN TestId INT NULL;
END
GO

IF COL_LENGTH('dbo.LAB_TestOrderItems', 'Description') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrderItems ADD Description NVARCHAR(300) NULL;
END
GO

IF COL_LENGTH('dbo.LAB_TestOrderItems', 'Quantity') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrderItems ADD Quantity INT NOT NULL CONSTRAINT DF_LAB_TestOrderItems_Quantity DEFAULT(1);
END
GO

IF COL_LENGTH('dbo.LAB_TestOrderItems', 'UnitPrice') IS NULL
BEGIN
    ALTER TABLE dbo.LAB_TestOrderItems ADD UnitPrice DECIMAL(18,2) NOT NULL CONSTRAINT DF_LAB_TestOrderItems_UnitPrice DEFAULT(0);
    ALTER TABLE dbo.LAB_TestOrderItems ADD Discount DECIMAL(18,2) NOT NULL CONSTRAINT DF_LAB_TestOrderItems_Discount DEFAULT(0);
    ALTER TABLE dbo.LAB_TestOrderItems ADD Total DECIMAL(18,2) NOT NULL CONSTRAINT DF_LAB_TestOrderItems_Total DEFAULT(0);
    EXEC sp_executesql N'UPDATE I SET Description = T.TestName, Quantity = 1, UnitPrice = T.Price, Discount = 0, Total = T.Price FROM dbo.LAB_TestOrderItems I INNER JOIN dbo.LAB_Tests T ON T.Id = I.TestId WHERE I.Description IS NULL;';
END
GO

-- Payments recorded against a test order (initial payment on the order page + later collections)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LAB_TestOrderPayments')
BEGIN
    CREATE TABLE dbo.LAB_TestOrderPayments (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LAB_TestOrderPayments PRIMARY KEY,
        OrderId INT NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        PaymentDate DATETIME2 NOT NULL CONSTRAINT DF_LAB_TestOrderPayments_PaymentDate DEFAULT(GETDATE()),
        PaymentMethodLookupId INT NULL,
        Notes NVARCHAR(500) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_LAB_TestOrderPayments_IsActive DEFAULT(1),
        RecordedBy NVARCHAR(100) NULL,
        RecordedOn DATETIME2 NOT NULL CONSTRAINT DF_LAB_TestOrderPayments_RecordedOn DEFAULT(GETDATE())
    );
END
GO

-- Order number sequence (continues after the existing orders)
IF NOT EXISTS (SELECT 1 FROM dbo.AutoGen WHERE GenType = 'TestOrder')
BEGIN
    INSERT INTO dbo.AutoGen (GenType, LastNumber)
    SELECT 'TestOrder', ISNULL(MAX(Id), 0) FROM dbo.LAB_TestOrders;
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTestOrder
Manager: LABTestOrderManager
Page: Pages.LAB.LABTestOrderNew
Description: Generates the next test order number.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetNextOrderNo]
@increment BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nextNum INT;
    IF @increment = 1
    BEGIN
        UPDATE AutoGen WITH (TABLOCKX, HOLDLOCK)
        SET @nextNum = LastNumber + 1, LastNumber = LastNumber + 1
        WHERE GenType = 'TestOrder';
    END
    ELSE
    BEGIN
        -- Preview only: do not consume the number
        SELECT @nextNum = LastNumber + 1 FROM AutoGen WHERE GenType = 'TestOrder';
    END
    SELECT 'ORD-' + FORMAT(GETDATE(), 'yyyyMM') + '-' + RIGHT('000' + CAST(@nextNum AS NVARCHAR), 3) AS OrderNo;
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTestOrder
Manager: LABTestOrderManager
Page: Pages.LAB.LABTestOrderList
Description: Returns all test orders with patient info, payment totals and item count.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllTestOrders]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        O.Id,
        ISNULL(O.OrderNo, '') AS OrderNo,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        O.OrderDate,
        O.TotalAmount,
        O.PaidAmount,
        O.DueAmount,
        ISNULL(PM.Name, '—') AS PaymentMethod,
        S.Name AS Status,
        (SELECT COUNT(*) FROM LAB_TestOrderItems I WHERE I.OrderId = O.Id AND I.IsActive <> 0) AS ItemCount
    FROM LAB_TestOrders O
    INNER JOIN PT_Patients P ON P.Id = O.PatientId
    LEFT JOIN TestStatusLookup S ON S.Id = O.StatusLookupId
    LEFT JOIN PaymentMethodLookup PM ON PM.Id = O.PaymentMethodLookupId
    WHERE O.IsActive <> 0
    ORDER BY O.RecordedOn DESC, O.Id DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTestOrder
Manager: LABTestOrderManager
Page: Pages.LAB.LABTestOrderList
Description: Looks up a test order by its order number (used when scanning the receipt barcode).
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetTestOrderByNo]
@orderNo NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1
        O.Id,
        ISNULL(O.OrderNo, '') AS OrderNo,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        O.OrderDate,
        O.TotalAmount,
        O.PaidAmount,
        O.DueAmount,
        ISNULL(PM.Name, '—') AS PaymentMethod,
        S.Name AS Status,
        (SELECT COUNT(*) FROM LAB_TestOrderItems I WHERE I.OrderId = O.Id AND I.IsActive <> 0) AS ItemCount
    FROM LAB_TestOrders O
    INNER JOIN PT_Patients P ON P.Id = O.PatientId
    LEFT JOIN TestStatusLookup S ON S.Id = O.StatusLookupId
    LEFT JOIN PaymentMethodLookup PM ON PM.Id = O.PaymentMethodLookupId
    WHERE O.OrderNo = @orderNo AND O.IsActive <> 0
END
GO

/************************************************************
Original Script Date: 2026
References
API: ILABTestOrder
Manager: LABTestOrderManager
Page: Pages.LAB.LABTestOrderDetail
Description: Returns all test order items for an order (test lines and custom lines).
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
        I.TestId,
        COALESCE(NULLIF(I.Description, ''), T.TestName, 'Item') AS TestName,
        ISNULL(T.TestCode, '') AS TestCode,
        ISNULL(I.UnitPrice, ISNULL(T.Price, 0)) AS Price,
        ISNULL(T.SampleType, '') AS SampleType,
        I.Quantity,
        I.UnitPrice,
        I.Discount,
        I.Total,
        S.Name AS Status,
        COALESCE(ST.FirstName + ' ', '') + COALESCE(ST.LastName, '') AS TechnicianName
    FROM LAB_TestOrderItems I
    LEFT JOIN LAB_Tests T ON T.Id = I.TestId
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
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetTestOrders_ByPatientId]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        O.Id,
        ISNULL(O.OrderNo, '') AS OrderNo,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        O.OrderDate,
        O.TotalAmount,
        O.PaidAmount,
        O.DueAmount,
        ISNULL(PM.Name, '—') AS PaymentMethod,
        S.Name AS Status,
        (SELECT COUNT(*) FROM LAB_TestOrderItems I WHERE I.OrderId = O.Id AND I.IsActive <> 0) AS ItemCount
    FROM LAB_TestOrders O
    INNER JOIN PT_Patients P ON P.Id = O.PatientId
    LEFT JOIN TestStatusLookup S ON S.Id = O.StatusLookupId
    LEFT JOIN PaymentMethodLookup PM ON PM.Id = O.PaymentMethodLookupId
    WHERE O.IsActive <> 0 AND O.PatientId = @patientId
    ORDER BY O.RecordedOn DESC, O.Id DESC
END
GO

/************************************************************
REPORTS: per-report comments + extra images (ultrasound, X-ray, ...)
Safe to re-run.
************************************************************/
IF COL_LENGTH('dbo.RPT_Reports', 'Interpretation') IS NULL
BEGIN
    ALTER TABLE dbo.RPT_Reports ADD Interpretation NVARCHAR(MAX) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RPT_ReportImages')
CREATE TABLE RPT_ReportImages (
    Id           INT PRIMARY KEY IDENTITY,
    ReportId     INT            NOT NULL REFERENCES RPT_Reports(Id),
    FileName     NVARCHAR(300)  NOT NULL,
    OriginalName NVARCHAR(260)  NOT NULL DEFAULT '',
    Caption      NVARCHAR(300)  NULL,
    SortOrder    INT            NOT NULL DEFAULT 0,
    IsActive     BIT            NOT NULL DEFAULT 1,
    RecordedBy   NVARCHAR(100)  NOT NULL DEFAULT '',
    RecordedOn   DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
    ImageData    VARBINARY(MAX) NULL,
    ContentType  NVARCHAR(100)  NULL
);
GO

-- Image bytes are stored in the database (upgrading tables created before ImageData existed)
IF COL_LENGTH('dbo.RPT_ReportImages', 'ImageData') IS NULL
BEGIN
    ALTER TABLE dbo.RPT_ReportImages ADD ImageData VARBINARY(MAX) NULL;
END
GO
IF COL_LENGTH('dbo.RPT_ReportImages', 'ContentType') IS NULL
BEGIN
    ALTER TABLE dbo.RPT_ReportImages ADD ContentType NVARCHAR(100) NULL;
END
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

-- ============================================================
-- APPOINTMENT SCHEDULING: settings, doctor schedules, off days,
-- slot booking (no double booking), walk-in + fee/discount
-- Safe to re-run.
-- ============================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'APT_Settings')
CREATE TABLE APT_Settings (
    Id                  INT PRIMARY KEY,
    AppointmentFee      DECIMAL(18,2) NOT NULL DEFAULT 500,
    SlotMinutes         INT           NOT NULL DEFAULT 15,
    StartTime           TIME          NOT NULL DEFAULT '09:00',
    EndTime             TIME          NOT NULL DEFAULT '17:00',
    AllowDiscount       BIT           NOT NULL DEFAULT 1,
    MaxDiscountPercent  DECIMAL(9,2)  NOT NULL DEFAULT 0,
    AllowWalkIn         BIT           NOT NULL DEFAULT 1,
    UpdatedBy           NVARCHAR(100) NULL,
    UpdatedOn           DATETIME      NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM APT_Settings WHERE Id = 1)
INSERT INTO APT_Settings (Id, AppointmentFee, SlotMinutes, StartTime, EndTime, AllowDiscount, MaxDiscountPercent, AllowWalkIn)
VALUES (1, 500, 15, '09:00', '17:00', 1, 0, 1);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'APT_DoctorSchedules')
CREATE TABLE APT_DoctorSchedules (
    Id             INT PRIMARY KEY IDENTITY,
    DoctorId       INT           NOT NULL UNIQUE REFERENCES Doctors(Id),
    Fee            DECIMAL(18,2) NULL,
    SlotMinutes    INT           NULL,
    StartTime      TIME          NULL,
    EndTime        TIME          NULL,
    WeeklyOffDays  NVARCHAR(20)  NOT NULL DEFAULT '',
    IsActive       BIT           NOT NULL DEFAULT 1,
    RecordedBy     NVARCHAR(100) NULL,
    RecordedOn     DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- one schedule row per doctor (fee defaults to the doctor's consultation fee)
INSERT INTO APT_DoctorSchedules (DoctorId, Fee, RecordedBy)
SELECT D.Id, D.ConsultationFee, 'system'
FROM Doctors D
WHERE NOT EXISTS (SELECT 1 FROM APT_DoctorSchedules S WHERE S.DoctorId = D.Id);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'APT_DoctorLeaves')
CREATE TABLE APT_DoctorLeaves (
    Id          INT PRIMARY KEY IDENTITY,
    DoctorId    INT           NOT NULL REFERENCES Doctors(Id),
    LeaveDate   DATE          NOT NULL,
    Reason      NVARCHAR(200) NULL,
    IsActive    BIT           NOT NULL DEFAULT 1,
    RecordedBy  NVARCHAR(100) NULL,
    RecordedOn  DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_APT_DoctorLeaves UNIQUE (DoctorId, LeaveDate)
);
GO

-- Appointment booking columns (slot / walk-in / fee / discount)
IF COL_LENGTH('dbo.APT_Appointments', 'IsWalkIn') IS NULL
    ALTER TABLE dbo.APT_Appointments ADD IsWalkIn BIT NOT NULL DEFAULT 0;
GO
IF COL_LENGTH('dbo.APT_Appointments', 'Fee') IS NULL
    ALTER TABLE dbo.APT_Appointments ADD Fee DECIMAL(18,2) NOT NULL DEFAULT 0;
GO
IF COL_LENGTH('dbo.APT_Appointments', 'DiscountPercent') IS NULL
    ALTER TABLE dbo.APT_Appointments ADD DiscountPercent DECIMAL(9,2) NULL;
GO
IF COL_LENGTH('dbo.APT_Appointments', 'DiscountAmount') IS NULL
    ALTER TABLE dbo.APT_Appointments ADD DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0;
GO
IF COL_LENGTH('dbo.APT_Appointments', 'DiscountReason') IS NULL
    ALTER TABLE dbo.APT_Appointments ADD DiscountReason NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.APT_Appointments', 'PayableAmount') IS NULL
    ALTER TABLE dbo.APT_Appointments ADD PayableAmount DECIMAL(18,2) NOT NULL DEFAULT 0;
GO

-- backfill legacy rows from the doctor's fee (or the global default fee)
UPDATE A SET Fee = COALESCE(NULLIF(S.Fee, 0), NULLIF(D.ConsultationFee, 0), ST.AppointmentFee, 500),
             PayableAmount = COALESCE(NULLIF(S.Fee, 0), NULLIF(D.ConsultationFee, 0), ST.AppointmentFee, 500)
FROM APT_Appointments A
INNER JOIN Doctors D ON D.Id = A.DoctorId
LEFT JOIN APT_DoctorSchedules S ON S.DoctorId = A.DoctorId
LEFT JOIN APT_Settings ST ON ST.Id = 1
WHERE A.Fee = 0 AND A.PayableAmount = 0 AND A.DiscountAmount = 0;
GO

-- one active slot booking per doctor/date/time; walk-in (no slot) appointments are exempt
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_APT_Appointments_Slot' AND object_id = OBJECT_ID('dbo.APT_Appointments'))
CREATE UNIQUE INDEX UX_APT_Appointments_Slot ON dbo.APT_Appointments (DoctorId, AppointmentDate, AppointmentTime)
WHERE IsActive = 1 AND IsWalkIn = 0;
GO

-- link a login user to a doctor (doctor logins only see their own appointments)
IF COL_LENGTH('dbo.SEC_Users', 'DoctorId') IS NULL
    ALTER TABLE dbo.SEC_Users ADD DoctorId INT NULL REFERENCES Doctors(Id);
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTAppointment
Manager: APTAppointmentManager
Page: Pages.APT.APTAppointmentList / Pages.Index
Description: Returns all active appointments with patient/doctor names, slot type and fee details.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAllAppointments]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        A.DoctorId,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.IsWalkIn,
        A.Fee,
        A.DiscountAmount,
        A.PayableAmount,
        A.RecordedOn,
        (SELECT TOP 1 PR.Id FROM APT_Prescriptions PR WHERE PR.AppointmentId = A.Id AND PR.IsActive <> 0 ORDER BY PR.Id DESC) AS PrescriptionId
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
Page: Pages.APT.APTAppointmentList (doctor login)
Description: Returns the active appointments of one doctor only.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAppointments_ByDoctorId]
@doctorId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        A.DoctorId,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.IsWalkIn,
        A.Fee,
        A.DiscountAmount,
        A.PayableAmount,
        A.RecordedOn,
        (SELECT TOP 1 PR.Id FROM APT_Prescriptions PR WHERE PR.AppointmentId = A.Id AND PR.IsActive <> 0 ORDER BY PR.Id DESC) AS PrescriptionId
    FROM APT_Appointments A
    INNER JOIN PT_Patients P ON P.Id = A.PatientId
    INNER JOIN Doctors D ON D.Id = A.DoctorId
    LEFT JOIN AppointmentStatusLookup S ON S.Id = A.StatusLookupId
    WHERE A.IsActive <> 0 AND A.DoctorId = @doctorId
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
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAppointments_ByPatientId]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        A.DoctorId,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.IsWalkIn,
        A.Fee,
        A.DiscountAmount,
        A.PayableAmount,
        A.RecordedOn,
        (SELECT TOP 1 PR.Id FROM APT_Prescriptions PR WHERE PR.AppointmentId = A.Id AND PR.IsActive <> 0 ORDER BY PR.Id DESC) AS PrescriptionId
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
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetAppointments_ByDate]
@date DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.Id,
        A.DoctorId,
        P.PatientCode,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.IsWalkIn,
        A.Fee,
        A.DiscountAmount,
        A.PayableAmount,
        A.RecordedOn,
        (SELECT TOP 1 PR.Id FROM APT_Prescriptions PR WHERE PR.AppointmentId = A.Id AND PR.IsActive <> 0 ORDER BY PR.Id DESC) AS PrescriptionId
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
Page: Pages.APT.APTAppointmentDetail / APTAppointmentSlip
Description: Returns full detail of a single appointment (slot/walk-in, fee, discount, patient phone).
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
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
        P.Phone AS PatientPhone,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        D.Specialization AS DoctorSpecialization,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        S.Name AS Status,
        A.StatusLookupId,
        A.Notes,
        A.IsWalkIn,
        A.Fee,
        A.DiscountPercent,
        A.DiscountAmount,
        A.DiscountReason,
        A.PayableAmount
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
Description: Returns full prescription detail with patient and doctor info (incl. DoctorId for access checks).
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetPrescriptionDetail_ById]
@prescriptionId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        PR.Id,
        PR.AppointmentId,
        A.DoctorId,
        COALESCE(P.FirstName + ' ', '') + COALESCE(P.LastName, '') AS PatientName,
        P.PatientCode,
        DATEDIFF(YEAR, P.DateOfBirth, GETDATE()) AS PatientAge,
        G.Name AS Gender,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        D.Specialization AS DoctorSpecialization,
        D.Degree AS DoctorDegree,
        D.Designation AS DoctorDesignation,
        D.CurrentWorkplace AS DoctorWorkplace,
        D.BMDCRegNo AS DoctorBMDCRegNo,
        A.AppointmentDate,
        PR.ChiefComplaint,
        PR.Temperature,
        PR.BloodPressure,
        PR.Pulse,
        PR.Diagnosis,
        PR.Advice,
        PR.FollowUpDate,
        PR.FollowUpNote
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
Page: Pages.PT.PTPatientProfile (Prescriptions tab)
Description: Returns all active prescriptions written for a patient, newest first.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetPrescriptions_ByPatientId]
@patientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        PR.Id,
        PR.AppointmentId,
        A.AppointmentDate,
        CONVERT(NVARCHAR(5), A.AppointmentTime, 108) AS AppointmentTime,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS DoctorName,
        D.Specialization AS DoctorSpecialization,
        ISNULL(PR.ChiefComplaint, '') AS ChiefComplaint,
        ISNULL(PR.Diagnosis, '') AS Diagnosis,
        PR.FollowUpDate,
        PR.RecordedOn,
        PR.RecordedBy
    FROM APT_Prescriptions PR
    INNER JOIN APT_Appointments A ON A.Id = PR.AppointmentId
    INNER JOIN Doctors D ON D.Id = A.DoctorId
    WHERE PR.IsActive <> 0 AND A.IsActive <> 0 AND A.PatientId = @patientId
    ORDER BY PR.RecordedOn DESC, PR.Id DESC
END
GO

/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.PT.PTDoctorList, Pages.PT.PTDoctorEdit, Pages.HR.HRStaffRegister
Description: Doctor profile fields (degree, current workplace) + HR staff -> doctor link.
             Also re-creates GetAllDoctors with the new columns and adds GetAllDoctors_Admin.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
IF COL_LENGTH('dbo.Doctors', 'Degree') IS NULL
    ALTER TABLE dbo.Doctors ADD Degree NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.Doctors', 'CurrentWorkplace') IS NULL
    ALTER TABLE dbo.Doctors ADD CurrentWorkplace NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.HR_Staff', 'DoctorId') IS NULL
    ALTER TABLE dbo.HR_Staff ADD DoctorId INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_HR_Staff_Doctor')
    ALTER TABLE dbo.HR_Staff ADD CONSTRAINT FK_HR_Staff_Doctor FOREIGN KEY (DoctorId) REFERENCES dbo.Doctors(Id);
GO

-- Example profile values for the seeded demo doctors (only when empty)
UPDATE dbo.Doctors SET Degree = N'MBBS, FCPS (Medicine)', CurrentWorkplace = N'Dhaka Medical College Hospital'
WHERE Id = 1 AND Degree IS NULL;
UPDATE dbo.Doctors SET Degree = N'MBBS, FCPS (Gynaecology)', CurrentWorkplace = N'Dhaka Medical College Hospital'
WHERE Id = 3 AND Degree IS NULL;
GO

CREATE OR ALTER PROCEDURE [dbo].[GetAllDoctors]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        D.Id,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS FullName,
        D.FirstName,
        D.LastName,
        D.Degree,
        D.Specialization,
        D.CurrentWorkplace,
        D.Phone,
        D.Email,
        D.ConsultationFee,
        D.IsActive,
        D.RecordedOn
    FROM Doctors D
    WHERE D.IsActive <> 0
    ORDER BY D.FirstName, D.LastName
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GetAllDoctors_Admin]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        D.Id,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS FullName,
        D.FirstName,
        D.LastName,
        D.Degree,
        D.Specialization,
        D.CurrentWorkplace,
        D.Phone,
        D.Email,
        D.ConsultationFee,
        D.IsActive,
        D.RecordedOn
    FROM Doctors D
    ORDER BY D.FirstName, D.LastName
END
GO

/************************************************************
Original Script Date: 2026
References
API: IHRStaff, IPTPatient
Manager: HRStaffManager, PTPatientManager
Page: Pages.HR.HRStaffRegister, Pages.HR.HRStaffEdit, Pages.HR.HRStaffList,
      Pages.PT.PTDoctorList, Pages.PT.PTDoctorEdit
Description: Adds doctor career/credential fields (Designation, BMDCRegNo) on
             Doctors and HR_Staff (plus Degree, Specialization, CurrentWorkplace
             on HR_Staff so doctors can be registered directly from HR staff
             even without linking a Doctors master row).
             Updates GetAllDoctors, GetAllDoctors_Admin and GetAllStaff.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
IF COL_LENGTH('dbo.Doctors', 'Designation') IS NULL
    ALTER TABLE dbo.Doctors ADD Designation NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.Doctors', 'BMDCRegNo') IS NULL
    ALTER TABLE dbo.Doctors ADD BMDCRegNo NVARCHAR(50) NULL;
GO

IF COL_LENGTH('dbo.HR_Staff', 'Degree') IS NULL
    ALTER TABLE dbo.HR_Staff ADD Degree NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.HR_Staff', 'Designation') IS NULL
    ALTER TABLE dbo.HR_Staff ADD Designation NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.HR_Staff', 'Specialization') IS NULL
    ALTER TABLE dbo.HR_Staff ADD Specialization NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.HR_Staff', 'CurrentWorkplace') IS NULL
    ALTER TABLE dbo.HR_Staff ADD CurrentWorkplace NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.HR_Staff', 'BMDCRegNo') IS NULL
    ALTER TABLE dbo.HR_Staff ADD BMDCRegNo NVARCHAR(50) NULL;
GO

CREATE OR ALTER PROCEDURE [dbo].[GetAllDoctors]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        D.Id,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS FullName,
        D.FirstName,
        D.LastName,
        D.Degree,
        D.Specialization,
        D.CurrentWorkplace,
        D.Designation,
        D.BMDCRegNo,
        D.Phone,
        D.Email,
        D.ConsultationFee,
        D.IsActive,
        D.RecordedOn
    FROM Doctors D
    WHERE D.IsActive <> 0
    ORDER BY D.FirstName, D.LastName
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GetAllDoctors_Admin]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        D.Id,
        COALESCE(D.FirstName + ' ', '') + COALESCE(D.LastName, '') AS FullName,
        D.FirstName,
        D.LastName,
        D.Degree,
        D.Specialization,
        D.CurrentWorkplace,
        D.Designation,
        D.BMDCRegNo,
        D.Phone,
        D.Email,
        D.ConsultationFee,
        D.IsActive,
        D.RecordedOn
    FROM Doctors D
    ORDER BY D.FirstName, D.LastName
END
GO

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
        S.BasicSalary,
        COALESCE(NULLIF(S.Degree, N''), D.Degree) AS Degree,
        COALESCE(NULLIF(S.Designation, N''), D.Designation) AS Designation,
        COALESCE(NULLIF(S.Specialization, N''), D.Specialization) AS Specialization,
        COALESCE(NULLIF(S.CurrentWorkplace, N''), D.CurrentWorkplace) AS CurrentWorkplace,
        COALESCE(NULLIF(S.BMDCRegNo, N''), D.BMDCRegNo) AS BMDCRegNo
    FROM HR_Staff S
    LEFT JOIN StaffRoleLookup R ON R.Id = S.RoleLookupId
    LEFT JOIN Doctors D ON D.Id = S.DoctorId
    WHERE S.IsActive <> 0
    ORDER BY S.FirstName, S.LastName
END
GO

/************************************************************
Original Script Date: 2026
References
API: IHRStaff, ISecurity
Manager: HRStaffManager, SecurityManager
Page: Pages.HR.HRStaffList, Pages.HR.HRStaffRegister, Pages.HR.HRStaffEdit,
      Pages.HR.MyProfile, Pages.Security.UserList, Pages.Security.UserEdit
Description: Adds 1-to-1 HR_Staff.UserId -> SEC_Users(Id) link so every
             non-Admin user is a staff member and every staff member has a
             login account. Syncs StaffRoleLookup with SEC_Roles and updates
             GetAllStaff and GetAllUsers.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
IF COL_LENGTH('dbo.HR_Staff', 'UserId') IS NULL
    ALTER TABLE dbo.HR_Staff ADD UserId INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_HR_Staff_User')
    ALTER TABLE dbo.HR_Staff
    ADD CONSTRAINT FK_HR_Staff_User FOREIGN KEY (UserId) REFERENCES dbo.SEC_Users(Id) ON DELETE SET NULL;
GO

SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_HR_Staff_UserId' AND object_id = OBJECT_ID('dbo.HR_Staff'))
    CREATE UNIQUE INDEX UX_HR_Staff_UserId ON dbo.HR_Staff(UserId) WHERE UserId IS NOT NULL;
GO

INSERT INTO dbo.StaffRoleLookup (Name)
SELECT R.RoleName
FROM dbo.SEC_Roles R
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.StaffRoleLookup S
    WHERE LOWER(LTRIM(RTRIM(S.Name))) = LOWER(LTRIM(RTRIM(R.RoleName)))
);
GO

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
        S.BasicSalary,
        COALESCE(NULLIF(S.Degree, N''), D.Degree) AS Degree,
        COALESCE(NULLIF(S.Designation, N''), D.Designation) AS Designation,
        COALESCE(NULLIF(S.Specialization, N''), D.Specialization) AS Specialization,
        COALESCE(NULLIF(S.CurrentWorkplace, N''), D.CurrentWorkplace) AS CurrentWorkplace,
        COALESCE(NULLIF(S.BMDCRegNo, N''), D.BMDCRegNo) AS BMDCRegNo,
        S.UserId,
        U.UserName
    FROM HR_Staff S
    LEFT JOIN StaffRoleLookup R ON R.Id = S.RoleLookupId
    LEFT JOIN Doctors D ON D.Id = S.DoctorId
    LEFT JOIN SEC_Users U ON U.Id = S.UserId
    WHERE S.IsActive <> 0
    ORDER BY S.FirstName, S.LastName
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GetAllUsers]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        U.Id,
        U.UserName,
        ISNULL(U.FullName, '') AS FullName,
        U.RoleId,
        ISNULL(R.RoleName, '') AS RoleName,
        U.IsActive,
        U.LastLoginOn,
        S.Id AS StaffId
    FROM SEC_Users U
    LEFT JOIN SEC_Roles R ON R.Id = U.RoleId
    LEFT JOIN HR_Staff S ON S.UserId = U.Id
    ORDER BY U.UserName;
END
GO

/************************************************************
Original Script Date: 2026
References
API: IAPTPrescription
Manager: APTPrescriptionManager
Page: Pages.APT.APTConsultation, Pages.APT.APTPrescriptionView
Description: Adds vitals (Temperature, BloodPressure, Pulse) and FollowUpNote
             columns to APT_Prescriptions for smart prescription print format.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
IF COL_LENGTH('dbo.APT_Prescriptions', 'Temperature') IS NULL
    ALTER TABLE dbo.APT_Prescriptions ADD Temperature NVARCHAR(50) NULL;
GO
IF COL_LENGTH('dbo.APT_Prescriptions', 'BloodPressure') IS NULL
    ALTER TABLE dbo.APT_Prescriptions ADD BloodPressure NVARCHAR(50) NULL;
GO
IF COL_LENGTH('dbo.APT_Prescriptions', 'Pulse') IS NULL
    ALTER TABLE dbo.APT_Prescriptions ADD Pulse NVARCHAR(50) NULL;
GO
IF COL_LENGTH('dbo.APT_Prescriptions', 'FollowUpNote') IS NULL
    ALTER TABLE dbo.APT_Prescriptions ADD FollowUpNote NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.APT_PrescriptionItems', 'IntervalDays') IS NULL
    ALTER TABLE dbo.APT_PrescriptionItems ADD IntervalDays INT NULL;
GO

/************************************************************
Original Script Date: 2026
References
API: ILookupService
Manager: LookupManager
Page: Patient, Billing, Lab, Finance & Consultation dropdowns
Description: Adds BloodGroupLookup and PrescriptionFrequencyLookup tables
             so all business dropdowns load from the database.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'BloodGroupLookup')
BEGIN
    CREATE TABLE dbo.BloodGroupLookup (
        Id        INT PRIMARY KEY IDENTITY,
        Name      NVARCHAR(10) NOT NULL,
        SortOrder INT NOT NULL DEFAULT 0,
        IsActive  BIT NOT NULL DEFAULT 1
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.BloodGroupLookup)
BEGIN
    INSERT INTO dbo.BloodGroupLookup (Name, SortOrder, IsActive) VALUES
        (N'A+',  1, 1),
        (N'A-',  2, 1),
        (N'B+',  3, 1),
        (N'B-',  4, 1),
        (N'AB+', 5, 1),
        (N'AB-', 6, 1),
        (N'O+',  7, 1),
        (N'O-',  8, 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PrescriptionFrequencyLookup')
BEGIN
    CREATE TABLE dbo.PrescriptionFrequencyLookup (
        Id        INT PRIMARY KEY IDENTITY,
        Code      NVARCHAR(50)  NOT NULL,
        Label     NVARCHAR(100) NULL,
        SortOrder INT NOT NULL DEFAULT 0,
        IsActive  BIT NOT NULL DEFAULT 1
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PrescriptionFrequencyLookup)
BEGIN
    INSERT INTO dbo.PrescriptionFrequencyLookup (Code, Label, SortOrder, IsActive) VALUES
        (N'1-0-0',     N'Once morning',          1, 1),
        (N'0-1-0',     N'Once afternoon',        2, 1),
        (N'0-0-1',     N'Once night',            3, 1),
        (N'1-1-0',     N'Morning & afternoon',   4, 1),
        (N'1-0-1',     N'Morning & night',       5, 1),
        (N'0-1-1',     N'Afternoon & night',     6, 1),
        (N'1-1-1',     N'3 times daily',         7, 1),
        (N'1-1-1-1',   N'4 times daily',         8, 1),
        (N'As needed', N'',                      9, 1),
        (N'Stat',      N'Single dose now',      10, 1);
END
GO

/************************************************************
Original Script Date: 2026
References
API: IDashboard
Manager: DashboardManager
Page: Pages.Index, Pages.Security.ManageUserWidgets
Description: User-wise dashboard widgets table (DSB_Widgets) mirroring
             the WidgetComponents enum for ViewComponent rendering.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'DSB_Widgets')
BEGIN
    CREATE TABLE dbo.DSB_Widgets (
        Id                INT PRIMARY KEY IDENTITY,
        UserId            INT NOT NULL REFERENCES dbo.SEC_Users(Id) ON DELETE CASCADE,
        WidgetComponentId INT NOT NULL,
        WidgetType        INT NOT NULL DEFAULT 0,
        WidgetOrder       INT NOT NULL DEFAULT 1,
        IsMyStuff         BIT NOT NULL DEFAULT 0
    );
END
GO

SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DSB_Widgets_UserComponent' AND object_id = OBJECT_ID('dbo.DSB_Widgets'))
    CREATE UNIQUE INDEX UX_DSB_Widgets_UserComponent ON dbo.DSB_Widgets (UserId, WidgetComponentId);
GO

/************************************************************
Original Script Date: 2026
References
API: ISecurity
Manager: SecurityManager
Page: Pages.Security.ManageUserPermissions, Pages.Security.UserList
Description: User-wise module permissions table (SEC_UserPermissions)
             and HasCustomPermissions flag on SEC_Users. Users inherit
             their role's permissions when HasCustomPermissions = 0,
             or use the intersection of SEC_UserPermissions and
             SEC_RolePermissions when HasCustomPermissions = 1.
Change History:
Date of Check-in: 25-Dec-26    Developer: <developer name>
*************************************************************/
IF COL_LENGTH('dbo.SEC_Users', 'HasCustomPermissions') IS NULL
BEGIN
    ALTER TABLE dbo.SEC_Users
        ADD HasCustomPermissions BIT NOT NULL
            CONSTRAINT DF_SEC_Users_HasCustomPermissions DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SEC_UserPermissions')
BEGIN
    CREATE TABLE dbo.SEC_UserPermissions (
        Id        INT PRIMARY KEY IDENTITY,
        UserId    INT NOT NULL REFERENCES dbo.SEC_Users(Id) ON DELETE CASCADE,
        ModuleKey NVARCHAR(100) NOT NULL
    );
END
GO

SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_SEC_UserPermissions_UserModule' AND object_id = OBJECT_ID('dbo.SEC_UserPermissions'))
    CREATE UNIQUE INDEX UX_SEC_UserPermissions_UserModule ON dbo.SEC_UserPermissions (UserId, ModuleKey);
GO

CREATE OR ALTER PROCEDURE [dbo].[GetAllUsers]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        U.Id,
        U.UserName,
        ISNULL(U.FullName, '') AS FullName,
        U.RoleId,
        ISNULL(R.RoleName, '') AS RoleName,
        U.IsActive,
        U.LastLoginOn,
        S.Id AS StaffId,
        ISNULL(U.HasCustomPermissions, 0) AS HasCustomPermissions,
        (SELECT COUNT(*) FROM dbo.SEC_RolePermissions RP WHERE RP.RoleId = U.RoleId) AS RolePermissionCount,
        CASE
            WHEN ISNULL(U.HasCustomPermissions, 0) = 1 THEN
                (SELECT COUNT(*)
                 FROM dbo.SEC_UserPermissions UP
                 INNER JOIN dbo.SEC_RolePermissions RP
                     ON RP.RoleId = U.RoleId AND RP.ModuleKey = UP.ModuleKey
                 WHERE UP.UserId = U.Id)
            ELSE
                (SELECT COUNT(*) FROM dbo.SEC_RolePermissions RP WHERE RP.RoleId = U.RoleId)
        END AS PermissionCount
    FROM dbo.SEC_Users U
    LEFT JOIN dbo.SEC_Roles R ON R.Id = U.RoleId
    LEFT JOIN dbo.HR_Staff S ON S.UserId = U.Id
    ORDER BY U.UserName;
END
GO
