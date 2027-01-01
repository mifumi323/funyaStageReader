using System.Collections.Generic;

namespace funyaStageReader.funya3
{
    /// <summary>1 面分のマップ。</summary>
    public sealed class MapData
    {
        internal MapData(string title, LayerData lower, LayerData middle, LayerData upper, StagePosition? start, IReadOnlyList<MapObject> objects)
        {
            Title = title;
            Lower = lower;
            Middle = middle;
            Upper = upper;
            Start = start;
            Objects = objects;
        }

        /// <summary>マップのタイトル。なければ空文字列です。改行は "\n" という 2 文字で表されます。</summary>
        public string Title { get; }

        /// <summary>下層 (背景)。なければ null です。</summary>
        public LayerData Lower { get; }

        /// <summary>
        /// 中層。地形になる層で、当たり判定があります。チップ番号は 0～239 です。
        /// ふにゃや <see cref="Objects"/> が配置されているマスは、ゲームと同じく 0 になります。
        /// </summary>
        public LayerData Middle { get; }

        /// <summary>上層 (前景)。なければ null です。</summary>
        public LayerData Upper { get; }

        /// <summary>ふにゃのスタート位置。複数あれば、ゲームと同じく最初 (最も上、その中で最も左) のものです。なければ null です。</summary>
        public StagePosition? Start { get; }

        /// <summary>バナナや敵などの配置。上の行から順に、同じ行では左から順に並びます。</summary>
        public IReadOnlyList<MapObject> Objects { get; }
    }
}
