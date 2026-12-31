using System.IO;

namespace funyaStageReader.funya2
{
    /// <summary>.f2s ファイルに格納されているファイル 1 つ分。内容は展開済みです。</summary>
    public sealed class ArchiveFile
    {
        private readonly byte[] data;

        internal ArchiveFile(string name, byte[] data)
        {
            Name = name;
            this.data = data;
        }

        /// <summary>ファイル名。</summary>
        public string Name { get; }

        /// <summary>展開後のバイト数。</summary>
        public int Length => data.Length;

        internal byte[] Data => data;

        /// <summary>内容をバイト配列として取り出します。呼び出すたびに新しい配列を返します。</summary>
        public byte[] ToArray() => (byte[])data.Clone();

        /// <summary>内容を読み取り専用のストリームとして開きます。</summary>
        public Stream OpenRead() => new MemoryStream(data, false);

        /// <summary>内容を Shift_JIS のテキストとして取り出します。</summary>
        public string ReadAllText() => ShiftJis.GetString(data);

        /// <inheritdoc/>
        public override string ToString() => Name;
    }
}
