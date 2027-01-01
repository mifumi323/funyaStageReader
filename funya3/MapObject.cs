namespace funyaStageReader.funya3
{
    /// <summary>マップに配置されるものの種類。値はファイルに書かれている番号です。</summary>
    public enum MapObjectKind
    {
        /// <summary>バナナ。</summary>
        Banana = 0xF1,

        /// <summary>とげとげ。足元に床があれば左右に動き、なければ NeedleFalling と同じ動きをする。</summary>
        Needle = 0xF2,

        /// <summary>左向きのギヤバネ。</summary>
        GeasprinLeft = 0xF3,

        /// <summary>右向きのギヤバネ。</summary>
        GeasprinRight = 0xF4,

        /// <summary>風を止める。</summary>
        WindStop = 0xF5,

        /// <summary>左向きの風。</summary>
        WindLeft = 0xF6,

        /// <summary>右向きの風。</summary>
        WindRight = 0xF7,

        /// <summary>ミスター・フレーム。</summary>
        MrFrame = 0xF8,

        /// <summary>ウナギカズラ。</summary>
        EelPitcher = 0xF9,

        /// <summary>氷。</summary>
        Ice = 0xFA,

        /// <summary>火。</summary>
        Fire = 0xFB,

        /// <summary>左に動き始めるとげとげ。</summary>
        NeedleLeft = 0xFC,

        /// <summary>真下に来たものに反応して落下し、元の位置に戻るとげとげ。</summary>
        NeedleFalling = 0xFD,

        /// <summary>右に動き始めるとげとげ。</summary>
        NeedleRight = 0xFE,
    }

    /// <summary>マップに配置されるもの。</summary>
    public sealed class MapObject
    {
        internal MapObject(MapObjectKind kind, StagePosition position)
        {
            Kind = kind;
            Position = position;
        }

        /// <summary>種類。</summary>
        public MapObjectKind Kind { get; }

        /// <summary>中層マップでの位置。</summary>
        public StagePosition Position { get; }

        /// <inheritdoc/>
        public override string ToString() => $"{Kind} {Position}";
    }
}
