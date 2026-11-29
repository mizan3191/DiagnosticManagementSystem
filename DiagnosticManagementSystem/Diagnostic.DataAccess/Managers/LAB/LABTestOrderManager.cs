using Diagnostic.Domain.LAB;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.LAB
{
    public class LABTestOrderManager : BaseDataManager, ILABTestOrder
    {
        public LABTestOrderManager(DiagnosticDbConModel context) : base(context) { }

        #region TestOrder

        public IList<LAB_TestOrderListDTO> GetAllTestOrders()
        {
            try
            {
                return GetListData<LAB_TestOrderListDTO>("EXEC GetAllTestOrders");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<LAB_TestOrderListDTO> GetTestOrders_ByPatientId(int patientId)
        {
            try
            {
                return GetListData<LAB_TestOrderListDTO>($"EXEC GetTestOrders_ByPatientId @patientId={patientId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public LAB_TestOrder? GetTestOrder(int orderId)
        {
            try
            {
                return FindEntity<LAB_TestOrder>(orderId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<LAB_TestOrderItemDTO> GetTestOrderItems_ByOrderId(int orderId)
        {
            try
            {
                return GetListData<LAB_TestOrderItemDTO>($"EXEC GetTestOrderItems_ByOrderId @orderId={orderId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateTestOrder(LAB_TestOrder entity)
        {
            try
            {
                AddUpdateEntity<LAB_TestOrder>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int AddTestOrderItem(LAB_TestOrderItem item)
        {
            try
            {
                AddUpdateEntity<LAB_TestOrderItem>(item);
                return item.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateTestOrderItemStatus(int itemId, int statusId, string updatedBy)
        {
            try
            {
                var entity = FindEntity<LAB_TestOrderItem>(itemId);
                if (entity == null) return false;
                entity.StatusLookupId = statusId;
                entity.RecordedBy = updatedBy;
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion TestOrder
    }
}
