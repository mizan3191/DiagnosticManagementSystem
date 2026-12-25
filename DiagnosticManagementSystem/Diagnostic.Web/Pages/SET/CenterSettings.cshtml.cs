using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.Security;
using Diagnostic.Domain.SET;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.SET
{
    [Authorize]
    public class CenterSettingsModel(ISettings settingsMangr, IDbLogger logger, IWebHostEnvironment env) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        [BindProperty]
        public SET_CenterSettings Settings { get; set; } = new();

        [BindProperty]
        public IFormFile? LogoFile { get; set; }

        [BindProperty]
        public bool RemoveLogo { get; set; }

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ISettings m_Settings = settingsMangr;
        private readonly IDbLogger m_Log = logger;
        private readonly IWebHostEnvironment m_Env = env;

        public void OnGet()
        {
            try
            {
                Settings = m_Settings.GetCenterSettings();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                Settings.CenterName = (Settings.CenterName ?? string.Empty).Trim();
                Settings.Tagline = (Settings.Tagline ?? string.Empty).Trim();
                Settings.RegNo = (Settings.RegNo ?? string.Empty).Trim();
                Settings.Address = (Settings.Address ?? string.Empty).Trim();
                Settings.Phone = (Settings.Phone ?? string.Empty).Trim();
                Settings.Email = (Settings.Email ?? string.Empty).Trim();
                Settings.Website = (Settings.Website ?? string.Empty).Trim();
                Settings.LabInchargeName = (Settings.LabInchargeName ?? string.Empty).Trim();
                Settings.LabInchargeDesignation = (Settings.LabInchargeDesignation ?? string.Empty).Trim();
                Settings.PathologistName = (Settings.PathologistName ?? string.Empty).Trim();
                Settings.PathologistDesignation = (Settings.PathologistDesignation ?? string.Empty).Trim();
                Settings.WorkTimings = (Settings.WorkTimings ?? string.Empty).Trim();
                Settings.FooterNote = (Settings.FooterNote ?? string.Empty).Trim();
                Settings.Disclaimer = (Settings.Disclaimer ?? string.Empty).Trim();
                Settings.ReceiptNote = (Settings.ReceiptNote ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(Settings.CenterName))
                {
                    ErrorMessage = "Center name is required.";
                    return Page();
                }

                if (!PhoneValidator.IsValidOrEmpty(Settings.Phone))
                {
                    ErrorMessage = PhoneValidator.Message;
                    return Page();
                }

                SET_CenterSettings existing = m_Settings.GetCenterSettings();
                string logoPath = existing.LogoPath ?? string.Empty;

                if (RemoveLogo)
                {
                    DeleteLogoFiles();
                    logoPath = string.Empty;
                }

                if (LogoFile != null && LogoFile.Length > 0)
                {
                    string? savedLogo = SaveLogo(LogoFile);
                    if (savedLogo == null)
                    {
                        ErrorMessage = "Logo must be a PNG, JPG, WEBP or SVG image up to 2 MB.";
                        return Page();
                    }
                    logoPath = savedLogo;
                }

                Settings.Id = 1;
                Settings.LogoPath = logoPath;
                Settings.UpdatedBy = User.Identity?.Name ?? "system";
                Settings.UpdatedOn = DateTime.Now;

                m_Settings.SaveCenterSettings(Settings);
                SuccessMessage = "Center settings saved. Reports and money receipts will now print with this information.";
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving center settings. Please try again.";
                return Page();
            }
        }

        private string? SaveLogo(IFormFile file)
        {
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string[] allowed = { ".png", ".jpg", ".jpeg", ".webp", ".svg" };
            if (!allowed.Contains(ext) || file.Length > 2 * 1024 * 1024) return null;

            string uploads = Path.Combine(m_Env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploads);
            DeleteLogoFiles();

            string fileName = "center-logo" + ext;
            using (FileStream stream = new FileStream(Path.Combine(uploads, fileName), FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "/uploads/" + fileName + "?v=" + DateTime.Now.Ticks;
        }

        private void DeleteLogoFiles()
        {
            string uploads = Path.Combine(m_Env.WebRootPath, "uploads");
            if (!Directory.Exists(uploads)) return;

            foreach (string old in Directory.GetFiles(uploads, "center-logo.*"))
            {
                System.IO.File.Delete(old);
            }
        }
    }
}
