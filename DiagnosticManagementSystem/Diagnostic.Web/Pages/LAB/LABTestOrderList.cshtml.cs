using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.LAB;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestOrderListModel(ILABTestOrder orderMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Laboratory;
        public IList<LAB_TestOrderListDTO> OrderList { get; set; } = new List<LAB_TestOrderListDTO>();
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
        public string ScanMessage { get; set; } = string.Empty;

        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            LoadList();
        }

        /// <summary>Looks up a test order by the number scanned from the receipt barcode and opens its detail page.</summary>
        public IActionResult OnGetFind(string? orderNo)
        {
            try
            {
                string no = (orderNo ?? string.Empty).Trim();
                if (no.Length == 0)
                {
                    LoadList();
                    ScanMessage = "Please scan the receipt barcode or type an order number.";
                    return Page();
                }

                LAB_TestOrderListDTO? order = m_Order.GetTestOrderByNo(no);
                if (order == null)
                {
                    LoadList();
                    ScanMessage = $"No test order was found for \"{no}\". Please check the order number.";
                    return Page();
                }

                return RedirectToPage("/LAB/LABTestOrderDetail", new { id = order.Id });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadList()
        {
            try
            {
                OrderList = m_Order.GetAllTestOrders();
                TotalPaid = OrderList.Sum(x => x.PaidAmount);
                TotalDue = OrderList.Sum(x => x.DueAmount);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
