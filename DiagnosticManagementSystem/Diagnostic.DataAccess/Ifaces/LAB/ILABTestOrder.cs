using Diagnostic.Domain.LAB;

namespace Diagnostic.DataAccess
{
    public interface ILABTestOrder
    {
        #region TestOrder
        IList<LAB_TestOrderListDTO> GetAllTestOrders();
        IList<LAB_TestOrderListDTO> GetTestOrders_ByPatientId(int patientId);
        LAB_TestOrderListDTO? GetTestOrderByNo(string orderNo);
        LAB_TestOrder? GetTestOrder(int orderId);
        LAB_TestOrderItem? GetTestOrderItem(int itemId);
        IList<LAB_TestOrderItemDTO> GetTestOrderItems_ByOrderId(int orderId);
        int CreateTestOrder(LAB_TestOrder entity);
        bool UpdateTestOrder(LAB_TestOrder entity);
        int AddTestOrderItem(LAB_TestOrderItem item);
        bool UpdateTestOrderItemStatus(int itemId, int statusId, string updatedBy);
        int GetPendingTestCount();
        string GetNextOrderNo();
        string PeekNextOrderNo();
        #endregion TestOrder

        #region Payments
        IList<LAB_TestOrderPayment> GetPayments_ByOrderId(int orderId);
        int CreatePayment(LAB_TestOrderPayment payment);
        #endregion Payments
    }
}
