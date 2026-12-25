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

        public LAB_TestOrderListDTO? GetTestOrderByNo(string orderNo)
        {
            try
            {
                string safe = (orderNo ?? string.Empty).Replace("'", "''").Trim();
                return GetListData<LAB_TestOrderListDTO>($"EXEC GetTestOrderByNo @orderNo=N'{safe}'").FirstOrDefault();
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

        public LAB_TestOrderItem? GetTestOrderItem(int itemId)
        {
            try
            {
                return FindEntity<LAB_TestOrderItem>(itemId);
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

        public bool UpdateTestOrder(LAB_TestOrder entity)
        {
            try
            {
                var toBeArchived = FindEntity<LAB_TestOrder>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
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

        public string GetNextOrderNo()
        {
            try
            {
                var result = GetListData<LAB_OrderNoDTO>("EXEC GetNextOrderNo");
                return result.FirstOrDefault()?.OrderNo ?? $"ORD-{DateTime.Now:yyyyMMdd}-001";
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public string PeekNextOrderNo()
        {
            try
            {
                var result = GetListData<LAB_OrderNoDTO>("EXEC GetNextOrderNo @increment=0");
                return result.FirstOrDefault()?.OrderNo ?? $"ORD-{DateTime.Now:yyyyMMdd}-001";
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #region Payments

        public IList<LAB_TestOrderPayment> GetPayments_ByOrderId(int orderId)
        {
            try
            {
                return GetEntityListDataNoTracking<LAB_TestOrderPayment>(x => x.OrderId == orderId && x.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreatePayment(LAB_TestOrderPayment payment)
        {
            try
            {
                AddUpdateEntity<LAB_TestOrderPayment>(payment);
                return payment.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Payments

        public bool UpdateTestOrderItemStatus(int itemId, int statusId, string updatedBy)
        {
            try
            {
                var entity = FindEntity<LAB_TestOrderItem>(itemId);
                if (entity == null) return false;
                entity.StatusLookupId = statusId;
                entity.RecordedBy = updatedBy;

                // Keep the order status in sync with its items (lowest item status wins, all Done => Done)
                var order = FindEntity<LAB_TestOrder>(entity.OrderId);
                if (order != null)
                {
                    var itemStatuses = dbModel.Set<LAB_TestOrderItem>()
                        .Where(x => x.OrderId == order.Id && x.IsActive)
                        .Select(x => x.StatusLookupId)
                        .ToList();
                    if (itemStatuses.Count > 0)
                        order.StatusLookupId = itemStatuses.Min();
                }

                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int GetPendingTestCount()
        {
            try
            {
                // TestStatusLookup: 4 = Done, 5 = Ready For Delivery. Custom (non-test) lines are not lab work, so skip them.
                return dbModel.Set<LAB_TestOrderItem>().Count(x => x.IsActive && x.TestId != null && x.StatusLookupId != 4 && x.StatusLookupId != 5);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion TestOrder
    }

    internal class LAB_OrderNoDTO
    {
        public string OrderNo { get; set; } = string.Empty;
    }
}
