using System.IO;

namespace funyaStageReader.funya3
{
    /// <summary>ステージファイルを構成するデータ 1 つ分。</summary>
    public sealed class StageChunk
    {
        private readonly byte[] data;

        internal StageChunk(string type, byte[] data)
        {
            Type = type;
            this.data = data;
        }

        /// <summary>データの種類を表す 4 文字の名前 ("TITL" など)。</summary>
        public string Type { get; }

        /// <summary>バイト数。</summary>
        public int Length => data.Length;

        internal byte[] Data => data;

        /// <summary>内容をバイト配列として取り出します。呼び出すたびに新しい配列を返します。</summary>
        public byte[] ToArray() => (byte[])data.Clone();

        /// <summary>内容を読み取り専用のストリームとして開きます。</summary>
        public Stream OpenRead() => new MemoryStream(data, false);

        /// <inheritdoc/>
        public override string ToString() => Type;
    }
}
