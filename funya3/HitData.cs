using System;

namespace funyaStageReader.funya3
{
    /// <summary>当たり判定。</summary>
    [Flags]
    public enum HitAttributes
    {
        /// <summary>なし。</summary>
        None = 0,

        /// <summary>上から通り抜けられない (床になる)。</summary>
        BlocksFromTop = 1,

        /// <summary>下から通り抜けられない (天井になる)。</summary>
        BlocksFromBottom = 2,

        /// <summary>左から通り抜けられない。</summary>
        BlocksFromLeft = 4,

        /// <summary>右から通り抜けられない。</summary>
        BlocksFromRight = 8,

        /// <summary>触れるとミスになる。</summary>
        Death = 16,
    }

    /// <summary>チップ 1 種類分の当たり判定と摩擦。</summary>
    public readonly struct HitData
    {
        private const int AttributesMask = 0x1F;
        private const int FrictionShift = 5;

        private static readonly double[] Frictions = { 0.10, 0.00, 0.02, 0.05, 0.07, 0.15, 0.20, 1.00 };

        internal HitData(byte value)
        {
            Value = value;
        }

        /// <summary>ファイルに書かれている値。</summary>
        public byte Value { get; }

        /// <summary>当たり判定。</summary>
        public HitAttributes Attributes => (HitAttributes)(Value & AttributesMask);

        /// <summary>摩擦。0 (摩擦なし) ～ 1 (全く滑らない) で、普通の床は 0.1 です。</summary>
        public double Friction => Frictions[Value >> FrictionShift];

        /// <inheritdoc/>
        public override string ToString() => $"{Attributes}, {Friction}";
    }
}
