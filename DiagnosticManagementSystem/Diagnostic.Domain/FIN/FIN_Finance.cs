namespace Diagnostic.Domain.FIN
{
    public class FIN_Expense
    {
        public int Id { get; set; }
        public int CategoryLookupId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.Now;
        public string PaidBy { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class FIN_Transaction
    {
        public int Id { get; set; }
        public int TransactionType { get; set; } // 1=Income, 2=Expense
        public decimal Amount { get; set; }
        public string ReferenceId { get; set; }
        public string ReferenceType { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Notes { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class FIN_ExpenseListDTO
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string PaidBy { get; set; }
    }

    public class FIN_DailySummaryDTO
    {
        public DateTime Date { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetAmount { get; set; }
        public int TotalAppointments { get; set; }
        public int TotalTests { get; set; }
    }

    public class FIN_MonthlySummaryDTO
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetAmount { get; set; }
    }

    public class FIN_RangeSummaryDTO
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetAmount { get; set; }
        public int TotalAppointments { get; set; }
        public int TotalTests { get; set; }
    }
}
