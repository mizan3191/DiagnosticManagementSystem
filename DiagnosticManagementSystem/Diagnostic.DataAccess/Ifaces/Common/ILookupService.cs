using Diagnostic.Domain.Common;

namespace Diagnostic.DataAccess
{
    /// <summary>Reads database lookup tables used to populate dropdowns across the app.</summary>
    public interface ILookupService
    {
        IList<LookupItemDTO> GetGenders();
        IList<LookupItemDTO> GetBloodGroups();
        IList<LookupItemDTO> GetPaymentMethods();
        IList<LookupItemDTO> GetExpenseCategories();
        IList<LookupItemDTO> GetTestStatuses();
        IList<FrequencyOptionDTO> GetPrescriptionFrequencies();
    }
}
