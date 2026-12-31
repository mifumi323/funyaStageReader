namespace funyaStageReader.funya2
{
    /// <summary>背景。画像の一部を敷き詰めて表示します。</summary>
    public sealed class BackgroundData
    {
        internal BackgroundData(int bitmapNumber, int scrollRate, int sourceX, int sourceY, int width, int height)
        {
            BitmapNumber = bitmapNumber;
            ScrollRate = scrollRate;
            SourceX = sourceX;
            SourceY = sourceY;
            Width = width;
            Height = height;
        }

        /// <summary>ビットマップ番号 (0～12)。意味は <see cref="BitmapData.BitmapNumber"/> と同じです。</summary>
        public int BitmapNumber { get; }

        /// <summary>スクロール率 (0～100%)。0 なら固定、100 ならマップと同じ速さで動きます。</summary>
        public int ScrollRate { get; }

        /// <summary>画像から切り取る部分の左端 (ピクセル)。</summary>
        public int SourceX { get; }

        /// <summary>画像から切り取る部分の上端 (ピクセル)。</summary>
        public int SourceY { get; }

        /// <summary>画像から切り取る部分の幅 (ピクセル)。</summary>
        public int Width { get; }

        /// <summary>画像から切り取る部分の高さ (ピクセル)。</summary>
        public int Height { get; }
    }
}
