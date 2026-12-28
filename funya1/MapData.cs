using System.Collections.Generic;

namespace funyaStageReader.funya1
{
    /// <summary>1 面分のマップ。</summary>
    public sealed class MapData
    {
        private readonly int[,] tiles;

        internal MapData(string title, StagePosition start, IReadOnlyList<StagePosition> bananas, int[,] tiles)
        {
            Title = title;
            Start = start;
            Bananas = bananas;
            this.tiles = tiles;
        }

        /// <summary>マップのタイトル。</summary>
        public string Title { get; }

        /// <summary>横のマス数 (3～40)。ファイルに書かれている値 (右端の番号) より 1 大きくなります。</summary>
        public int Width => tiles.GetLength(0);

        /// <summary>縦のマス数 (3～40)。ファイルに書かれている値 (下端の番号) より 1 大きくなります。</summary>
        public int Height => tiles.GetLength(1);

        /// <summary>ふにゃのスタート位置。</summary>
        public StagePosition Start { get; }

        /// <summary>バナナの位置 (1～5 個)。マップの範囲外を指していることもあります。</summary>
        public IReadOnlyList<StagePosition> Bananas { get; }

        /// <summary>
        /// 指定したマスのチップ番号 (0～9) を取得します。
        /// 0 は通行可能、1 はブロック、2 以上はトゲです。
        /// </summary>
        /// <param name="x">横位置 (0 以上 <see cref="Width"/> 未満)。</param>
        /// <param name="y">縦位置 (0 以上 <see cref="Height"/> 未満)。</param>
        /// <exception cref="System.IndexOutOfRangeException">マップの範囲外を指定した場合。</exception>
        public int this[int x, int y] => tiles[x, y];

        /// <summary>全マスのチップ番号を [x, y] の配列に複製して返します。</summary>
        public int[,] ToArray() => (int[,])tiles.Clone();
    }
}
