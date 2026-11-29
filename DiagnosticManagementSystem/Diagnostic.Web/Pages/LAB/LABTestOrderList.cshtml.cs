using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.LAB;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestOrderListModel(ILABTestOrder orderMangr, IDbLogger logger) : SecurityPage
    {
        public IList<LAB_TestOrderListDTO> OrderList { get; set; } = new List<LAB_TestOrderListDTO>();

        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                OrderList = m_Order.GetAllTestOrders();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
