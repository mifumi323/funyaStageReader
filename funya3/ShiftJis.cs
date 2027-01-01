using System;
using System.Text;

namespace funyaStageReader.funya3
{
    internal static class ShiftJis
    {
        // 利用側で Encoding.RegisterProvider を呼ばなくても Shift_JIS を使えるようにする。
        private static readonly Encoding Encoding =
            CodePagesEncodingProvider.Instance.GetEncoding(932) ?? Encoding.GetEncoding(932);

        public static string GetString(byte[] data) => Encoding.GetString(data);

        /// <summary>NUL 文字の手前までを文字列にします。NUL より後ろにはゴミが残っていることがあります。</summary>
        public static string GetNullTerminatedString(byte[] data, int offset, int maxLength)
        {
            var length = Math.Min(maxLength, data.Length - offset);
            var end = Array.IndexOf(data, (byte)0, offset, length);
            return Encoding.GetString(data, offset, end >= 0 ? end - offset : length);
        }
    }
}
