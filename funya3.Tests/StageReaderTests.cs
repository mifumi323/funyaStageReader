using System;
using System.IO;
using System.Linq;
using Xunit;
using static funyaStageReader.funya3.Tests.StageFileBuilder;

namespace funyaStageReader.funya3.Tests
{
    public class StageReaderTests
    {
        private static string SamplePath(string name) => Path.Combine(AppContext.BaseDirectory, "Samples", name);

        [Theory]
        [InlineData("0.f3s", "標準ステージ", "", "まずはこのステージのクリアを目指してみましょう。", "おめでとう！きみはすごい！", 8, 50, 16)]
        [InlineData("ice.f3s", "氷のステージ", "ときお", "がんばりました", "お見事！！", 3, 333, 1)]
        [InlineData("rizamohya.f3s", "りざもひゃ", "", "", "", 4, 100, 9)]
        public void サンプルを読み込める(string file, string title, string author, string description, string ending, int restMax, int penalty, int mapCount)
        {
            var stage = StageReader.Load(SamplePath(file));

            Assert.Equal((title, author, description, ending), (stage.Title, stage.Author, stage.Description, stage.EndingMessage));
            Assert.Equal((restMax, penalty, mapCount), (stage.RestMax, stage.Penalty, stage.Maps.Count));
            Assert.All(stage.Maps, map =>
            {
                Assert.NotNull(map.Start);
                Assert.NotNull(map.Lower);
                Assert.NotNull(map.Upper);
                Assert.Contains(map.Objects, x => x.Kind == MapObjectKind.Banana);
            });
        }

        [Fact]
        public void 面ごとのデータを読み込める()
        {
            var maps = StageReader.Load(SamplePath("0.f3s")).Maps;

            Assert.Equal("入り口", maps[0].Title);
            Assert.Equal((16, 12), (maps[0].Lower.Width, maps[0].Lower.Height));
            Assert.Equal((20, 14), (maps[0].Middle.Width, maps[0].Middle.Height));
            Assert.Equal(@"雨ニモ負ケル\n 風ニモ負ケル", maps[8].Title);
            Assert.Equal("原点回帰", maps[10].Title);
            Assert.Equal("それではごきげんよう", maps[15].Title);
            Assert.Equal((10, 50), (maps[15].Middle.Width, maps[15].Middle.Height));
            Assert.Equal(24, maps[15].Objects.Count(x => x.Kind == MapObjectKind.Banana));
            Assert.Equal(23, maps[15].Objects.Count(x => x.Kind == MapObjectKind.EelPitcher));
        }

        [Fact]
        public void 画像をバイナリとして取り出せる()
        {
            var stage = StageReader.Load(SamplePath("0.f3s"));

            Assert.Equal(("PalaceBack.bmp", "Palace.gif", "Palace.gif"), (stage.LowerChip.FileName, stage.MiddleChip.FileName, stage.UpperChip.FileName));
            var bmp = stage.LowerChip.ToArray();
            Assert.Equal("BM"u8.ToArray(), bmp[..2]);
            Assert.Equal(bmp.Length, BitConverter.ToInt32(bmp, 2));
            var gif = stage.MiddleChip.ToArray();
            Assert.Equal("GIF89a"u8.ToArray(), gif[..6]);
            Assert.Equal(0x3B, gif[^1]);
            using var stream = stage.MiddleChip.OpenRead();
            Assert.Equal(gif.Length, stream.Length);
        }

        [Fact]
        public void 圧縮なしのファイルも同じ内容になる()
        {
            var compressed = StageArchive.Load(SamplePath("rizamohya.f3s")).Chunks;
            var stored = StageArchive.Load(SamplePath("rizamohya.f3d")).Chunks;

            Assert.Equal(stored.Select(x => x.Type), compressed.Select(x => x.Type));
            Assert.All(stored.Zip(compressed), x => Assert.Equal(x.First.ToArray(), x.Second.ToArray()));
        }

