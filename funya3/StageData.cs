using System.Collections.Generic;

namespace funyaStageReader.funya3
{
    /// <summary>ステージファイル 1 つ分のデータ。</summary>
    public sealed class StageData
    {
        internal StageData(
            string title,
            string author,
            string description,
            string endingMessage,
            int restMax,
            int penalty,
            MapChipData lowerChip,
            MapChipData middleChip,
            MapChipData upperChip,
            IReadOnlyList<HitData> hits,
            IReadOnlyList<MapData> maps,
            StageArchive archive)
        {
            Title = title;
            Author = author;
            Description = description;
            EndingMessage = endingMessage;
            RestMax = restMax;
            Penalty = penalty;
            LowerChip = lowerChip;
            MiddleChip = middleChip;
            UpperChip = upperChip;
            Hits = hits;
            Maps = maps;
            Archive = archive;
        }

        /// <summary>
        /// ステージのタイトル。書かれていない場合は、ゲームと同じくステージファイルの名前 (拡張子つき) です。
        /// その場合にファイル以外から読み込んでいれば、空文字列です。
        /// </summary>
        public string Title { get; }

        /// <summary>作者。なければ空文字列です。</summary>
        public string Author { get; }

        /// <summary>ステージの説明。なければ空文字列です。</summary>
        public string Description { get; }

        /// <summary>全面クリア時のメッセージ。なければ空文字列です。</summary>
        public string EndingMessage { get; }

        /// <summary>残り人数の初期値。書かれていない場合は 4 です。</summary>
        public int RestMax { get; }

        /// <summary>続きから始めるために必要なバナナの数。書かれていない場合は 100 です。</summary>
        public int Penalty { get; }

        /// <summary>下層のマップチップ画像。指定がなければ null です。</summary>
        public MapChipData LowerChip { get; }

        /// <summary>中層のマップチップ画像。指定がなければ null です。</summary>
        public MapChipData MiddleChip { get; }

        /// <summary>上層のマップチップ画像。指定がなければ null です。</summary>
        public MapChipData UpperChip { get; }

        /// <summary>中層のチップごとの当たり判定。添字がチップ番号で、必ず 240 個です。書かれていないチップは、ゲームの標準の値です。</summary>
        public IReadOnlyList<HitData> Hits { get; }

        /// <summary>マップの一覧。1 面目が Maps[0] です。</summary>
        public IReadOnlyList<MapData> Maps { get; }

        /// <summary>ステージファイルを構成する全データ。</summary>
        public StageArchive Archive { get; }
    }
}
