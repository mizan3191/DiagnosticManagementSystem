using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Diagnostic.Domain.RPT
{
    /// <summary>
    /// Helpers for the Interpretation / Comments block printed in the grey box under the result table.
    /// The report entry page edits it as a tiny rich-text document (bold, italic, underline, bullet / numbered lists);
    /// templates still store their default comments as plain text with a small markup convention.
    /// </summary>
    public static class ReportNotes
    {
        /// <summary>Tags the notes editor is allowed to produce — everything else is stripped.</summary>
        private static readonly HashSet<string> AllowedTags = new(StringComparer.OrdinalIgnoreCase)
        {
            "b", "strong", "i", "em", "u", "br", "p", "div", "ul", "ol", "li"
        };

        /// <summary>Elements removed together with their content (never allowed in the printed notes).</summary>
        private static readonly HashSet<string> DropWithContent = new(StringComparer.OrdinalIgnoreCase)
        {
            "script", "style", "iframe", "object", "embed", "noscript", "template", "svg", "math", "head", "title"
        };

        private static readonly Regex TagRegex = new(
            @"<!--[\s\S]*?-->|<(/?)([a-zA-Z][a-zA-Z0-9]*)\b([^>]*)>",
            RegexOptions.Compiled);

        /// <summary>
        /// Whitelists the small HTML subset the notes editor produces: every attribute is dropped and
        /// dangerous elements (script/style/iframe/...) are removed with their content. Unknown tags are
        /// unwrapped so their text is kept.
        /// </summary>
        public static string Sanitize(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;

            string input = html.Replace("\r", string.Empty).Replace("\n", string.Empty);
            var sb = new StringBuilder();
            var open = new List<string>();
            int dropDepth = 0;
            int pos = 0;

            foreach (Match m in TagRegex.Matches(input))
            {
                string text = input.Substring(pos, m.Index - pos);
                if (dropDepth == 0) sb.Append(text);
                pos = m.Index + m.Length;

                if (m.Value.StartsWith("<!--", StringComparison.Ordinal)) continue;

                bool closing = m.Groups[1].Value == "/";
                string name = m.Groups[2].Value.ToLowerInvariant();
                bool selfClosing = m.Groups[3].Value.TrimEnd().EndsWith("/", StringComparison.Ordinal);

                if (DropWithContent.Contains(name))
                {
                    if (!closing && !selfClosing) dropDepth++;
                    else if (closing) dropDepth = Math.Max(0, dropDepth - 1);
                    continue;
                }
                if (dropDepth > 0) continue;
                if (!AllowedTags.Contains(name)) continue;

                if (name == "br")
                {
                    sb.Append("<br />");
                    continue;
                }

                if (closing)
                {
                    int idx = open.LastIndexOf(name);
                    if (idx < 0) continue;
                    while (open.Count > idx)
                    {
                        string t = open[^1];
                        open.RemoveAt(open.Count - 1);
                        sb.Append("</").Append(t).Append(">");
                    }
                }
                else
                {
                    sb.Append("<").Append(name).Append(">");
                    if (!selfClosing) open.Add(name);
                    else sb.Append("</").Append(name).Append(">");
                }
            }

            if (pos < input.Length && dropDepth == 0) sb.Append(input.Substring(pos));
            for (int i = open.Count - 1; i >= 0; i--) sb.Append("</").Append(open[i]).Append(">");

            return sb.ToString();
        }

        /// <summary>True when the notes HTML has no visible text (only empty tags / whitespace / non-breaking spaces).</summary>
        public static bool IsBlank(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return true;
            string text = Regex.Replace(html, "<[^>]*>", string.Empty);
            text = WebUtility.HtmlDecode(text).Replace('\u00A0', ' ').Trim();
            return text.Length == 0;
        }

        private static readonly Regex EditorTagRegex = new(
            @"</?(b|strong|i|em|u|br|p|div|ul|ol|li)\b[^>]*>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Returns safe HTML for rendering: rich editor HTML is sanitized via <see cref="Sanitize"/>;
        /// legacy plain text is HTML-encoded with newlines converted to &lt;br /&gt;.
        /// </summary>
        public static string ToSafeDisplayHtml(string? value)
        {
            if (IsBlank(value)) return string.Empty;
            if (EditorTagRegex.IsMatch(value!))
                return Sanitize(value);

            return WebUtility.HtmlEncode(value!.Trim()).Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "<br />");
        }

        /// <summary>Converts saved rich-text HTML (or plain text) into a clean single-line summary for tables.</summary>
        public static string ToPlainText(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;
            string s = Regex.Replace(html, @"<\s*(br|/p|/div|/li)\s*/?>", " ", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, "<[^>]*>", string.Empty);
            s = WebUtility.HtmlDecode(s).Replace('\u00A0', ' ');
            return Regex.Replace(s, @"\s+", " ").Trim();
        }

        /// <summary>
        /// Template plain-text convention → notes-box HTML for the printed report:
        /// **text** = bold (a whole line wrapped in ** is a heading), "- " = bullet, blank line = gap.
        /// </summary>
        public static string FromPlainText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var sb = new StringBuilder();
            foreach (string raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.Trim();
                if (line.Length == 0)
                {
                    sb.Append("<div class=\"note-gap\"></div>");
                    continue;
                }

                if (line.StartsWith("- "))
                {
                    sb.Append("<div class=\"note-li\">").Append(InlineBold(line[2..].Trim())).Append("</div>");
                    continue;
                }

                if (IsHeadingLine(line))
                {
                    sb.Append("<div class=\"note-head\">").Append(InlineBold(line[2..^2].Trim())).Append("</div>");
                    continue;
                }

                sb.Append("<div class=\"note-p\">").Append(InlineBold(line)).Append("</div>");
            }
            return sb.ToString();
        }

        /// <summary>
        /// Same convention as <see cref="FromPlainText"/>, but converted into editor HTML
        /// (real bold text and real bullet lists) so it can be loaded into the rich-text notes editor.
        /// </summary>
        public static string FromPlainTextForEditor(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var sb = new StringBuilder();
            bool inList = false;
            foreach (string raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.Trim();

                if (line.StartsWith("- "))
                {
                    if (!inList) { sb.Append("<ul>"); inList = true; }
                    sb.Append("<li>").Append(InlineBold(line[2..].Trim())).Append("</li>");
                    continue;
                }

                if (inList) { sb.Append("</ul>"); inList = false; }
                if (line.Length == 0) continue;

                if (IsHeadingLine(line))
                    sb.Append("<div><b>").Append(InlineBold(line[2..^2].Trim())).Append("</b></div>");
                else
                    sb.Append("<div>").Append(InlineBold(line)).Append("</div>");
            }
            if (inList) sb.Append("</ul>");
            return sb.ToString();
        }

        private static bool IsHeadingLine(string line)
        {
            return line.Length > 4
                && line.StartsWith("**", StringComparison.Ordinal)
                && line.EndsWith("**", StringComparison.Ordinal)
                && line.IndexOf("**", 2, StringComparison.Ordinal) == line.Length - 2;
        }

        private static string InlineBold(string line)
        {
            string[] parts = line.Split("**");
            var sb = new StringBuilder();
            for (int i = 0; i < parts.Length; i++)
            {
                string encoded = WebUtility.HtmlEncode(parts[i]);
                if (i % 2 == 1) sb.Append("<strong>").Append(encoded).Append("</strong>");
                else sb.Append(encoded);
            }
            return sb.ToString();
        }
    }
}
