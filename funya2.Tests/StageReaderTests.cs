using System;
using System.IO;
using System.Linq;
using Xunit;
using static funyaStageReader.funya2.Tests.StageFileBuilder;

namespace funyaStageReader.funya2.Tests
{
    public class StageReaderTests
    {
        private static readonly byte[] Script = Bytes("void main(){}");

        private static string SamplePath(string name) => Path.Combine(AppContext.BaseDirectory, "Samples", name);

        private static MapData ParseMap(byte[] stage) =>
            StageReader.Load(Archive(("script.c", Script), ("stage.dat", stage))).Map;

        [Theory]
        [InlineData("f2000.f2s", "まちかどバトル", "stage.dat,mrframe.bmp,object.bmp,script.c,back2.bmp")]
        [InlineData("f2002.f2s", "おてがるステージ", "resource.dat,script.c,stage.dat")]
        [InlineData("script.f2s", "操作説明", "back.bmp,block.bmp,const.h,demo.c,effect.bmp,funya2.bmp,funya.bmp,main.mid,resource.dat,script.c,stage.dat")]
        public void サンプルを読み込める(string file, string title, string files)
        {
            var stage = StageReader.Load(SamplePath(file));

            Assert.Equal(title, stage.Title);
            Assert.Equal(files, string.Join(",", stage.Archive.Files.Select(x => x.Name)));
            Assert.Contains("void main(){", stage.Script);
            Assert.EndsWith("}", stage.Script.TrimEnd());
        }

        [Theory]
        [InlineData("f2000.f2s", 3)]
        [InlineData("script.f2s", 5)]
        public void 画像をバイナリとして取り出せる(string file, int count)
        {
            var bitmaps = StageArchive.Load(SamplePath(file)).Files.Where(x => x.Name.EndsWith(".bmp")).ToArray();

            Assert.Equal(count, bitmaps.Length);
            Assert.All(bitmaps, bitmap =>
            {
                var data = bitmap.ToArray();
                Assert.Equal("BM"u8.ToArray(), data[..2]);
                Assert.Equal(data.Length, BitConverter.ToInt32(data, 2));
            });
        }

        [Fact]
        public void 配置のないステージはMapがnullになる()
        {
            var stage = StageReader.Load(SamplePath("f2000.f2s"));
            Assert.Null(stage.Map);
            Assert.Empty(stage.BitmapResources);
            Assert.StartsWith("// ふにゃ２－標準ステージ「まちかどバトル」\r\n", stage.Script);
        }

        [Fact]
        public void 配置を読み込める()
        {
            var map = StageReader.Load(SamplePath("f2002.f2s")).Map;

            Assert.Equal((1000, 1000), (map.Width, map.Height));
            Assert.Equal([(336.0, 472.0, true), (636.0, 472.0, false)], map.Characters.Select(x => (x.X, x.Y, x.IsFacingRight)));
            Assert.Equal(32, map.Lines.Count);
            var line = map.Lines[0];
            Assert.Equal((250.0, 600.0, 750.0, 600.0), (line.X1, line.Y1, line.X2, line.Y2));
            Assert.Equal(LineAttributes.Visible | LineAttributes.BlocksFromTop, line.Attributes);
            Assert.Equal("#FFFFFF", line.Color.ToString());
            Assert.Equal((32, 32), (map.LowerBitmaps.Count, map.UpperBitmaps.Count));
            Assert.All(map.LowerBitmaps.Concat(map.UpperBitmaps), x => Assert.Equal(BitmapKind.None, x.Kind));
            Assert.Equal((0, 80, 32, 32), (map.Background.BitmapNumber, map.Background.ScrollRate, map.Background.Width, map.Background.Height));
            Assert.Empty(map.Areas);
        }

        [Fact]
        public void 後ろに余分なデータがあっても読み込める()
        {
            var map = StageReader.Load(SamplePath("script.f2s")).Map;

            Assert.Equal((5000, 5000), (map.Width, map.Height));
            Assert.Equal(100, map.Lines.Count);
            Assert.Single(map.LowerBitmaps);
            Assert.Empty(map.Areas);
        }

        [Fact]
        public void 開始時に読み込む画像が分かる()
        {
            var resources = StageReader.Load(SamplePath("script.f2s")).BitmapResources;

            Assert.Equal(
                [(0, "script/back.bmp", "back.bmp", false), (1, "script/block.bmp", "block.bmp", true)],
                resources.Select(x => (x.Number, x.Path, x.FileName, x.IsTransparent)));
            Assert.All(resources, x => Assert.Equal(SamplePath("script.f2s"), x.ArchivePath));
            Assert.Equal(92278, StageArchive.Load(resources[1].ArchivePath).Find(resources[1].FileName).Length);
        }

