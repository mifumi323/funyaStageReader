using System;
using System.Collections.Generic;
using System.IO;

namespace funyaStageReader.funya3
{
    /// <summary>ふにゃ 3 (ふにゃさん) のステージファイル (.f3s、.f3d) を読み込みます。</summary>
    public static class StageReader
    {
        private const int HitCount = 240;
        private const int DefaultMapCount = 1;
        private const int DefaultRestMax = 4;
        private const int DefaultPenalty = 100;

        private const byte FirstObjectCode = 0xF0;
        private const byte StartCode = 0xF0;
        private const byte UnusedCode = 0xFF;

        /// <summary>ステージファイルを読み込みます。</summary>
        /// <param name="path">.f3s または .f3d ファイルのパス。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        /// <exception cref="IOException">ファイルを読み込めない場合。</exception>
        public static StageData Load(string path) => Parse(StageArchive.Load(path), Path.GetFileName(path));

        /// <summary>ストリームからステージを読み込みます。ストリームは閉じません。</summary>
        /// <param name="stream">.f3s または .f3d ファイルの内容。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        public static StageData Load(Stream stream) => Parse(StageArchive.Load(stream), "");

        /// <summary>
        /// ステージファイルを読み込みます。内容が不正な場合は false を返します。
        /// ファイルが見つからないなど、読み込み自体に失敗した場合は <see cref="Load(string)"/> と同じ例外が発生します。
        /// </summary>
        /// <param name="path">.f3s または .f3d ファイルのパス。</param>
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
        /// <param name="stream">.f3s または .f3d ファイルの内容。</param>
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

        private static StageData Parse(StageArchive archive, string fileName)
        {
            var mapCount = archive.Find("STGC")?.Data[0] ?? DefaultMapCount;
            var maps = new MapData[mapCount];
            for (var i = 0; i < maps.Length; i++)
            {
                maps[i] = ReadMap(archive, i);
            }

            return new StageData(
                ReadText(archive, "TITL", fileName),
                ReadText(archive, "AUTH"),
                ReadText(archive, "DESC"),
                ReadText(archive, "ENDM"),
                archive.Find("REST")?.Data[0] ?? DefaultRestMax,
                ReadPenalty(archive),
                ReadMapChip(archive, 0),
                ReadMapChip(archive, 1),
                ReadMapChip(archive, 2),
                ReadHits(archive),
                Array.AsReadOnly(maps),
                archive);
        }

        private static string ReadText(StageArchive archive, string type, string defaultText = "")
        {
            var chunk = archive.Find(type);
            return chunk == null ? defaultText : ShiftJis.GetNullTerminatedString(chunk.Data, 0, chunk.Length);
        }

        private static int ReadPenalty(StageArchive archive)
        {
            var chunk = archive.Find("PNLT");
            if (chunk == null)
            {
                return DefaultPenalty;
            }

            if (chunk.Length < 2)
            {
                throw new StageFormatException(null, "ペナルティ", "データが途中で終わっています。");
            }

            return BitConverter.ToUInt16(chunk.Data, 0);
        }

        private static MapChipData ReadMapChip(StageArchive archive, int level)
        {
            var fileName = ReadText(archive, $"MCF{level}");
            var image = archive.Find($"MCD{level}");
            return fileName.Length == 0 && image == null ? null : new MapChipData(fileName, image);
        }

        private static IReadOnlyList<HitData> ReadHits(StageArchive archive)
        {
            var data = archive.Find("HITS")?.Data ?? Array.Empty<byte>();
            var hits = new HitData[HitCount];
            for (var i = 0; i < hits.Length; i++)
            {
                hits[i] = new HitData(i < data.Length ? data[i] : GetDefaultHit(i));
            }

            return Array.AsReadOnly(hits);
        }

        /// <summary>画像の左端の列は空間、その隣の列はブロック、残りはトゲというのが標準の当たり判定。</summary>
        private static byte GetDefaultHit(int tile)
        {
            switch (tile % 16)
            {
                case 0: return 0x00;
                case 1: return 0x0F;
                default: return 0x10;
            }
        }

        private static MapData ReadMap(StageArchive archive, int index)
        {
            var suffix = index.ToString("X2");
            var lower = ReadLayer(archive, "M0" + suffix, index, "下層マップ");
            var middle = ReadLayer(archive, "M1" + suffix, index, "中層マップ");
            var upper = ReadLayer(archive, "M2" + suffix, index, "上層マップ");
            if (middle == null)
            {
                throw new StageFormatException(index + 1, "中層マップ", "データがありません。");
            }

            var objects = ExtractObjects(middle, out var start);
            return new MapData(
                ReadText(archive, "TL" + suffix),
                lower == null ? null : new LayerData(lower),
                new LayerData(middle),
                upper == null ? null : new LayerData(upper),
                start,
                objects);
        }

        private static byte[,] ReadLayer(StageArchive archive, string type, int index, string itemName)
        {
            var data = archive.Find(type)?.Data;
            if (data == null)
            {
                return null;
            }

            if (data.Length < 2 || data.Length - 2 < data[0] * data[1])
            {
                throw new StageFormatException(index + 1, itemName, "データが途中で終わっています。");
            }

            var tiles = new byte[data[0], data[1]];
            var position = 2;
            for (var y = 0; y < tiles.GetLength(1); y++)
            {
                for (var x = 0; x < tiles.GetLength(0); x++)
                {
                    tiles[x, y] = data[position++];
                }
            }

            return tiles;
        }

        /// <summary>中層からふにゃや敵などの配置を取り出し、そのマスのチップ番号を 0 にします。</summary>
        private static IReadOnlyList<MapObject> ExtractObjects(byte[,] tiles, out StagePosition? start)
        {
            start = null;
            var objects = new List<MapObject>();
            for (var y = 0; y < tiles.GetLength(1); y++)
            {
                for (var x = 0; x < tiles.GetLength(0); x++)
                {
                    var code = tiles[x, y];
                    if (code < FirstObjectCode)
                    {
                        continue;
                    }

                    tiles[x, y] = 0;
                    var position = new StagePosition(x, y);
                    if (code == StartCode)
                    {
                        start = start ?? position;
                    }
                    else if (code != UnusedCode)
                    {
                        objects.Add(new MapObject((MapObjectKind)code, position));
                    }
                }
            }

            return objects.AsReadOnly();
        }
    }
}
