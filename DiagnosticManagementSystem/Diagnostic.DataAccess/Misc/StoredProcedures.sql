----------------------------------------------------------------------------------------------
-- DiagnosticCenterBD — Stored Procedures (Latest Versions Only)
-- Execution Order: 1. TableCreate.sql  ->  2. LookupData.sql  ->  3. StoredProcedures.sql
-- Contains 40 unique stored procedures (stale duplicate definitions removed).
-- Safe to re-run (uses CREATE OR ALTER PROCEDURE).
----------------------------------------------------------------------------------------------

USE DiagnosticCenterBD;
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================
-- PATIENT (PT)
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
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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

-- ============================================================
-- DOCTORS (PT)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.APT.APTAppointmentNew, Pages.PT.PTDoctorList
Description: Returns all active doctors including degree, designation, workplace and BMDCRegNo.
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
*************************************************************/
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

/************************************************************
Original Script Date: 2026
References
API: IPTPatient
Manager: PTPatientManager
Page: Pages.PT.PTDoctorList, Pages.PT.PTDoctorEdit
Description: Returns all doctors (active and inactive) for admin management.
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
*************************************************************/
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

-- ============================================================
-- APPOINTMENTS (APT)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: IAPTAppointment
Manager: APTAppointmentManager
Page: Pages.APT.APTAppointmentList / Pages.Index
Description: Returns all active appointments with patient/doctor names, slot type and fee details.
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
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
Date of Check-in: 25-Dec-26    Developer: AI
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
Date of Check-in: 25-Dec-26    Developer: AI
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
Date of Check-in: 25-Dec-26    Developer: AI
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
Date of Check-in: 25-Dec-26    Developer: AI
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

-- ============================================================
-- PRESCRIPTIONS (APT)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: IAPTPrescription
Manager: APTPrescriptionManager
Page: Pages.APT.APTConsultation
Description: Returns full prescription detail with patient and doctor info (incl. DoctorId for access checks).
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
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
Page: Pages.APT.APTConsultation
Description: Returns all medicine items for a prescription.
Change History:
Date of Check-in: 29-Nov-26    Developer: AI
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
API: IAPTPrescription
Manager: APTPrescriptionManager
Page: Pages.PT.PTPatientProfile (Prescriptions tab)
Description: Returns all active prescriptions written for a patient, newest first.
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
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

-- ============================================================
-- LABORATORY (LAB)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: ILABTest
Manager: LABTestManager
Page: Pages.LAB.LABTestCatalog
Description: Returns all active tests with category name.
Change History:
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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
Page: Pages.LAB.LABTestOrderNew
Description: Generates the next test order number.
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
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
Date of Check-in: 25-Dec-26    Developer: AI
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
Date of Check-in: 25-Dec-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 25-Dec-26    Developer: AI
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

-- ============================================================
-- REPORTS (RPT)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: IRPTReport
Manager: RPTReportManager
Page: Pages.RPT.RPTReportList
Description: Returns all reports with patient and test info.
Change History:
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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

-- ============================================================
-- BILLING (BIL)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: IBILInvoice
Manager: BILInvoiceManager
Page: Pages.BIL.BILInvoiceList
Description: Returns all invoices with patient info and payment status.
Change History:
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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

-- ============================================================
-- HR & SALARY (HR)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: IHRStaff
Manager: HRStaffManager
Page: Pages.HR.HRStaffList, Pages.HR.HRStaffEdit, Pages.HR.MyProfile
Description: Returns all active staff members with role, doctor credentials and login username.
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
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

