namespace funyaStageReader.funya3
{
    /// <summary>
    /// マップの層 1 枚分。各マスはチップ番号で、下位 4 ビットがマップチップ画像の中での列、上位 4 ビットが行を表します。
    /// チップの大きさは 32x32 ピクセルです。
    /// </summary>
    public sealed class LayerData
    {
        private readonly byte[,] tiles;

        internal LayerData(byte[,] tiles)
        {
            this.tiles = tiles;
        }

        /// <summary>横のマス数 (0～255)。</summary>
        public int Width => tiles.GetLength(0);

        /// <summary>縦のマス数 (0～255)。</summary>
        public int Height => tiles.GetLength(1);

        /// <summary>指定したマスのチップ番号を取得します。</summary>
        /// <param name="x">横位置 (0 以上 <see cref="Width"/> 未満)。</param>
        /// <param name="y">縦位置 (0 以上 <see cref="Height"/> 未満)。</param>
        /// <exception cref="System.IndexOutOfRangeException">マップの範囲外を指定した場合。</exception>
        public byte this[int x, int y] => tiles[x, y];

        /// <summary>全マスのチップ番号を [x, y] の配列に複製して返します。</summary>
        public byte[,] ToArray() => (byte[,])tiles.Clone();
    }
}
