using System;

namespace funyaStageReader.funya2
{
    /// <summary>線の性質。</summary>
    [Flags]
    public enum LineAttributes
    {
        /// <summary>なし。</summary>
        None = 0,

        /// <summary>表示される。</summary>
        Visible = 1,

        /// <summary>上から通り抜けられない (床になる)。</summary>
        BlocksFromTop = 2,

        /// <summary>下から通り抜けられない (天井になる)。</summary>
        BlocksFromBottom = 4,

        /// <summary>左から通り抜けられない。</summary>
        BlocksFromLeft = 8,

        /// <summary>右から通り抜けられない。</summary>
        BlocksFromRight = 16,

        /// <summary>ジャンプ禁止床。</summary>
        NoJump = 32,

        /// <summary>安全床。乗っている間は攻撃できず、攻撃も受けません。</summary>
        Safety = 64,
    }

    /// <summary>床や壁になる線。</summary>
    public sealed class LineData
    {
        internal LineData(double x1, double y1, double x2, double y2, LineAttributes attributes, StageColor color)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
            Attributes = attributes;
            Color = color;
        }

        /// <summary>始点の横位置 (ピクセル、1/8 刻み)。</summary>
        public double X1 { get; }

        /// <summary>始点の縦位置 (ピクセル、1/8 刻み)。</summary>
        public double Y1 { get; }

        /// <summary>終点の横位置 (ピクセル、1/8 刻み)。</summary>
        public double X2 { get; }

        /// <summary>終点の縦位置 (ピクセル、1/8 刻み)。</summary>
        public double Y2 { get; }

        /// <summary>性質。None なら表示も当たり判定もありません。</summary>
        public LineAttributes Attributes { get; }

        /// <summary>表示するときの色。</summary>
        public StageColor Color { get; }
    }
}
