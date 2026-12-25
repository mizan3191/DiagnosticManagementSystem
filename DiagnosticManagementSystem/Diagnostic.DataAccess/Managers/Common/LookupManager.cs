using Diagnostic.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.Common
{
    public class LookupManager : ILookupService
    {
        private readonly DiagnosticDbConModel dbModel;

        public LookupManager(DiagnosticDbConModel context)
        {
            dbModel = context;
        }

        public IList<LookupItemDTO> GetGenders()
        {
            try
            {
                return dbModel.Database
                    .SqlQueryRaw<LookupItemDTO>("SELECT Id, ISNULL(Name, N'') AS Name FROM dbo.GenderLookup ORDER BY Id")
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<LookupItemDTO> GetBloodGroups()
        {
            try
            {
                return dbModel.Database
                    .SqlQueryRaw<LookupItemDTO>("SELECT Id, ISNULL(Name, N'') AS Name FROM dbo.BloodGroupLookup WHERE IsActive <> 0 ORDER BY SortOrder, Id")
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<LookupItemDTO> GetPaymentMethods()
        {
            try
            {
                return dbModel.Database
                    .SqlQueryRaw<LookupItemDTO>("SELECT Id, ISNULL(Name, N'') AS Name FROM dbo.PaymentMethodLookup ORDER BY Id")
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<LookupItemDTO> GetExpenseCategories()
        {
            try
            {
                return dbModel.Database
                    .SqlQueryRaw<LookupItemDTO>("SELECT Id, ISNULL(Name, N'') AS Name FROM dbo.ExpenseCategoryLookup ORDER BY Id")
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<LookupItemDTO> GetTestStatuses()
        {
            try
            {
                return dbModel.Database
                    .SqlQueryRaw<LookupItemDTO>("SELECT Id, ISNULL(Name, N'') AS Name FROM dbo.TestStatusLookup ORDER BY Id")
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<FrequencyOptionDTO> GetPrescriptionFrequencies()
        {
            try
            {
                return dbModel.Database
                    .SqlQueryRaw<FrequencyOptionDTO>("SELECT Id, ISNULL(Code, N'') AS Code, ISNULL(Label, N'') AS Label FROM dbo.PrescriptionFrequencyLookup WHERE IsActive <> 0 ORDER BY SortOrder, Id")
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }
    }
}