/************************************************************
Original Script Date: 2026
References
API: IHRSalary
Manager: HRSalaryManager
Page: Pages.HR.HRSalaryList
Description: Returns salary records for a specific staff member.
Change History:
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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

-- ============================================================
-- FINANCE (FIN)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: IFINExpense
Manager: FINExpenseManager
Page: Pages.FIN.FINExpenseList
Description: Returns all expenses with category name.
Change History:
Date of Check-in: 29-Nov-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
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
Original Script Date: 26-Dec-26
References
API: IFINExpense
Manager: FINExpenseManager
Page: Pages.FIN.FINDashboard
Description: Returns expenses between two dates (inclusive) for the finance dashboard range filter.
Change History:
Date of Check-in: 26-Dec-26    Developer: AI
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetExpenses_ByRange]
@fromDate DATE,
@toDate DATE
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
    WHERE E.IsActive <> 0 AND CAST(E.ExpenseDate AS DATE) BETWEEN @fromDate AND @toDate
    ORDER BY E.ExpenseDate DESC, E.Id DESC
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
Date of Check-in: 29-Nov-26    Developer: AI
Date of Check-in: 23-Dec-26    Developer: AI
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
Date of Check-in: 29-Nov-26    Developer: AI
Date of Check-in: 23-Dec-26    Developer: AI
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

/************************************************************
Original Script Date: 26-Dec-26
References
API: IFINTransaction
Manager: FINTransactionManager
Page: Pages.FIN.FINDashboard
Description: Returns income (payments received), expense and net total for an inclusive date range.
Change History:
Date of Check-in: 26-Dec-26    Developer: AI
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetFINRangeSummary]
@fromDate DATE,
@toDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @income DECIMAL(18,2), @expense DECIMAL(18,2);
    SELECT @income = ISNULL(SUM(Amount), 0) FROM BIL_Payments WHERE IsActive <> 0 AND CAST(PaymentDate AS DATE) BETWEEN @fromDate AND @toDate;
    SELECT @expense = ISNULL(SUM(Amount), 0) FROM FIN_Expenses WHERE IsActive <> 0 AND CAST(ExpenseDate AS DATE) BETWEEN @fromDate AND @toDate;
    SELECT
        @fromDate AS FromDate,
        @toDate AS ToDate,
        @income AS TotalIncome,
        @expense AS TotalExpense,
        @income - @expense AS NetAmount,
        (SELECT COUNT(*) FROM APT_Appointments A WHERE A.IsActive <> 0 AND CAST(A.AppointmentDate AS DATE) BETWEEN @fromDate AND @toDate) AS TotalAppointments,
        (SELECT COUNT(*) FROM LAB_TestOrders O WHERE O.IsActive <> 0 AND CAST(O.OrderDate AS DATE) BETWEEN @fromDate AND @toDate) AS TotalTests
END
GO

/************************************************************
Original Script Date: 26-Dec-26
References
API: IFINTransaction
Manager: FINTransactionManager
Page: Pages.FIN.FINDashboard
Description: Returns day-wise income, expense and net totals for the days in an inclusive date range that have transactions.
Change History:
Date of Check-in: 26-Dec-26    Developer: AI
*************************************************************/
CREATE OR ALTER PROCEDURE [dbo].[GetFINDailySummaries]
@fromDate DATE,
@toDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    ;WITH Dates AS (
        SELECT @fromDate AS [Date]
        UNION ALL
        SELECT DATEADD(DAY, 1, [Date]) FROM Dates WHERE [Date] < @toDate
    ),
    P AS (
        SELECT CAST(PaymentDate AS DATE) AS [Date], SUM(Amount) AS Amount
        FROM BIL_Payments
        WHERE IsActive <> 0 AND CAST(PaymentDate AS DATE) BETWEEN @fromDate AND @toDate
        GROUP BY CAST(PaymentDate AS DATE)
    ),
    E AS (
        SELECT CAST(ExpenseDate AS DATE) AS [Date], SUM(Amount) AS Amount
        FROM FIN_Expenses
        WHERE IsActive <> 0 AND CAST(ExpenseDate AS DATE) BETWEEN @fromDate AND @toDate
        GROUP BY CAST(ExpenseDate AS DATE)
    )
    SELECT
        D.[Date],
        ISNULL(P.Amount, 0) AS TotalIncome,
        ISNULL(E.Amount, 0) AS TotalExpense,
        ISNULL(P.Amount, 0) - ISNULL(E.Amount, 0) AS NetAmount,
        (SELECT COUNT(*) FROM APT_Appointments A WHERE A.IsActive <> 0 AND CAST(A.AppointmentDate AS DATE) = D.[Date]) AS TotalAppointments,
        (SELECT COUNT(*) FROM LAB_TestOrders O WHERE O.IsActive <> 0 AND CAST(O.OrderDate AS DATE) = D.[Date]) AS TotalTests
    FROM Dates D
    LEFT JOIN P ON P.[Date] = D.[Date]
    LEFT JOIN E ON E.[Date] = D.[Date]
    WHERE ISNULL(P.Amount, 0) <> 0 OR ISNULL(E.Amount, 0) <> 0
    ORDER BY D.[Date]
    OPTION (MAXRECURSION 0)
END
GO

-- ============================================================
-- SECURITY (SEC)
-- ============================================================
/************************************************************
Original Script Date: 2026
References
API: ISecurity
Manager: SecurityManager
Page: Pages.Security.UserList, Pages.Security.ManageUserPermissions
Description: Returns all users with role, staff link, custom permission flag and permission counts.
Change History:
Date of Check-in: 25-Dec-26    Developer: AI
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

/************************************************************
Original Script Date: 2026
References
API: ISecurity
Manager: SecurityManager
Page: Pages.Security.RoleList
Description: Returns all roles with user and permission counts for the role management grid.
Change History:
Date of Check-in: 23-Dec-26    Developer: AI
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
