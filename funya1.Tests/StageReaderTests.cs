using System;
using System.IO;
using System.Linq;
using System.Text;
using Xunit;

namespace funyaStageReader.funya1.Tests
{
    public class StageReaderTests
    {
        private const string Header = "10\r\na.bmp\r\n1,5\r\n0\r\n";
        private const string Map = "t\r\n3,2,1,1\r\n1\r\n2,1\r\n1111\r\n1\r\n1111\r\n";

        private static string SamplePath(string name) => Path.Combine(AppContext.BaseDirectory, "Samples", name);

        // テスト用の文字列は ASCII だけなので、Shift_JIS と同じバイト列になる。
        private static MemoryStream ToStream(string text) => new(Encoding.ASCII.GetBytes(text));

        private static StageData Parse(string text) => StageReader.Load(ToStream(text));

        [Theory]
        [InlineData("Cave.stg", 5, 10, 10, "Cave.bmp", "洞窟の入り口")]
        [InlineData("CaveEasy.stg", 5, 10, 10, "Cave.bmp", "バナナ王国の入り口")]
        [InlineData("裏Cave.stg", 5, 10, 10, "Cave.bmp", "地獄の入り口")]
        [InlineData("Ice.stg", 18, 3, 1, "Ice.bmp", "氷の上はすべります")]
        [InlineData("Fire.stg", 5, 5, 100, "Fire.bmp", "炎の洞窟")]
        [InlineData("Move.stg", 2, 3, 10, "", "ランニングフィールド")]
        [InlineData("add.stg", 6, 100, 0, "add.bmp", "道")]
        [InlineData("add2.stg", 6, 5, 10, "Cave.bmp", "バナナてんこもり")]
        [InlineData("numbers.stg", 5, 10, 10, "Cave.bmp", "マップ1")]
        [InlineData("sample.stg", 4, 5, 20, "BlockData1.bmp", "バナナを食べるステージ")]
        [InlineData("ZeroG.stg", 3, 1, 0, "NonOil.bmp", "ゼロＧのために")]
        public void サンプルを読み込める(string file, int mapCount, int restMax, int friction, string image, string firstTitle)
        {
            var stage = StageReader.Load(SamplePath(file));

            Assert.Equal(mapCount, stage.Maps.Count);
            Assert.Equal(restMax, stage.RestMax);
            Assert.Equal(friction, stage.Friction);
            Assert.Equal(image, stage.ImageFileName);
            Assert.Equal(image == "" ? null : SamplePath(image), stage.ImagePath);
            Assert.Equal(firstTitle, stage.Maps[0].Title);
            Assert.Equal(0, stage.EndingType);
        }

        [Fact]
        public void マップの内容を読み込める()
        {
            var map = StageReader.Load(SamplePath("Cave.stg")).Maps[0];

            Assert.Equal((10, 11), (map.Width, map.Height));
            Assert.Equal((1, 9), (map.Start.X, map.Start.Y));
            var banana = Assert.Single(map.Bananas);
            Assert.Equal((9, 1), (banana.X, banana.Y));
            Assert.Equal("1012121221", string.Concat(Enumerable.Range(0, map.Width).Select(x => map[x, 2])));
        }

        [Theory]
        [InlineData("336989", "#5D2405")]
        [InlineData("&H3F3F00&", "#003F3F")]
        [InlineData("255", "#FF0000")]
        public void 背景色を変換できる(string value, string expected)
        {
            var stage = Parse($"10,a.bmp,1,5,{value}\r\n{Map}End");
            Assert.Equal(expected, stage.BackgroundColor.ToString());
        }

        [Fact]
        public void 短い行と数字以外は0になり長い行は切り捨てられる()
        {
            var map = Parse(Header + "t\r\n3,2,1,1,1,2,1\r\n1A 2\r\n\r\n" + new string('3', 50) + "\r\nEnd").Maps[0];

            Assert.Equal([1, 0, 0, 2], Enumerable.Range(0, 4).Select(x => map[x, 0]));
            Assert.All(Enumerable.Range(0, 4), x => Assert.Equal(0, map[x, 1]));
            Assert.All(Enumerable.Range(0, 4), x => Assert.Equal(3, map[x, 2]));
        }

        [Fact]
        public void 配列を書き換えても元のマップは変わらない()
        {
            var map = Parse(Header + Map + "End").Maps[0];
            map.ToArray()[0, 0] = 9;
            Assert.Equal(1, map[0, 0]);
        }

        [Theory]
        [InlineData("-5", 0)]
        [InlineData("500", 100)]
        public void 摩擦力は0から100に丸められる(string value, int expected)
        {
            Assert.Equal(expected, Parse($"{value},a.bmp,1,5,0\r\n{Map}End").Friction);
        }

        [Theory]
        [InlineData("1", 1)]
        [InlineData("2", 2)]
        [InlineData("End", 0)]
        public void エンディングを読み込める(string value, int expected)
        {
            Assert.Equal(expected, Parse(Header + Map + value).EndingType);
        }

        [Theory]
        [InlineData("", null, "摩擦力")]
        [InlineData("10,a.bmp,0,5,0\r\n", null, "マップ数")]
        [InlineData("10,a.bmp,31,5,0\r\n", null, "マップ数")]
        [InlineData("10,a.bmp,1,0,0\r\n", null, "残り人数")]
        [InlineData(Header + "t,40,5,1,1", 1, "幅")]
        [InlineData(Header + "t,5,1,1,1", 1, "高さ")]
        [InlineData(Header + "t,5,5,5,1", 1, "スタート位置X")]
        [InlineData(Header + "t,5,5,1,0", 1, "スタート位置Y")]
        [InlineData(Header + "t,5,5,1,1,6", 1, "バナナの数")]
        [InlineData(Header + "t,3,2,1,1,1,1,1\r\n1111\r\n", 1, "地形の2行目")]
        [InlineData("10,a.bmp,2,5,0\r\n" + Map, 2, "タイトル")]
        [InlineData(Header + Map, null, "エンディング")]
        public void 不正な内容なら問題の箇所が分かる(string text, int? mapNumber, string itemName)
        {
            var exception = Assert.Throws<StageFormatException>(() => Parse(text));
            Assert.Equal(mapNumber, exception.MapNumber);
            Assert.Equal(itemName, exception.ItemName);

            Assert.False(StageReader.TryLoad(ToStream(text), out var stage));
            Assert.Null(stage);
        }

        [Fact]
        public void TryLoadで読み込める()
        {
            Assert.True(StageReader.TryLoad(SamplePath("Ice.stg"), out var stage));
            Assert.Equal(18, stage.Maps.Count);
        }

        [Fact]
        public void ファイルがなければTryLoadでも例外になる()
        {
            Assert.Throws<FileNotFoundException>(() => StageReader.TryLoad(SamplePath("none.stg"), out _));
        }
    }
}