        [Fact]
        public void ストリームから読み込むと画像のフルパスはnullになる()
        {
            using var stream = File.OpenRead(SamplePath("f2002.f2s"));
            var resource = Assert.Single(StageReader.Load(stream).BitmapResources);
            Assert.Equal("script/back.bmp", resource.Path);
            Assert.Null(resource.ArchivePath);
            Assert.True(stream.CanRead);
        }

        [Fact]
        public void キャラクターを読み込める()
        {
            var chara = ParseMap(Stage()).Characters[0];

            Assert.Equal((1.5, -2.5, 2.0, -0.5), (chara.X, chara.Y, chara.SpeedX, chara.SpeedY));
            Assert.Equal(
                CharacterAttributes.Collides | CharacterAttributes.DamagedByAttack | CharacterAttributes.FrozenByAttack | CharacterAttributes.UsesHitPoints,
                chara.Attributes);
            Assert.Equal((6, true), (chara.Pose, chara.IsFacingRight));
            Assert.Equal((CharacterAction.Jump, 7, -1), (chara.Action, chara.ActionValue, chara.LineNumber));
            Assert.Equal((1, 2, AreaKind.Warp), (chara.Fatigue, chara.Damage, chara.CurrentArea));
        }

        [Fact]
        public void 線を読み込める()
        {
            var line = ParseMap(Stage(line: Pack(1, 2, 3, -4, 98, 0x123456))).Lines[0];

            Assert.Equal((0.125, 0.25, 0.375, -0.5), (line.X1, line.Y1, line.X2, line.Y2));
            Assert.Equal(LineAttributes.BlocksFromTop | LineAttributes.NoJump | LineAttributes.Safety, line.Attributes);
            Assert.Equal("#563412", line.Color.ToString());
        }

        [Theory]
        [InlineData(0, BitmapKind.Normal)]
        [InlineData(1, BitmapKind.Transparent)]
        [InlineData(2, BitmapKind.And)]
        [InlineData(3, BitmapKind.Or)]
        [InlineData(8, BitmapKind.None)]
        [InlineData(64, BitmapKind.Rectangle)]
        [InlineData(65, BitmapKind.FilledRectangle)]
        [InlineData(128, BitmapKind.Line)]
        [InlineData(255, BitmapKind.None)]
        public void 表示方法を判別できる(int mode, BitmapKind expected)
        {
            var bitmap = ParseMap(Stage(lower: Bitmap(w: 1, h: 1, mode: mode))).LowerBitmaps[0];
            Assert.Equal((expected, mode), (bitmap.Kind, bitmap.Mode));
        }

        [Theory]
        [InlineData(1, BitmapKind.None)]
        [InlineData(65, BitmapKind.None)]
        [InlineData(128, BitmapKind.Line)]
        public void 大きさのない画像は表示されない(int mode, BitmapKind expected)
        {
            Assert.Equal(expected, ParseMap(Stage(lower: Bitmap(w: 1, h: 0, mode: mode))).LowerBitmaps[0].Kind);
        }

        [Fact]
        public void 画像と直線を読み込める()
        {
            var map = ParseMap(Stage(
                lower: Bitmap(-10, 20, 30, 40, 5, 6, 12, 1),
                upper: Bitmap(100, 20, 30, 40, 0x12, 0x3456, 0, 128)));

            var image = map.LowerBitmaps[0];
            Assert.Equal((-10, 20, 30, 40, 20, 60), (image.X, image.Y, image.Width, image.Height, image.EndX, image.EndY));
            Assert.Equal((12, 5, 6), (image.BitmapNumber, image.SourceX, image.SourceY));

            var line = map.UpperBitmaps[0];
            Assert.Equal((100, 20, 30, 40, -70, 20), (line.X, line.Y, line.EndX, line.EndY, line.Width, line.Height));
            Assert.Equal("#563412", line.Color.ToString());
        }

        [Theory]
        [InlineData(12, 100, true)]
        [InlineData(13, 100, false)]
        [InlineData(0, 101, false)]
        public void 表示されない背景はnullになる(int bitmap, int scrollRate, bool isVisible)
        {
            var background = ParseMap(Stage(back: Bitmap(1, 2, 3, 4, 0, 0, bitmap, scrollRate))).Background;
            Assert.Equal(isVisible, background != null);
            if (background != null)
            {
                Assert.Equal((1, 2, 3, 4), (background.SourceX, background.SourceY, background.Width, background.Height));
            }
        }

        [Fact]
        public void 範囲を読み込める()
        {
            var data = Pack(8, 16, 24, 32, (byte)2, (byte)5, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0, (byte)9, 40, 48);
            var area = Assert.Single(ParseMap(Stage(area: data)).Areas);

            Assert.Equal((1.0, 2.0, 3.0, 4.0), (area.Left, area.Top, area.Right, area.Bottom));
            Assert.Equal(AreaKind.Ice, area.Kind);
            Assert.Equal<byte>([5, 0, 0, 0, 0, 0, 9], area.Values);
            Assert.Equal((5.0, 6.0), (area.TargetX, area.TargetY));
        }

