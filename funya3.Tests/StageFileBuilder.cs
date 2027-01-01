using System;
using System.IO;
using System.Linq;
using System.Text;

namespace funyaStageReader.funya3.Tests
{
    /// <summary>テスト用の .f3s ファイルを組み立てます。文字列は ASCII だけを使います。</summary>
    internal static class StageFileBuilder
    {
        public static readonly (string Type, byte[] Data) Map = ("M100", [1, 1, 0xF0]);

        public static byte[] Bytes(string text) => Encoding.ASCII.GetBytes(text);

        /// <summary>無圧縮のステージファイルを作ります。</summary>
        public static MemoryStream Stage(params (string Type, byte[] Data)[] chunks)
        {
            var data = Chunks(chunks);
            return new MemoryStream(Raw(data, data.Length, data.Length));
        }

        public static byte[] Chunks(params (string Type, byte[] Data)[] chunks) =>
            [.. chunks.SelectMany(x => (byte[])[.. BitConverter.GetBytes(x.Data.Length), .. Bytes(x.Type), .. x.Data])];

        public static byte[] Raw(byte[] data, int size, int storedSize) =>
            [.. Bytes("funya3s1"), .. BitConverter.GetBytes(size), .. BitConverter.GetBytes(storedSize), .. data];
    }
}
