using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace funyaStageReader.funya2
{
    /// <summary>
    /// .f2s ファイルの中身。複数のファイルを 1 つにまとめたアーカイブです。
    /// ステージとして読み込む場合は <see cref="StageReader"/> を使ってください。
    /// </summary>
    public sealed class StageArchive
    {
        private const int HeaderSize = 12;
        private const int NameSize = 32;

        private StageArchive(IReadOnlyList<ArchiveFile> files)
        {
            Files = files;
        }

        /// <summary>格納されているファイルの一覧。</summary>
        public IReadOnlyList<ArchiveFile> Files { get; }

        /// <summary>名前でファイルを探します。大文字と小文字は区別しません。見つからなければ null を返します。</summary>
        public ArchiveFile Find(string name)
        {
            return Files.FirstOrDefault(file => string.Equals(file.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>.f2s ファイルを読み込み、格納されているファイルをすべて展開します。</summary>
        /// <param name="path">.f2s ファイルのパス。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        /// <exception cref="IOException">ファイルを読み込めない場合。</exception>
        public static StageArchive Load(string path) => Parse(File.ReadAllBytes(path));

        /// <summary>ストリームから読み込み、格納されているファイルをすべて展開します。ストリームは閉じません。</summary>
        /// <param name="stream">.f2s ファイルの内容。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        public static StageArchive Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using (var buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);
                return Parse(buffer.ToArray());
            }
        }

        private static StageArchive Parse(byte[] data)
        {
            if (data.Length < HeaderSize)
            {
                throw new StageFormatException(null, "ヘッダー", "データが途中で終わっています。");
            }

            bool canCompress;
            switch (Encoding.ASCII.GetString(data, 0, 8))
            {
                case "fny2pkEx":
                case "yanepkEx":
                    canCompress = true;
                    break;
                case "funya2pk":
                case "yanepack":
                    canCompress = false;
                    break;
                default:
                    throw new StageFormatException(null, "ヘッダー", "ふにゃ2のステージファイルではありません。");
            }

            var count = BitConverter.ToUInt32(data, 8);
            var entrySize = NameSize + (canCompress ? 12 : 8);
            if (count > (data.Length - HeaderSize) / entrySize)
            {
                throw new StageFormatException(null, "格納ファイル数", $"「{count}」個分の情報がありません。");
            }

            var files = new ArchiveFile[count];
            for (var i = 0; i < files.Length; i++)
            {
                var offset = HeaderSize + i * entrySize;
                var name = ShiftJis.GetNullTerminatedString(data, offset, NameSize);
                var start = BitConverter.ToUInt32(data, offset + NameSize);
                var size = BitConverter.ToUInt32(data, offset + NameSize + 4);
                var storedSize = canCompress ? BitConverter.ToUInt32(data, offset + NameSize + 8) : size;
                files[i] = new ArchiveFile(name, Decrypt(Extract(data, name, start, size, storedSize)));
            }

            return new StageArchive(Array.AsReadOnly(files));
        }

        private static byte[] Extract(byte[] data, string name, uint start, uint size, uint storedSize)
        {
            if ((long)start + storedSize > data.Length)
            {
                throw new StageFormatException(name, "格納位置", "ファイルの範囲外を指しています。");
            }

            // 圧縮しても小さくならなかったファイルは、そのまま格納されている。
            if (size == storedSize)
            {
                var stored = new byte[size];
                Array.Copy(data, start, stored, 0, size);
                return stored;
            }

            if (size > int.MaxValue || !LzssDecoder.TryDecode(data, (int)start, (int)storedSize, (int)size, out var decoded))
            {
                throw new StageFormatException(name, "圧縮データ", "データが途中で終わっています。");
            }

            return decoded;
        }

        /// <summary>"YPK1" で始まる簡易暗号化されたデータを元に戻します。それ以外はそのまま返します。</summary>
        private static byte[] Decrypt(byte[] data)
        {
            if (data.Length < 4 || Encoding.ASCII.GetString(data, 0, 4) != "YPK1")
            {
                return data;
            }

            var result = new byte[data.Length - 4];
            for (var i = 0; i < result.Length; i++)
            {
                var value = data[i + 4];
                result[i] = (byte)(((value << 4) | (value >> 4)) ^ 0xCC);
            }

            return result;
        }
    }
}
