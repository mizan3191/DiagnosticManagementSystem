using Diagnostic.Domain.BIL;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.BIL
{
    public class BILInvoiceManager : BaseDataManager, IBILInvoice
    {
        public BILInvoiceManager(DiagnosticDbConModel context) : base(context) { }

        #region Invoice

        public IList<BIL_InvoiceListDTO> GetAllInvoices()
        {
            try
            {
                return GetListData<BIL_InvoiceListDTO>("EXEC GetAllInvoices");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<BIL_InvoiceListDTO> GetInvoices_ByPatientId(int patientId)
        {
            try
            {
                return GetListData<BIL_InvoiceListDTO>($"EXEC GetInvoices_ByPatientId @patientId={patientId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public BIL_InvoiceListDTO? GetInvoiceByNo(string invoiceNo)
        {
            try
            {
                string safe = (invoiceNo ?? string.Empty).Replace("'", "''").Trim();
                return GetListData<BIL_InvoiceListDTO>($"EXEC GetInvoiceByNo @invoiceNo=N'{safe}'").FirstOrDefault();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public BIL_Invoice? GetInvoice(int invoiceId)
        {
            try
            {
                return FindEntity<BIL_Invoice>(invoiceId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<BIL_InvoiceItem> GetInvoiceItems_ByInvoiceId(int invoiceId)
        {
            try
            {
                return GetEntityListDataNoTracking<BIL_InvoiceItem>(x => x.InvoiceId == invoiceId && x.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateInvoice(BIL_Invoice entity)
        {
            try
            {
                AddUpdateEntity<BIL_Invoice>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateInvoiceItem(BIL_InvoiceItem item)
        {
            try
            {
                AddUpdateEntity<BIL_InvoiceItem>(item);
                return item.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateInvoice(BIL_Invoice entity)
        {
            try
            {
                var toBeArchived = FindEntity<BIL_Invoice>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public string GetNextInvoiceNo()
        {
            try
            {
                var result = GetListData<BIL_InvoiceNoDTO>("EXEC GetNextInvoiceNo");
                return result.FirstOrDefault()?.InvoiceNo ?? $"INV-{DateTime.Now:yyyyMMdd}-001";
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public string PeekNextInvoiceNo()
        {
            try
            {
                var result = GetListData<BIL_InvoiceNoDTO>("EXEC GetNextInvoiceNo @increment=0");
                return result.FirstOrDefault()?.InvoiceNo ?? $"INV-{DateTime.Now:yyyyMMdd}-001";
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Invoice
    }

    internal class BIL_InvoiceNoDTO
    {
        public string InvoiceNo { get; set; } = string.Empty;
    }
}
