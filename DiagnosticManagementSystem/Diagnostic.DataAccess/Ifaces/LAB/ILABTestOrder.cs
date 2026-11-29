using Diagnostic.Domain.LAB;

namespace Diagnostic.DataAccess
{
    public interface ILABTestOrder
    {
        #region TestOrder
        IList<LAB_TestOrderListDTO> GetAllTestOrders();
        IList<LAB_TestOrderListDTO> GetTestOrders_ByPatientId(int patientId);
        LAB_TestOrder? GetTestOrder(int orderId);
        IList<LAB_TestOrderItemDTO> GetTestOrderItems_ByOrderId(int orderId);
        int CreateTestOrder(LAB_TestOrder entity);
        int AddTestOrderItem(LAB_TestOrderItem item);
        bool UpdateTestOrderItemStatus(int itemId, int statusId, string updatedBy);
        #endregion TestOrder
    }
}
