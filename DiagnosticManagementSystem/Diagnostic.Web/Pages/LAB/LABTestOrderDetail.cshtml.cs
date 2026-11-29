using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.LAB;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestOrderDetailModel(ILABTestOrder orderMangr, IDbLogger logger) : SecurityPage
    {
        public LAB_TestOrder? Order { get; set; }
        public IList<LAB_TestOrderItemDTO> Items { get; set; } = new List<LAB_TestOrderItemDTO>();
        public string SuccessMessage { get; set; } = string.Empty;

        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Order = m_Order.GetTestOrder(id);
                Items = m_Order.GetTestOrderItems_ByOrderId(id);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost(int id, int itemId, int newStatus)
        {
            try
            {
                m_Order.UpdateTestOrderItemStatus(itemId, newStatus, User.Identity?.Name ?? "system");
                SuccessMessage = "Item status updated.";
                return RedirectToPage(new { id });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