        [Fact]
        public void スクリプトだけでも読み込める()
        {
            var stage = StageReader.Load(Archive(("SCRIPT.C", Script)));
            Assert.Equal(("", "void main(){}"), (stage.Title, stage.Script));
            Assert.Null(stage.Map);
        }

        [Theory]
        [InlineData("funya2pk")]
        [InlineData("yanepack")]
        [InlineData("yanepkEx")]
        public void 他の形式のアーカイブも読み込める(string header)
        {
            Assert.Equal("void main(){}", StageReader.Load(Archive(header, ("script.c", Script, Script.Length))).Script);
        }

        [Fact]
        public void 圧縮と簡易暗号化を元に戻せる()
        {
            // "ab" の後に、直前の 2 文字 (環状バッファの 4078 = 0xFEE から) を 4 文字分繰り返す。
            var archive = StageArchive.Load(Archive(
                "fny2pkEx",
                ("a", [0x03, (byte)'a', (byte)'b', 0xEE, 0xF1], 6),
                ("b", [.. Bytes("YPK1"), 0xDA, 0xEA], 6)));

            Assert.Equal("ababab", archive.Find("a").ReadAllText());
            Assert.Equal("ab", archive.Find("B").ReadAllText());
            Assert.Null(archive.Find("c"));
        }

        [Fact]
        public void 取り出した配列を書き換えても元のデータは変わらない()
        {
            var file = StageArchive.Load(Archive(("a", Bytes("abc")))).Files[0];
            file.ToArray()[0] = 0;
            Assert.Equal("abc", file.ReadAllText());
        }

        public static TheoryData<byte[], string, string> InvalidFiles => new()
        {
            { [], null, "ヘッダー" },
            { Bytes("not a stage file"), null, "ヘッダー" },
            { [.. Bytes("fny2pkEx"), 0xFF, 0xFF, 0xFF, 0xFF], null, "格納ファイル数" },
            { Archive(("a", Script)).ToArray()[..^1], "a", "格納位置" },
            { Archive("fny2pkEx", ("a", [0xFF, 1], 3)).ToArray(), "a", "圧縮データ" },
            { Archive("fny2pkEx", ("a", [0xFF, 1], int.MaxValue)).ToArray(), "a", "圧縮データ" },
            { Archive("fny2pkEx", ("a", [0xFF, 1], -1)).ToArray(), "a", "圧縮データ" },
            { Archive(("stage.dat", Stage())).ToArray(), null, "script.c" },
            { WithStage(Bytes("f2s")), "stage.dat", "形式" },
            { WithStage(Bytes("f2s9")), "stage.dat", "形式" },
            { WithStage(Stage()[..20]), "stage.dat", "タイトル" },
            { WithStage(Stage()[..40]), "stage.dat", "マップの大きさ" },
            { WithStage(Stage()[..60]), "stage.dat", "キャラクター" },
            { WithStage(Stage()[..93]), "stage.dat", "線の数" },
            { WithStage(Stage()[..100]), "stage.dat", "線" },
            { WithStage(Stage()[..118]), "stage.dat", "画像の数" },
            { WithStage(Stage()[..170]), "stage.dat", "画像" },
            { WithStage(Stage()[..^1]), "stage.dat", "背景" },
            { WithStage([.. Stage(), 1]), "stage.dat", "範囲の数" },
            { WithStage([.. Stage(), 1, 0]), "stage.dat", "範囲" },
        };

        private static byte[] WithStage(byte[] stage) => Archive(("script.c", Script), ("stage.dat", stage)).ToArray();

        [Theory]
        [MemberData(nameof(InvalidFiles))]
        public void 不正な内容なら問題の箇所が分かる(byte[] data, string fileName, string itemName)
        {
            var exception = Assert.Throws<StageFormatException>(() => StageReader.Load(new MemoryStream(data)));
            Assert.Equal(fileName, exception.FileName);
            Assert.Equal(itemName, exception.ItemName);

            Assert.False(StageReader.TryLoad(new MemoryStream(data), out var stage));
            Assert.Null(stage);
        }

        [Fact]
        public void TryLoadで読み込める()
        {
            Assert.True(StageReader.TryLoad(SamplePath("f2002.f2s"), out var stage));
            Assert.Equal("おてがるステージ", stage.Title);
        }

        [Fact]
        public void ファイルがなければTryLoadでも例外になる()
        {
            Assert.Throws<FileNotFoundException>(() => StageReader.TryLoad(SamplePath("none.f2s"), out _));
        }
    }
}
