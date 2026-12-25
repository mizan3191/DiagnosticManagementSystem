using System.Text;

namespace Diagnostic.Web.Helpers
{
    /// <summary>
    /// Minimal Code 128 (code set B) encoder that renders a scannable inline SVG barcode.
    /// The pattern table is the standard Code 128 symbol set (values 0-105 = 11 modules,
    /// value 106 = stop symbol with 13 modules), 1 = bar and 0 = space.
    /// </summary>
    public static class Code128
    {
        private const int StartB = 104;
        private const int Stop = 106;
        private const int Modulo = 103;

        private static readonly string[] Patterns =
        {
            "11011001100", "11001101100", "11001100110", "10010011000", "10010001100", "10001001100", "10011001000", "10011000100",
            "10001100100", "11001001000", "11001000100", "11000100100", "10110011100", "10011011100", "10011001110", "10111001100",
            "10011101100", "10011100110", "11001110010", "11001011100", "11001001110", "11011100100", "11001110100", "11101101110",
            "11101001100", "11100101100", "11100100110", "11101100100", "11100110100", "11100110010", "11011011000", "11011000110",
            "11000110110", "10100011000", "10001011000", "10001000110", "10110001000", "10001101000", "10001100010", "11010001000",
            "11000101000", "11000100010", "10110111000", "10110001110", "10001101110", "10111011000", "10111000110", "10001110110",
            "11101110110", "11010001110", "11000101110", "11011101000", "11011100010", "11011101110", "11101011000", "11101000110",
            "11100010110", "11101101000", "11101100010", "11100011010", "11101111010", "11001000010", "11110001010", "10100110000",
            "10100001100", "10010110000", "10010000110", "10000101100", "10000100110", "10110010000", "10110000100", "10011010000",
            "10011000010", "10000110100", "10000110010", "11000010010", "11001010000", "11110111010", "11000010100", "10001111010",
            "10100111100", "10010111100", "10010011110", "10111100100", "10011110100", "10011110010", "11110100100", "11110010100",
            "11110010010", "11011011110", "11011110110", "11110110110", "10101111000", "10100011110", "10001011110", "10111101000",
            "10111100010", "11110101000", "11110100010", "10111011110", "10111101110", "11101011110", "11110101110", "11010000100",
            "11010010000", "11010011100", "1100011101011"
        };

        /// <summary>Encodes printable ASCII text into Code 128B symbol values including start, checksum and stop.</summary>
        public static IReadOnlyList<int> Encode(string data)
        {
            string text = data ?? string.Empty;
            if (text.Length == 0) return Array.Empty<int>();

            var codes = new List<int>(text.Length + 3) { StartB };
            foreach (char ch in text)
            {
                if (ch < 32 || ch > 126)
                    throw new ArgumentException("Code 128B supports printable ASCII characters only.", nameof(data));
                codes.Add(ch - 32);
            }

            int checksum = StartB;
            for (int i = 1; i < codes.Count; i++)
                checksum += codes[i] * i;
            codes.Add(checksum % Modulo);
            codes.Add(Stop);
            return codes;
        }

        /// <summary>Returns a self-contained SVG string with the bars for <paramref name="data"/>.</summary>
        public static string ToSvg(string? data, double moduleWidth = 1.5, double barHeight = 44, int quietModules = 10)
        {
            if (string.IsNullOrWhiteSpace(data)) return string.Empty;

            IReadOnlyList<int> codes = Encode(data.Trim());

            int totalModules = quietModules * 2;
            foreach (int code in codes) totalModules += Patterns[code].Length;
            double width = totalModules * moduleWidth;

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.AppendFormat(inv,
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{0:0.##}\" height=\"{1:0.##}\" viewBox=\"0 0 {0:0.##} {1:0.##}\" shape-rendering=\"crispEdges\" role=\"img\" aria-label=\"Barcode {2}\">",
                width, barHeight, Escape(data.Trim()));
            sb.AppendFormat(inv, "<rect x=\"0\" y=\"0\" width=\"{0:0.##}\" height=\"{1:0.##}\" fill=\"#ffffff\"/>", width, barHeight);

            double x = quietModules * moduleWidth;
            foreach (int code in codes)
            {
                string pattern = Patterns[code];
                int i = 0;
                while (i < pattern.Length)
                {
                    char bit = pattern[i];
                    int run = 1;
                    while (i + run < pattern.Length && pattern[i + run] == bit) run++;

                    if (bit == '1')
                    {
                        sb.AppendFormat(inv, "<rect x=\"{0:0.###}\" y=\"0\" width=\"{1:0.###}\" height=\"{2:0.##}\" fill=\"#111827\"/>",
                            x, run * moduleWidth, barHeight);
                    }
                    x += run * moduleWidth;
                    i += run;
                }
            }

            sb.Append("</svg>");
            return sb.ToString();
        }

        private static string Escape(string value) =>
            value.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
