using System.Collections.Generic;

namespace funyaStageReader.funya2
{
    /// <summary>範囲の種類。</summary>
    public enum AreaKind
    {
        /// <summary>なし (未使用の枠)。</summary>
        None = 0,

        /// <summary>入るとダメージを受ける。</summary>
        Damage = 1,

        /// <summary>入るとダメージを受けて凍る。</summary>
        Ice = 2,

        /// <summary>ワープ。定義だけがあり、ゲームでは何も起こりません。</summary>
        Warp = 3,
    }

    /// <summary>特殊な効果のある範囲。</summary>
    public sealed class AreaData
    {
        internal AreaData(double left, double top, double right, double bottom, AreaKind kind, IReadOnlyList<byte> values, double targetX, double targetY)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
            Kind = kind;
            Values = values;
            TargetX = targetX;
            TargetY = targetY;
        }

        /// <summary>左端の位置 (ピクセル、1/8 刻み)。</summary>
        public double Left { get; }

        /// <summary>上端の位置 (ピクセル、1/8 刻み)。</summary>
        public double Top { get; }

        /// <summary>右端の位置 (ピクセル、1/8 刻み)。</summary>
        public double Right { get; }

        /// <summary>下端の位置 (ピクセル、1/8 刻み)。</summary>
        public double Bottom { get; }

        /// <summary>種類。定義にない値もそのまま返します。</summary>
        public AreaKind Kind { get; }

        /// <summary>種類ごとに意味の変わる 7 個の値。Damage と Ice では [0] がダメージの量です。</summary>
        public IReadOnlyList<byte> Values { get; }

        /// <summary>対象位置の横位置 (ピクセル、1/8 刻み)。</summary>
        public double TargetX { get; }

        /// <summary>対象位置の縦位置 (ピクセル、1/8 刻み)。</summary>
        public double TargetY { get; }
    }
}
