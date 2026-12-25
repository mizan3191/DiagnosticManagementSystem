using Diagnostic.Domain.LAB;
using Diagnostic.Domain.RPT;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.RPT
{
    public class RPTReportManager : BaseDataManager, IRPTReport
    {
        public RPTReportManager(DiagnosticDbConModel context) : base(context) { }

        #region Report

        public IList<RPT_ReportListDTO> GetAllReports()
        {
            try
            {
                return GetListData<RPT_ReportListDTO>("EXEC GetAllReports");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<RPT_ReportListDTO> GetReports_ByPatientId(int patientId)
        {
            try
            {
                return GetListData<RPT_ReportListDTO>($"EXEC GetReports_ByPatientId @patientId={patientId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public RPT_Report? GetReport(int reportId)
        {
            try
            {
                return FindEntity<RPT_Report>(reportId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public RPT_Report? GetReport_ByTestOrderItemId(int testOrderItemId)
        {
            try
            {
                // A test can have older duplicate reports from before editing was supported: the newest one wins.
                return dbModel.Set<RPT_Report>()
                    .AsNoTracking()
                    .Where(r => r.TestOrderItemId == testOrderItemId && r.IsActive)
                    .OrderByDescending(r => r.Id)
                    .FirstOrDefault();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<RPT_Report> GetReports_ByOrderId(int orderId)
        {
            try
            {
                var itemIds = dbModel.Set<LAB_TestOrderItem>()
                    .Where(i => i.OrderId == orderId && i.IsActive)
                    .Select(i => i.Id);

                return dbModel.Set<RPT_Report>()
                    .AsNoTracking()
                    .Where(r => r.IsActive && itemIds.Contains(r.TestOrderItemId))
                    .OrderByDescending(r => r.Id)
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateReport(RPT_Report entity)
        {
            try
            {
                AddUpdateEntity<RPT_Report>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateReport(RPT_Report entity)
        {
            try
            {
                var toBeArchived = FindEntity<RPT_Report>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Report

        #region Report Images

        public IList<RPT_ReportImage> GetImages_ByReportId(int reportId)
        {
            try
            {
                // Metadata only: the image bytes (ImageData) are left in the database and streamed by RPTReportImage
                return dbModel.Set<RPT_ReportImage>()
                    .AsNoTracking()
                    .Where(x => x.ReportId == reportId && x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.Id)
                    .Select(x => new RPT_ReportImage
                    {
                        Id = x.Id,
                        ReportId = x.ReportId,
                        FileName = x.FileName,
                        OriginalName = x.OriginalName,
                        ContentType = x.ContentType,
                        Caption = x.Caption,
                        SortOrder = x.SortOrder,
                        IsActive = x.IsActive,
                        RecordedBy = x.RecordedBy,
                        RecordedOn = x.RecordedOn
                    })
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public RPT_ReportImage? GetReportImage(int imageId)
        {
            try
            {
                return FindEntity<RPT_ReportImage>(imageId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int AddReportImage(RPT_ReportImage entity)
        {
            try
            {
                AddUpdateEntity<RPT_ReportImage>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool RemoveReportImage(int imageId)
        {
            try
            {
                var entity = FindEntity<RPT_ReportImage>(imageId);
                if (entity == null) return false;
                // Soft delete and release the stored bytes
                entity.IsActive = false;
                entity.ImageData = null;
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Report Images
    }
}
