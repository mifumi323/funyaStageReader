using System;

namespace funyaStageReader.funya2
{
    /// <summary>stage.dat (f2s1 形式) の配置データを読み込みます。</summary>
    internal static class MapReader
    {
        // 元のプログラムは構造体をそのまま書き出しているので、大きさには詰め物も含まれる。
        private const int CharacterSize = 24;
        private const int LineSize = 24;
        private const int BitmapSize = 28;
        private const int AreaSize = 32;

        private const int ModeNone = 255;
        private const int ModeLine = 128;
        private const int ModeBox = 64;
        private const int MaxBitmapNumber = 12;
        private const int MaxScrollRate = 100;

        public static MapData Read(StageDataReader reader)
        {
            reader.Require(8, "マップの大きさ");
            var width = reader.ReadInt32();
            var height = reader.ReadInt32();

            var characters = ReadArray(reader, 2, CharacterSize, "キャラクター", ReadCharacter);
            var lines = ReadArray(reader, ReadCount(reader, "線の数"), LineSize, "線", ReadLine);

            var bitmapCount = ReadCount(reader, "画像の数");
            var lowerBitmaps = ReadArray(reader, bitmapCount, BitmapSize, "画像", ReadBitmap);
            var upperBitmaps = ReadArray(reader, bitmapCount, BitmapSize, "画像", ReadBitmap);

            reader.Require(BitmapSize, "背景");
            var background = ReadBackground(reader);

            // 範囲のデータがないファイルもある。ゲームでは範囲なしとして扱われる。
            var areaCount = reader.IsEnd ? 0 : ReadCount(reader, "範囲の数");
            var areas = ReadArray(reader, areaCount, AreaSize, "範囲", ReadArea);

            // この後ろに、上書き保存する前のデータが残っていることがある。ゲームと同じく無視する。
            return new MapData(
                width,
                height,
                Array.AsReadOnly(characters),
                Array.AsReadOnly(lines),
                Array.AsReadOnly(lowerBitmaps),
                Array.AsReadOnly(upperBitmaps),
                background,
                Array.AsReadOnly(areas));
        }

        private static int ReadCount(StageDataReader reader, string itemName)
        {
            reader.Require(2, itemName);
            return reader.ReadUInt16();
        }

        private static T[] ReadArray<T>(StageDataReader reader, int count, int size, string itemName, Func<StageDataReader, T> read)
        {
            reader.Require((long)count * size, itemName);
            var items = new T[count];
            for (var i = 0; i < items.Length; i++)
            {
                items[i] = read(reader);
            }

            return items;
        }

        private static CharacterData ReadCharacter(StageDataReader reader)
        {
            var x = reader.ReadPixel32();
            var y = reader.ReadPixel32();
            var speedX = reader.ReadPixel16();
            var speedY = reader.ReadPixel16();
            var attributes = (CharacterAttributes)reader.ReadUInt16();
            var pose = reader.ReadByte();
            var action = (CharacterAction)reader.ReadByte();
            var actionValue = reader.ReadByte();
            reader.Skip(1);
            var lineNumber = reader.ReadInt16();
            var fatigue = reader.ReadByte();
            var damage = reader.ReadByte();
            var currentArea = (AreaKind)reader.ReadByte();
            reader.Skip(1);

            // 姿勢の最下位ビットは向きを表す。
            return new CharacterData(
                x, y, speedX, speedY, attributes, pose >> 1, (pose & 1) != 0, action, actionValue, lineNumber, fatigue, damage, currentArea);
        }

        private static LineData ReadLine(StageDataReader reader)
        {
            var x1 = reader.ReadPixel32();
            var y1 = reader.ReadPixel32();
            var x2 = reader.ReadPixel32();
            var y2 = reader.ReadPixel32();
            var attributes = (LineAttributes)reader.ReadInt32();
            var color = StageColor.FromColorRef(reader.ReadInt32());
            return new LineData(x1, y1, x2, y2, attributes, color);
        }

        private static BitmapData ReadBitmap(StageDataReader reader)
        {
            var raw = new RawBitmap(reader);
            var kind = GetKind(raw.Mode);

            // エディタで作った未使用の枠は、表示方法が 255 ではなく、大きさが 0 になっている。
            if (kind != BitmapKind.Line && (raw.Width <= 0 || raw.Height <= 0))
            {
                kind = BitmapKind.None;
            }

            // 直線だけは、幅と高さの代わりに終点が入っている。
            var isLine = kind == BitmapKind.Line;
            var endX = isLine ? raw.Width : unchecked(raw.X + raw.Width);
            var endY = isLine ? raw.Height : unchecked(raw.Y + raw.Height);

            // 長方形と直線では、切り取る位置の代わりに色が入っている。
            var color = StageColor.FromColorRef((raw.SourceX << 16) | raw.SourceY);
            return new BitmapData(kind, raw.Mode, raw.X, raw.Y, endX, endY, raw.BitmapNumber, raw.SourceX, raw.SourceY, color);
        }

        private static BitmapKind GetKind(int mode)
        {
            // ゲームの描画処理と同じ順に判定する。
            if (mode == ModeNone)
            {
                return BitmapKind.None;
            }

            if ((mode & ModeLine) != 0)
            {
                return BitmapKind.Line;
            }

            switch (mode)
            {
                case 0:
                    return BitmapKind.Normal;
                case 1:
                    return BitmapKind.Transparent;
                case 2:
                    return BitmapKind.And;
                case 3:
                    return BitmapKind.Or;
            }

            if ((mode & ModeBox) != 0)
            {
                return (mode & 1) != 0 ? BitmapKind.FilledRectangle : BitmapKind.Rectangle;
            }

            return BitmapKind.None;
        }

        private static BackgroundData ReadBackground(StageDataReader reader)
        {
            // 背景では、表示位置が切り取る部分を、表示方法がスクロール率を表す。
            var raw = new RawBitmap(reader);
            return raw.BitmapNumber <= MaxBitmapNumber && raw.Mode <= MaxScrollRate
                ? new BackgroundData(raw.BitmapNumber, raw.Mode, raw.X, raw.Y, raw.Width, raw.Height)
                : null;
        }

        private static AreaData ReadArea(StageDataReader reader)
        {
            var left = reader.ReadPixel32();
            var top = reader.ReadPixel32();
            var right = reader.ReadPixel32();
            var bottom = reader.ReadPixel32();
            var kind = (AreaKind)reader.ReadByte();
            var values = new byte[7];
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = reader.ReadByte();
            }

            var targetX = reader.ReadPixel32();
            var targetY = reader.ReadPixel32();
            return new AreaData(left, top, right, bottom, kind, Array.AsReadOnly(values), targetX, targetY);
        }

        private readonly struct RawBitmap
        {
            public RawBitmap(StageDataReader reader)
            {
                X = reader.ReadInt32();
                Y = reader.ReadInt32();
                Width = reader.ReadInt32();
                Height = reader.ReadInt32();
                SourceX = reader.ReadUInt16();
                SourceY = reader.ReadUInt16();

                // 切り取る部分の幅と高さ。拡大縮小用だが、ゲームでは使われていない。
                reader.Skip(4);
                BitmapNumber = reader.ReadByte();
                Mode = reader.ReadByte();
                reader.Skip(2);
            }

            public int X { get; }

            public int Y { get; }

            public int Width { get; }

            public int Height { get; }

            public int SourceX { get; }

            public int SourceY { get; }

            public int BitmapNumber { get; }

            public int Mode { get; }
        }
    }
}
