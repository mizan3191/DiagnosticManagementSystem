----------------------------------------------------------------------------------------------
-- DiagnosticCenterBD — Lookup Values & Default / Seed Data
-- Execution Order: 1. TableCreate.sql  ->  2. LookupData.sql  ->  3. StoredProcedures.sql
-- Safe to re-run: every insert is guarded so duplicate rows are not created.
----------------------------------------------------------------------------------------------

USE DiagnosticCenterBD;
GO

-- ============================================================
-- 1. LOOKUP TABLES
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.GenderLookup)
    INSERT INTO dbo.GenderLookup (Name) VALUES (N'Male'), (N'Female'), (N'Other');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AppointmentStatusLookup)
    INSERT INTO dbo.AppointmentStatusLookup (Name) VALUES (N'Pending'), (N'Confirmed'), (N'Completed'), (N'Cancelled');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TestStatusLookup)
    INSERT INTO dbo.TestStatusLookup (Name) VALUES (N'Ordered'), (N'Sample Collected'), (N'Processing'), (N'Done');
GO

-- "Ready For Delivery" is offered once a test's report has been entered (Id = 5)
IF NOT EXISTS (SELECT 1 FROM dbo.TestStatusLookup WHERE Name = N'Ready For Delivery')
    INSERT INTO dbo.TestStatusLookup (Name) VALUES (N'Ready For Delivery');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PaymentMethodLookup)
    INSERT INTO dbo.PaymentMethodLookup (Name) VALUES (N'Cash'), (N'Card'), (N'bKash/Nagad'), (N'Insurance');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.StaffRoleLookup)
    INSERT INTO dbo.StaffRoleLookup (Name) VALUES (N'Admin'), (N'Doctor'), (N'Receptionist'), (N'Lab Technician'), (N'Accountant');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategoryLookup)
    INSERT INTO dbo.ExpenseCategoryLookup (Name) VALUES (N'Rent'), (N'Utilities'), (N'Medical Supplies'), (N'Equipment'), (N'Staff Welfare'), (N'Maintenance'), (N'Miscellaneous');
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

-- ============================================================
-- 2. AUTO-NUMBER SEQUENCES (AutoGen)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.AutoGen WHERE GenType = 'Patient')
    INSERT INTO dbo.AutoGen (GenType, LastNumber) VALUES ('Patient', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.AutoGen WHERE GenType = 'Invoice')
    INSERT INTO dbo.AutoGen (GenType, LastNumber) VALUES ('Invoice', 0);
GO

-- Order number sequence (continues after existing orders)
-- Order number sequence (continues after the existing orders)
IF NOT EXISTS (SELECT 1 FROM dbo.AutoGen WHERE GenType = 'TestOrder')
BEGIN
    INSERT INTO dbo.AutoGen (GenType, LastNumber)
    SELECT 'TestOrder', ISNULL(MAX(Id), 0) FROM dbo.LAB_TestOrders;
END
GO

-- ============================================================
-- 3. SECURITY: DEFAULT ROLES, PERMISSIONS & ADMIN USER
-- ============================================================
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

-- Ensure StaffRoleLookup stays synced with SEC_Roles
INSERT INTO dbo.StaffRoleLookup (Name)
SELECT R.RoleName
FROM dbo.SEC_Roles R
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.StaffRoleLookup S
    WHERE LOWER(LTRIM(RTRIM(S.Name))) = LOWER(LTRIM(RTRIM(R.RoleName)))
);
GO

-- ============================================================
-- 4. DEFAULT SETTINGS (CENTER PROFILE & APPOINTMENT SETTINGS)
-- ============================================================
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

IF NOT EXISTS (SELECT 1 FROM APT_Settings WHERE Id = 1)
INSERT INTO APT_Settings (Id, AppointmentFee, SlotMinutes, StartTime, EndTime, AllowDiscount, MaxDiscountPercent, AllowWalkIn)
VALUES (1, 500, 15, '09:00', '17:00', 1, 0, 1);
GO

-- ============================================================
-- 5. SAMPLE / MASTER DATA: DOCTORS & SCHEDULES (Optional)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Doctors)
INSERT INTO Doctors (FirstName, LastName, Specialization, Phone, ConsultationFee, IsActive, RecordedBy, RecordedOn)
VALUES ('Rafiq', 'Ahmed', 'General Physician', '01700000001', 500, 1, 'admin', GETDATE()),
       ('Nasrin', 'Akter', 'Gynecologist', '01700000002', 800, 1, 'admin', GETDATE());
GO

-- Example profile values for the seeded demo doctors (only when empty)
UPDATE dbo.Doctors SET Degree = N'MBBS, FCPS (Medicine)', CurrentWorkplace = N'Dhaka Medical College Hospital'
WHERE FirstName = N'Rafiq' AND LastName = N'Ahmed' AND Degree IS NULL;
UPDATE dbo.Doctors SET Degree = N'MBBS, FCPS (Gynaecology)', CurrentWorkplace = N'Dhaka Medical College Hospital'
WHERE FirstName = N'Nasrin' AND LastName = N'Akter' AND Degree IS NULL;
GO

-- one schedule row per doctor (fee defaults to the doctor's consultation fee)
INSERT INTO APT_DoctorSchedules (DoctorId, Fee, RecordedBy)
SELECT D.Id, D.ConsultationFee, 'system'
FROM Doctors D
WHERE NOT EXISTS (SELECT 1 FROM APT_DoctorSchedules S WHERE S.DoctorId = D.Id);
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
