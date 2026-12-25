namespace Diagnostic.Domain.LAB
{
    public class LAB_TestCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class LAB_Test
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string SampleType { get; set; }
        public int TurnaroundHours { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class LAB_TestListDTO
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string SampleType { get; set; }
        public int TurnaroundHours { get; set; }
    }

    public class LAB_TestOrder
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public int? AppointmentId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }
        public int? PaymentMethodLookupId { get; set; }
        public string? ReferredBy { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal? DiscountPercent { get; set; }
        public string? DiscountReason { get; set; }
        public string? PreparedBy { get; set; }
        public int StatusLookupId { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class LAB_TestOrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int? TestId { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public int StatusLookupId { get; set; }
        public int? TechnicianId { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class LAB_TestOrderPayment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public int? PaymentMethodLookupId { get; set; }
        public string? Notes { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class LAB_TestOrderListDTO
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public string PatientCode { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }

    public class LAB_TestOrderItemDTO
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int? TestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string SampleType { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = string.Empty;
        public string TechnicianName { get; set; }
    }
}
