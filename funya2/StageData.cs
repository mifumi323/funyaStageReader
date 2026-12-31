using System.Collections.Generic;

namespace funyaStageReader.funya2
{
    /// <summary>ステージファイル 1 つ分のデータ。</summary>
    public sealed class StageData
    {
        internal StageData(string title, MapData map, string script, IReadOnlyList<BitmapResource> bitmapResources, StageArchive archive)
        {
            Title = title;
            Map = map;
            Script = script;
            BitmapResources = bitmapResources;
            Archive = archive;
        }

        /// <summary>
        /// ステージのタイトル。stage.dat がない場合は、ゲームと同じくステージファイルの名前 (拡張子なし) です。
        /// その場合にファイル以外から読み込んでいれば、空文字列です。
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// 線や画像などの配置。配置のデータを持たず、すべてスクリプトで組み立てるステージでは null です。
        /// 配置がある場合も、ゲームではスクリプトによって変更されることがあります。
        /// </summary>
        public MapData Map { get; }

        /// <summary>スクリプト (script.c) のソースコード。</summary>
        public string Script { get; }

        /// <summary>
        /// 開始時に読み込まれる画像の一覧 (resource.dat)。指定のない番号は含みません。
        /// スクリプトの LoadBMP で読み込まれる画像も含みません。
        /// </summary>
        public IReadOnlyList<BitmapResource> BitmapResources { get; }

        /// <summary>ステージファイルに格納されている全ファイル。画像などはここからバイナリとして取り出せます。</summary>
        public StageArchive Archive { get; }
    }
}
