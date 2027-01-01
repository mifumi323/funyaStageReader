using System.IO;

namespace funyaStageReader.funya3
{
    /// <summary>層 1 枚分のマップチップ画像。</summary>
    public sealed class MapChipData
    {
        private readonly StageChunk image;

        internal MapChipData(string fileName, StageChunk image)
        {
            FileName = fileName;
            this.image = image;
        }

        /// <summary>元の画像ファイルの名前。なければ空文字列です。</summary>
        public string FileName { get; }

        /// <summary>画像がステージファイルに格納されているかどうか。</summary>
        public bool HasImage => image != null;

        /// <summary>
        /// 格納されている画像ファイルの内容を、バイト配列として取り出します。BMP や GIF などの形式です。
        /// 呼び出すたびに新しい配列を返します。格納されていなければ null です。
        /// </summary>
        public byte[] ToArray() => image?.ToArray();

        /// <summary>格納されている画像ファイルの内容を、読み取り専用のストリームとして開きます。格納されていなければ null です。</summary>
        public Stream OpenRead() => image?.OpenRead();
    }
}
