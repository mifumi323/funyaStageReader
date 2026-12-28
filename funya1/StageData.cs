using System.Collections.Generic;

namespace funyaStageReader.funya1
{
    /// <summary>ステージファイル 1 つ分のデータ。</summary>
    public sealed class StageData
    {
        internal StageData(int friction, string imageFileName, string imagePath, int restMax, StageColor backgroundColor, IReadOnlyList<MapData> maps, int endingType)
        {
            Friction = friction;
            ImageFileName = imageFileName;
            ImagePath = imagePath;
            RestMax = restMax;
            BackgroundColor = backgroundColor;
            Maps = maps;
            EndingType = endingType;
        }

        /// <summary>摩擦力 (0～100)。範囲外の値は 0 または 100 に丸められます。</summary>
        public int Friction { get; }

        /// <summary>ファイルに書かれているマップチップ画像の名前。指定がなければ空文字列です。</summary>
        public string ImageFileName { get; }

        /// <summary>
        /// ステージファイルのフォルダを基準にしたマップチップ画像のフルパス。
        /// 画像の指定がない場合、パスとして不正な場合、ファイル以外から読み込んだ場合は null です。
        /// ファイルが存在するとは限りません。
        /// </summary>
        public string ImagePath { get; }

        /// <summary>残り人数の初期値 (1 以上)。</summary>
        public int RestMax { get; }

        /// <summary>背景色 (マップの外側の色)。</summary>
        public StageColor BackgroundColor { get; }

        /// <summary>マップの一覧 (1～30 面)。1 面目が Maps[0] です。</summary>
        public IReadOnlyList<MapData> Maps { get; }

        /// <summary>
        /// 全面クリア時の演出の種類。0 (ファイル上は通常 "End") は通常のオールクリア、
        /// 1 と 2 は特別な演出です。それ以外の値もそのまま返しますが、ゲームでは 0 と同じ扱いです。
        /// </summary>
        public int EndingType { get; }
    }
}
