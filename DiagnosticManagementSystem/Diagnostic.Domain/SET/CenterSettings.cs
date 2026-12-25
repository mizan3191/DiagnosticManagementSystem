namespace Diagnostic.Domain.SET
{
    /// <summary>
    /// Center profile shown on the printed letterhead (reports, money receipts, etc.).
    /// Single-row table SET_CenterSettings (Id = 1).
    /// </summary>
    public class SET_CenterSettings
    {
        public int Id { get; set; } = 1;

        /// <summary>Center / lab name shown in the letterhead header.</summary>
        public string CenterName { get; set; } = string.Empty;

        /// <summary>Second line of the letterhead (e.g. "Diagnostic & Consultation Center").</summary>
        public string Tagline { get; set; } = string.Empty;

        /// <summary>Registration / license number shown at the top right of the header.</summary>
        public string RegNo { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;

        /// <summary>Relative path of the uploaded logo (e.g. /uploads/center-logo.png). Empty = built-in lab icon.</summary>
        public string LogoPath { get; set; } = string.Empty;

        public string LabInchargeName { get; set; } = string.Empty;
        public string LabInchargeDesignation { get; set; } = string.Empty;
        public string PathologistName { get; set; } = string.Empty;
        public string PathologistDesignation { get; set; } = string.Empty;

        /// <summary>Working hours line printed in the footer.</summary>
        public string WorkTimings { get; set; } = string.Empty;

        /// <summary>Bold footer line (e.g. "NOT VALID FOR MEDICO LEGAL PURPOSE").</summary>
        public string FooterNote { get; set; } = string.Empty;

        /// <summary>Small disclaimer text printed at the bottom of the footer.</summary>
        public string Disclaimer { get; set; } = string.Empty;

        /// <summary>Footer text used on money receipts instead of the lab disclaimer.</summary>
        public string ReceiptNote { get; set; } = string.Empty;

        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedOn { get; set; }
    }
}
