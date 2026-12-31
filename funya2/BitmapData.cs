namespace funyaStageReader.funya2
{
    /// <summary>画像の枠に表示するものの種類。</summary>
    public enum BitmapKind
    {
        /// <summary>何も表示しない (未使用の枠)。大きさが 0 の場合も含みます。</summary>
        None,

        /// <summary>画像をそのまま表示する。</summary>
        Normal,

        /// <summary>画像を透過色つきで表示する。</summary>
        Transparent,

        /// <summary>画像を AND 合成する。</summary>
        And,

        /// <summary>画像を OR 合成する。</summary>
        Or,

        /// <summary>長方形の枠線。</summary>
        Rectangle,

        /// <summary>塗りつぶした長方形。</summary>
        FilledRectangle,

        /// <summary>(X, Y) から (EndX, EndY) への直線。当たり判定はありません。</summary>
        Line,
    }

    /// <summary>マップ上に表示する画像。長方形や直線の場合もあります。</summary>
    public sealed class BitmapData
    {
        internal BitmapData(BitmapKind kind, int mode, int x, int y, int endX, int endY, int bitmapNumber, int sourceX, int sourceY, StageColor color)
        {
            Kind = kind;
            Mode = mode;
            X = x;
            Y = y;
            EndX = endX;
            EndY = endY;
            BitmapNumber = bitmapNumber;
            SourceX = sourceX;
            SourceY = sourceY;
            Color = color;
        }

        /// <summary>表示するものの種類。</summary>
        public BitmapKind Kind { get; }

        /// <summary>ファイルに書かれている表示方法の値。<see cref="Kind"/> の元になる値です。</summary>
        public int Mode { get; }

        /// <summary>左端の位置 (ピクセル)。直線の場合は始点です。</summary>
        public int X { get; }

        /// <summary>上端の位置 (ピクセル)。直線の場合は始点です。</summary>
        public int Y { get; }

        /// <summary>右端の位置 (ピクセル)。直線の場合は終点で、X より小さいこともあります。</summary>
        public int EndX { get; }

        /// <summary>下端の位置 (ピクセル)。直線の場合は終点で、Y より小さいこともあります。</summary>
        public int EndY { get; }

        /// <summary>幅 (ピクセル)。EndX - X です。</summary>
        public int Width => unchecked(EndX - X);

        /// <summary>高さ (ピクセル)。EndY - Y です。</summary>
        public int Height => unchecked(EndY - Y);

        /// <summary>
        /// ビットマップ番号。0～9 はステージの画像、10～12 はゲーム共通の画像
        /// (script.f2s の funya.bmp、funya2.bmp、effect.bmp) です。長方形と直線では意味を持ちません。
        /// </summary>
        public int BitmapNumber { get; }

        /// <summary>画像から切り取る部分の左端 (ピクセル)。大きさは Width と同じです。長方形と直線では意味を持ちません。</summary>
        public int SourceX { get; }

        /// <summary>画像から切り取る部分の上端 (ピクセル)。大きさは Height と同じです。長方形と直線では意味を持ちません。</summary>
        public int SourceY { get; }

        /// <summary>長方形と直線の色。画像では意味を持ちません。</summary>
        public StageColor Color { get; }
    }
}
