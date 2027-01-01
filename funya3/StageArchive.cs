using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace funyaStageReader.funya3
{
    /// <summary>
    /// ステージファイルの中身を、種類ごとのデータ (チャンク) に分けたもの。
    /// 同じ形式のリプレイファイル (.f3r) も読み込めます。
    /// ステージとして読み込む場合は <see cref="StageReader"/> を使ってください。
    /// </summary>
    public sealed class StageArchive
    {
        private const string Identifier = "funya3s1";
        private const int HeaderSize = 16;
        private const int ChunkHeaderSize = 8;

        private readonly Dictionary<string, StageChunk> chunksByType;

        private StageArchive(List<StageChunk> chunks)
        {
            Chunks = chunks.AsReadOnly();
            chunksByType = chunks.ToDictionary(chunk => chunk.Type, StringComparer.Ordinal);
        }

        /// <summary>データの一覧。ファイルに書かれている順です。</summary>
        public IReadOnlyList<StageChunk> Chunks { get; }

        /// <summary>種類でデータを探します。大文字と小文字を区別します。見つからなければ null を返します。</summary>
        public StageChunk Find(string type)
        {
            return chunksByType.TryGetValue(type, out var chunk) ? chunk : null;
        }

        /// <summary>ファイルを読み込み、データごとに分けます。</summary>
        /// <param name="path">.f3s、.f3d、.f3r ファイルのパス。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        /// <exception cref="IOException">ファイルを読み込めない場合。</exception>
        public static StageArchive Load(string path) => Parse(File.ReadAllBytes(path));

        /// <summary>ストリームから読み込み、データごとに分けます。ストリームは閉じません。</summary>
        /// <param name="stream">.f3s、.f3d、.f3r ファイルの内容。</param>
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

        private static StageArchive Parse(byte[] file)
        {
            if (file.Length < HeaderSize)
            {
                throw new StageFormatException(null, "ヘッダー", "データが途中で終わっています。");
            }

            if (Encoding.ASCII.GetString(file, 0, Identifier.Length) != Identifier)
            {
                throw new StageFormatException(null, "ヘッダー", "ふにゃ3のステージファイルではありません。");
            }

            return new StageArchive(ReadChunks(Extract(file)));
        }

        private static byte[] Extract(byte[] file)
        {
            var size = BitConverter.ToInt32(file, 8);
            var storedSize = BitConverter.ToInt32(file, 12);
            if (size < 0 || storedSize < 0 || size < storedSize)
            {
                throw new StageFormatException(null, "データの大きさ", $"展開後が「{size}」、展開前が「{storedSize}」になっています。");
            }

            if (storedSize > file.Length - HeaderSize)
            {
                throw new StageFormatException(null, "データの大きさ", "データが途中で終わっています。");
            }

            if (size == storedSize)
            {
                var stored = new byte[size];
                Array.Copy(file, HeaderSize, stored, 0, size);
                return stored;
            }

            if (!LzssDecoder.TryDecode(file, HeaderSize, storedSize, size, out var decoded))
            {
                throw new StageFormatException(null, "圧縮データ", "データが途中で終わっています。");
            }

            return decoded;
        }

        private static List<StageChunk> ReadChunks(byte[] data)
        {
            var chunks = new List<StageChunk>();
            var types = new HashSet<string>(StringComparer.Ordinal);
            var index = 0;

            // 末尾に 8 バイト未満の余りがあっても、ゲームと同じく無視する。
            while (data.Length - index >= ChunkHeaderSize)
            {
                var size = BitConverter.ToUInt32(data, index);
                var type = GetTypeName(data, index + 4);
                index += ChunkHeaderSize;
                if (size > data.Length - index)
                {
                    throw new StageFormatException(null, type, "データが途中で終わっています。");
                }

                // ゲームでは、空のデータはないものとして扱われ、同じ種類が複数あれば最初のものが使われる。
                if (size > 0 && types.Add(type))
                {
                    var content = new byte[size];
                    Array.Copy(data, index, content, 0, content.Length);
                    chunks.Add(new StageChunk(type, content));
                }

                index += (int)size;
            }

            return chunks;
        }

        /// <summary>種類の 4 バイトを文字列にします。ASCII 以外でも区別できるよう、1 バイトを 1 文字にします。</summary>
        private static string GetTypeName(byte[] data, int offset)
        {
            return new string(new[] { (char)data[offset], (char)data[offset + 1], (char)data[offset + 2], (char)data[offset + 3] });
        }
    }
}
