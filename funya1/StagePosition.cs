namespace funyaStageReader.funya1
{
    /// <summary>マップ上の位置をマス単位で表します。左上が (0, 0) です。</summary>
    public readonly struct StagePosition
    {
        /// <summary>位置を作成します。</summary>
        public StagePosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>左端を 0 とする横位置。</summary>
        public int X { get; }

        /// <summary>上端を 0 とする縦位置。</summary>
        public int Y { get; }

        /// <inheritdoc/>
        public override string ToString() => $"({X}, {Y})";
    }
}
