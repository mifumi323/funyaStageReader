using System.Collections.Generic;

namespace funyaStageReader.funya2
{
    /// <summary>ステージの配置。座標はすべてピクセル単位で、左上が (0, 0) です。</summary>
    public sealed class MapData
    {
        internal MapData(
            int width,
            int height,
            IReadOnlyList<CharacterData> characters,
            IReadOnlyList<LineData> lines,
            IReadOnlyList<BitmapData> lowerBitmaps,
            IReadOnlyList<BitmapData> upperBitmaps,
            BackgroundData background,
            IReadOnlyList<AreaData> areas)
        {
            Width = width;
            Height = height;
            Characters = characters;
            Lines = lines;
            LowerBitmaps = lowerBitmaps;
            UpperBitmaps = upperBitmaps;
            Background = background;
            Areas = areas;
        }

        /// <summary>幅 (ピクセル)。</summary>
        public int Width { get; }

        /// <summary>高さ (ピクセル)。</summary>
        public int Height { get; }

        /// <summary>キャラクターの初期状態。必ず 2 人分で、[0] が左側、[1] が右側のプレイヤーです。</summary>
        public IReadOnlyList<CharacterData> Characters { get; }

        /// <summary>床や壁になる線。添字がスクリプトでの線の番号です。未使用の線も含みます。</summary>
        public IReadOnlyList<LineData> Lines { get; }

        /// <summary>キャラクターより奥に表示される画像。添字がスクリプトでの番号です。未使用の枠も含みます。</summary>
        public IReadOnlyList<BitmapData> LowerBitmaps { get; }

        /// <summary>
        /// キャラクターより手前に表示される画像。スクリプトでの番号は、添字に LowerBitmaps.Count を足したものです。
        /// 未使用の枠も含みます。
        /// </summary>
        public IReadOnlyList<BitmapData> UpperBitmaps { get; }

        /// <summary>背景。表示されない設定なら null です。</summary>
        public BackgroundData Background { get; }

        /// <summary>特殊な効果のある範囲。未使用の枠も含みます。</summary>
        public IReadOnlyList<AreaData> Areas { get; }
    }
}
