using System;
using System.IO;
using System.Text;

namespace funyaStageReader.funya1
{
    /// <summary>ふにゃ 1 のステージファイル (.stg) を読み込みます。</summary>
    public static class StageReader
    {
        private const int MaxMapCount = 30;
        private const int MaxBananaCount = 5;
        private const int MinMapEdge = 2;
        private const int MaxMapEdge = 39;

        // 利用側で Encoding.RegisterProvider を呼ばなくても Shift_JIS を使えるようにする。
        private static readonly Encoding ShiftJis =
            CodePagesEncodingProvider.Instance.GetEncoding(932) ?? Encoding.GetEncoding(932);

        /// <summary>ステージファイルを読み込みます。</summary>
        /// <param name="path">.stg ファイルのパス。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        /// <exception cref="IOException">ファイルを読み込めない場合。</exception>
        public static StageData Load(string path)
        {
            var fullPath = Path.GetFullPath(path);
            return ParseCore(File.ReadAllText(fullPath, ShiftJis), Path.GetDirectoryName(fullPath));
        }

        /// <summary>ストリームからステージを読み込みます。ストリームは閉じません。</summary>
        /// <param name="stream">.stg ファイルの内容 (Shift_JIS)。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        public static StageData Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using (var reader = new StreamReader(stream, ShiftJis, true, 1024, true))
            {
                return ParseCore(reader.ReadToEnd(), null);
            }
        }

        /// <summary>
        /// ステージファイルを読み込みます。内容が不正な場合は false を返します。
        /// ファイルが見つからないなど、読み込み自体に失敗した場合は <see cref="Load(string)"/> と同じ例外が発生します。
        /// </summary>
        /// <param name="path">.stg ファイルのパス。</param>
        /// <param name="stage">読み込んだステージ。失敗した場合は null。</param>
        public static bool TryLoad(string path, out StageData stage)
        {
            try
            {
                stage = Load(path);
                return true;
            }
            catch (StageFormatException)
            {
                stage = null;
                return false;
            }
        }

        /// <summary>
        /// ストリームからステージを読み込みます。内容が不正な場合は false を返します。ストリームは閉じません。
        /// </summary>
        /// <param name="stream">.stg ファイルの内容 (Shift_JIS)。</param>
        /// <param name="stage">読み込んだステージ。失敗した場合は null。</param>
        public static bool TryLoad(Stream stream, out StageData stage)
        {
            try
            {
                stage = Load(stream);
                return true;
            }
            catch (StageFormatException)
            {
                stage = null;
                return false;
            }
        }

        private static StageData ParseCore(string text, string directory)
        {
            var reader = new Vb6TextReader(text);
            var friction = Math.Max(0, Math.Min(100, ReadInt(reader, null, "摩擦力")));
            var imageFileName = ReadString(reader, null, "画像ファイル名");
            var mapCount = ReadInt(reader, null, "マップ数", 1, MaxMapCount);
            var restMax = ReadInt(reader, null, "残り人数", 1, int.MaxValue);
            var backgroundColor = StageColor.FromVb6(ReadInt(reader, null, "背景色"));

            var maps = new MapData[mapCount];
            for (var i = 0; i < maps.Length; i++)
            {
                maps[i] = ReadMap(reader, i + 1);
            }

            var endingType = ReadInt(reader, null, "エンディング");
            return new StageData(
                friction,
                imageFileName,
                GetImagePath(directory, imageFileName),
                restMax,
                backgroundColor,
                Array.AsReadOnly(maps),
                endingType);
        }

        private static MapData ReadMap(Vb6TextReader reader, int mapNumber)
        {
            var title = ReadString(reader, mapNumber, "タイトル");

            // ファイルに書かれているのはマス数ではなく、右端と下端の番号。
            var maxX = ReadInt(reader, mapNumber, "幅", MinMapEdge, MaxMapEdge);
            var maxY = ReadInt(reader, mapNumber, "高さ", MinMapEdge, MaxMapEdge);
            var startX = ReadInt(reader, mapNumber, "スタート位置X", 1, maxX - 1);
            var startY = ReadInt(reader, mapNumber, "スタート位置Y", 1, maxY - 1);

            var bananas = new StagePosition[ReadInt(reader, mapNumber, "バナナの数", 1, MaxBananaCount)];
            for (var i = 0; i < bananas.Length; i++)
            {
                var x = ReadInt(reader, mapNumber, $"バナナ{i + 1}の位置X");
                var y = ReadInt(reader, mapNumber, $"バナナ{i + 1}の位置Y");
                bananas[i] = new StagePosition(x, y);
            }

            var tiles = new int[maxX + 1, maxY + 1];
            for (var y = 0; y <= maxY; y++)
            {
                var line = ReadString(reader, mapNumber, $"地形の{y + 1}行目");

                // 行が短ければ残りは 0 のまま。マップの幅を超えた部分は無視する。
                for (var x = 0; x < line.Length && x <= maxX; x++)
                {
                    var c = line[x];
                    tiles[x, y] = c >= '0' && c <= '9' ? c - '0' : 0;
                }
            }

            return new MapData(title, new StagePosition(startX, startY), Array.AsReadOnly(bananas), tiles);
        }

        private static string ReadString(Vb6TextReader reader, int? mapNumber, string itemName)
        {
            if (!reader.TryReadString(out var value))
            {
                throw new StageFormatException(mapNumber, itemName, "データが途中で終わっています。");
            }

            return value;
        }

        private static int ReadInt(Vb6TextReader reader, int? mapNumber, string itemName, int min = int.MinValue, int max = int.MaxValue)
        {
            var text = ReadString(reader, mapNumber, itemName);
            var value = Vb6TextReader.ToInt(text);
            if (value < min || max < value)
            {
                var range = max == int.MaxValue ? $"{min}以上" : $"{min}～{max}";
                throw new StageFormatException(mapNumber, itemName, $"{range}である必要がありますが、「{text}」です。");
            }

            return value;
        }

        private static string GetImagePath(string directory, string imageFileName)
        {
            if (directory == null || string.IsNullOrWhiteSpace(imageFileName))
            {
                return null;
            }

            try
            {
                return Path.GetFullPath(Path.Combine(directory, imageFileName));
            }
            catch (Exception e) when (e is ArgumentException || e is NotSupportedException || e is PathTooLongException)
            {
                return null;
            }
        }
    }
}
