using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.RPT
{
    /// <summary>
    /// Streams a report image straight from the database (RPT_ReportImages.ImageData).
    /// URL: /RPT/RPTReportImage/{imageId}
    /// </summary>
    [Authorize]
    public class RPTReportImageModel(IRPTReport reportMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Reports;

        private readonly IRPTReport m_Report = reportMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int id)
        {
            try
            {
                RPT_ReportImage? img = m_Report.GetReportImage(id);
                if (img == null || !img.IsActive || img.ImageData == null || img.ImageData.Length == 0)
                    return NotFound();

                string contentType = string.IsNullOrWhiteSpace(img.ContentType)
                    ? GuessContentType(img.FileName)
                    : img.ContentType!;

                Response.Headers["Cache-Control"] = "private, max-age=300";
                return File(img.ImageData, contentType);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private static string GuessContentType(string? fileName)
        {
            string ext = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
            return ext switch
            {
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".bmp" => "image/bmp",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };
        }
    }
}
