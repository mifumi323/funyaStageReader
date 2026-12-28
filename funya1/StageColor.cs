namespace funyaStageReader.funya1
{
    /// <summary>RGB 各 8 ビットの色。</summary>
    public readonly struct StageColor
    {
        /// <summary>色を作成します。</summary>
        public StageColor(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }

        /// <summary>赤。</summary>
        public byte R { get; }

        /// <summary>緑。</summary>
        public byte G { get; }

        /// <summary>青。</summary>
        public byte B { get; }

        /// <summary>VB6 形式 (0xBBGGRR) の整数から色を作成します。</summary>
        internal static StageColor FromVb6(int value)
        {
            return new StageColor((byte)(value & 0xFF), (byte)((value >> 8) & 0xFF), (byte)((value >> 16) & 0xFF));
        }

        /// <inheritdoc/>
        public override string ToString() => $"#{R:X2}{G:X2}{B:X2}";
    }
}
