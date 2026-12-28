using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace funyaStageReader.funya1
{
    /// <summary>VB6 の Input # ステートメントに相当する、カンマまたは改行区切りの読み込みを行います。</summary>
    internal sealed class Vb6TextReader
    {
        private static readonly Regex HexadecimalRegex = new Regex("^&H([0-9A-F]{1,8})&?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private readonly string text;
        private int index;

        public Vb6TextReader(string text)
        {
            this.text = text;
        }

        /// <summary>次の項目を読み込みます。項目が残っていなければ false を返します。</summary>
        public bool TryReadString(out string value)
        {
            if (index >= text.Length)
            {
                value = "";
                return false;
            }

            var newLine = text.IndexOf("\r\n", index, StringComparison.Ordinal);
            var comma = text.IndexOf(',', index);
            int end;
            int next;
            if (newLine >= 0 && (comma < 0 || newLine < comma))
            {
                end = newLine;
                next = newLine + 2;
            }
            else
            {
                end = comma >= 0 ? comma : text.Length;
                next = end + 1;
            }

            value = text.Substring(index, end - index);
            index = next;
            return true;
        }

        /// <summary>文字列を整数に変換します。&amp;H で始まれば 16 進数とみなし、数値でなければ 0 を返します。</summary>
        public static int ToInt(string value)
        {
            var trimmed = value.Trim();
            var match = HexadecimalRegex.Match(trimmed);
            if (match.Success)
            {
                return int.Parse(match.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            }

            return int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 0;
        }
    }
}
