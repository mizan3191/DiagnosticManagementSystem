namespace Diagnostic.Domain
{
    public enum UserRole
    {
        Admin = 1,
        Doctor = 2,
        Receptionist = 3,
        LabTechnician = 4,
        Accountant = 5
    }

    public enum AppointmentStatus
    {
        Pending = 1,
        Confirmed = 2,
        Completed = 3,
        Cancelled = 4
    }

    public enum TestStatus
    {
        Ordered = 1,
        SampleCollected = 2,
        Processing = 3,
        Done = 4
    }

    public enum PaymentMethod
    {
        Cash = 1,
        Card = 2,
        MobileBanking = 3,
        Insurance = 4
    }

    public enum TransactionType
    {
        Income = 1,
        Expense = 2
    }
}