        [Fact]
        public void 省略された項目は標準の値になる()
        {
            var stage = StageReader.Load(Stage(Map));

            Assert.Equal(("", "", "", ""), (stage.Title, stage.Author, stage.Description, stage.EndingMessage));
            Assert.Equal((4, 100), (stage.RestMax, stage.Penalty));
            Assert.Null(stage.LowerChip);
            Assert.Null(stage.MiddleChip);
            Assert.Null(stage.UpperChip);
            Assert.Equal(240, stage.Hits.Count);
            Assert.Equal<byte>([0x00, 0x0F, 0x10, 0x10, 0x00, 0x0F], new[] { 0, 1, 2, 239, 16, 225 }.Select(x => stage.Hits[x].Value));
            var map = Assert.Single(stage.Maps);
            Assert.Equal("", map.Title);
            Assert.Null(map.Lower);
            Assert.Null(map.Upper);
        }

        [Fact]
        public void タイトルがなければファイル名になる()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".f3s");
            try
            {
                File.WriteAllBytes(path, Stage(Map).ToArray());
                Assert.Equal(Path.GetFileName(path), StageReader.Load(path).Title);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void 配置を取り出せる()
        {
            var map = StageReader.Load(Stage(("M100", [4, 2, 0x12, 0xF1, 0xFF, 0xEF, 0xFE, 0xF0, 0xF0, 1]))).Maps[0];

            Assert.Equal((1, 1), (map.Start.Value.X, map.Start.Value.Y));
            Assert.Equal(
                [(MapObjectKind.Banana, 1, 0), (MapObjectKind.NeedleRight, 0, 1)],
                map.Objects.Select(x => (x.Kind, x.Position.X, x.Position.Y)));
            Assert.Equal(new byte[,] { { 0x12, 0 }, { 0, 0 }, { 0, 0 }, { 0xEF, 1 } }, map.Middle.ToArray());
            Assert.Equal(0xEF, map.Middle[3, 0]);
        }

        [Fact]
        public void 下層と上層のチップ番号はそのまま返す()
        {
            var map = StageReader.Load(Stage(Map, ("M000", [1, 2, 0xF1, 2]), ("M200", [2, 1, 0xFF, 3]))).Maps[0];

            Assert.Equal(new byte[,] { { 0xF1, 2 } }, map.Lower.ToArray());
            Assert.Equal(new byte[,] { { 0xFF }, { 3 } }, map.Upper.ToArray());
            Assert.Empty(map.Objects);
        }

        [Theory]
        [InlineData(0x00, HitAttributes.None, 0.10)]
        [InlineData(0x2F, HitAttributes.BlocksFromTop | HitAttributes.BlocksFromBottom | HitAttributes.BlocksFromLeft | HitAttributes.BlocksFromRight, 0.00)]
        [InlineData(0x50, HitAttributes.Death, 0.02)]
        [InlineData(0x61, HitAttributes.BlocksFromTop, 0.05)]
        [InlineData(0x82, HitAttributes.BlocksFromBottom, 0.07)]
        [InlineData(0xA4, HitAttributes.BlocksFromLeft, 0.15)]
        [InlineData(0xC8, HitAttributes.BlocksFromRight, 0.20)]
        [InlineData(0xE0, HitAttributes.None, 1.00)]
        public void 当たり判定を読み込める(byte value, HitAttributes attributes, double friction)
        {
            var hits = StageReader.Load(Stage(Map, ("HITS", [value]))).Hits;

            Assert.Equal((value, attributes, friction), (hits[0].Value, hits[0].Attributes, hits[0].Friction));
            Assert.Equal(0x0F, hits[1].Value);
        }

        [Fact]
        public void 画像のファイル名か中身の片方だけでも読み込める()
        {
            var stage = StageReader.Load(Stage(Map, ("MCF0", Bytes("a.bmp")), ("MCD2", [1, 2])));

            Assert.Equal(("a.bmp", false), (stage.LowerChip.FileName, stage.LowerChip.HasImage));
            Assert.Null(stage.LowerChip.ToArray());
            Assert.Null(stage.LowerChip.OpenRead());
            Assert.Null(stage.MiddleChip);
            Assert.Equal(("", true), (stage.UpperChip.FileName, stage.UpperChip.HasImage));
            Assert.Equal<byte>([1, 2], stage.UpperChip.ToArray());
        }

        [Fact]
        public void 文字列はNULの手前まで読み込む()
        {
            Assert.Equal("ab", StageReader.Load(Stage(Map, ("TITL", Bytes("ab\0c")))).Title);
        }

        [Fact]
        public void 重複したデータは最初のものを使い空のデータと末尾の余りは無視する()
        {
            var data = (byte[])[.. Chunks(("AAAA", []), ("AAAA", [1]), ("AAAA", [2]), ("aaaa", [3])), 9, 9, 9];
            var archive = StageArchive.Load(new MemoryStream(Raw(data, data.Length, data.Length)));

            Assert.Equal(["AAAA", "aaaa"], archive.Chunks.Select(x => x.Type));
            Assert.Equal<byte>([1], archive.Find("AAAA").ToArray());
            Assert.Null(archive.Find("BBBB"));
        }

        [Fact]
        public void 取り出した配列を書き換えても元のデータは変わらない()
        {
            var stage = StageReader.Load(Stage(Map, ("MCD1", [1])));
            stage.MiddleChip.ToArray()[0] = 9;
            stage.Maps[0].Middle.ToArray()[0, 0] = 9;

            Assert.Equal<byte>([1], stage.MiddleChip.ToArray());
            Assert.Equal(0, stage.Maps[0].Middle[0, 0]);
        }

        public static TheoryData<byte[], int?, string> InvalidFiles => new()
        {
            { [], null, "ヘッダー" },
            { Bytes("not a stage file"), null, "ヘッダー" },
            { Raw([1], 1, 2), null, "データの大きさ" },
            { Raw([1], -1, -1), null, "データの大きさ" },
            { Raw([1], 2, 2), null, "データの大きさ" },
            { Raw([0xFF, 1], 3, 2), null, "圧縮データ" },
            { Raw([0xFF, 1], int.MaxValue, 2), null, "圧縮データ" },
            { Raw([2, 0, 0, 0, .. Bytes("TITL"), 1], 9, 9), null, "TITL" },
            { Raw([0xFF, 0xFF, 0xFF, 0xFF, .. Bytes("TITL"), 1], 9, 9), null, "TITL" },
            { Stage(Map, ("PNLT", [1])).ToArray(), null, "ペナルティ" },
            { Stage(("TITL", [65])).ToArray(), 1, "中層マップ" },
            { Stage(Map, ("STGC", [2])).ToArray(), 2, "中層マップ" },
            { Stage(("M100", [1])).ToArray(), 1, "中層マップ" },
            { Stage(("M100", [2, 2, 1, 1, 1])).ToArray(), 1, "中層マップ" },
            { Stage(Map, ("M000", [1, 1])).ToArray(), 1, "下層マップ" },
            { Stage(Map, ("M200", [1, 1])).ToArray(), 1, "上層マップ" },
        };

        [Theory]
        [MemberData(nameof(InvalidFiles))]
        public void 不正な内容なら問題の箇所が分かる(byte[] data, int? mapNumber, string itemName)
        {
            var exception = Assert.Throws<StageFormatException>(() => StageReader.Load(new MemoryStream(data)));
            Assert.Equal(mapNumber, exception.MapNumber);
            Assert.Equal(itemName, exception.ItemName);

            Assert.False(StageReader.TryLoad(new MemoryStream(data), out var stage));
            Assert.Null(stage);
        }

        [Fact]
        public void ストリームから読み込んでも閉じない()
        {
            using var stream = File.OpenRead(SamplePath("ice.f3s"));
            Assert.True(StageReader.TryLoad(stream, out var stage));
            Assert.Equal("氷のステージ", stage.Title);
            Assert.True(stream.CanRead);
        }

        [Fact]
        public void ファイルがなければTryLoadでも例外になる()
        {
            Assert.Throws<FileNotFoundException>(() => StageReader.TryLoad(SamplePath("none.f3s"), out _));
        }
    }
}
