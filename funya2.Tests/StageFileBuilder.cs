using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace funyaStageReader.funya2.Tests
{
    /// <summary>テスト用の .f2s ファイルを組み立てます。文字列は ASCII だけを使います。</summary>
    internal static class StageFileBuilder
    {
        public static byte[] Bytes(string text) => Encoding.ASCII.GetBytes(text);

        /// <summary>無圧縮のアーカイブを作ります。</summary>
        public static MemoryStream Archive(params (string Name, byte[] Data)[] files) =>
            Archive("fny2pkEx", [.. files.Select(file => (file.Name, file.Data, file.Data.Length))]);

        /// <summary>展開後の大きさを指定してアーカイブを作ります。格納した大きさと違えば、圧縮データとして扱われます。</summary>
        public static MemoryStream Archive(string header, params (string Name, byte[] Data, int Size)[] files)
        {
            var hasStoredSize = header.EndsWith("Ex", StringComparison.Ordinal);
            var stream = new MemoryStream();
            var writer = new BinaryWriter(stream);
            writer.Write(Bytes(header));
            writer.Write(files.Length);
            var position = 12 + files.Length * (hasStoredSize ? 44 : 40);
            foreach (var (name, data, size) in files)
            {
                writer.Write(Bytes(name.PadRight(32, '\0')));
                writer.Write(position);
                writer.Write(size);
                if (hasStoredSize)
                {
                    writer.Write(data.Length);
                }

                position += data.Length;
            }

            foreach (var file in files)
            {
                writer.Write(file.Data);
            }

            stream.Position = 0;
            return stream;
        }

        /// <summary>f2s1 形式の stage.dat を作ります。画像の枠は下層と上層に 1 個ずつです。</summary>
        public static byte[] Stage(byte[] line = null, byte[] lower = null, byte[] upper = null, byte[] back = null, byte[] area = null)
        {
            var data = new List<byte>();
            data.AddRange(Bytes("f2s1" + "title".PadRight(32, '\0')));
            data.AddRange(Pack(640, 480));
            data.AddRange(Pack(12, -20, (short)16, (short)-4, (ushort)89, (byte)13, (byte)5, (byte)7, (byte)0, (short)-1, (byte)1, (byte)2, (byte)3, (byte)0));
            data.AddRange(new byte[24]);
            data.AddRange(Pack((ushort)1));
            data.AddRange(line ?? new byte[24]);
            data.AddRange(Pack((ushort)1));
            data.AddRange(lower ?? Bitmap(mode: 255));
            data.AddRange(upper ?? Bitmap(mode: 255));
            data.AddRange(back ?? Bitmap(mode: 255));
            if (area != null)
            {
                data.AddRange(Pack((ushort)1));
                data.AddRange(area);
            }

            return [.. data];
        }

        public static byte[] Bitmap(int x = 0, int y = 0, int w = 0, int h = 0, int dx = 0, int dy = 0, int bitmap = 0, int mode = 0) =>
            Pack(x, y, w, h, (ushort)dx, (ushort)dy, 0, (byte)bitmap, (byte)mode, (ushort)0);

        public static byte[] Pack(params object[] values)
        {
            var stream = new MemoryStream();
            var writer = new BinaryWriter(stream);
            foreach (var value in values)
            {
                switch (value)
                {
                    case int v: writer.Write(v); break;
                    case short v: writer.Write(v); break;
                    case ushort v: writer.Write(v); break;
                    case byte v: writer.Write(v); break;
                    default: throw new ArgumentException(value.GetType().Name);
                }
            }

            return stream.ToArray();
        }
    }
}
