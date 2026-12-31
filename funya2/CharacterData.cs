using System;

namespace funyaStageReader.funya2
{
    /// <summary>キャラクターの性質。</summary>
    [Flags]
    public enum CharacterAttributes
    {
        /// <summary>なし。</summary>
        None = 0,

        /// <summary>相手とぶつかる。</summary>
        Collides = 1,

        /// <summary>相手とぶつかるとダメージを受ける。ゲームでは使われていません。</summary>
        DamagedByCollision = 2,

        /// <summary>相手とぶつかると跳ね返る。ゲームでは使われていません。</summary>
        BouncesByCollision = 4,

        /// <summary>攻撃でダメージを受ける。</summary>
        DamagedByAttack = 8,

        /// <summary>攻撃で凍る。</summary>
        FrozenByAttack = 16,

        /// <summary>左右の画面外に出ると負ける。なければ左右の端がつながります。</summary>
        LosesOutside = 32,

        /// <summary>ダメージがたまると負ける。</summary>
        UsesHitPoints = 64,
    }

    /// <summary>キャラクターの行動。</summary>
    public enum CharacterAction
    {
        /// <summary>操作不可能。</summary>
        Unable = 0,

        /// <summary>立ち。</summary>
        Normal = 1,

        /// <summary>走り。</summary>
        Run = 2,

        /// <summary>ジャンプ準備。</summary>
        Charge = 3,

        /// <summary>歩き。</summary>
        Walk = 4,

        /// <summary>空中。</summary>
        Jump = 5,

        /// <summary>ダメージ。</summary>
        Damage = 6,

        /// <summary>凍りつき。</summary>
        Frozen = 7,

        /// <summary>攻撃準備。</summary>
        Attack = 8,

        /// <summary>疲れて動けない状態。</summary>
        Tired = 9,

        /// <summary>攻撃直後。</summary>
        Attacking = 10,
    }

    /// <summary>キャラクターの初期状態。</summary>
    public sealed class CharacterData
    {
        internal CharacterData(
            double x,
            double y,
            double speedX,
            double speedY,
            CharacterAttributes attributes,
            int pose,
            bool isFacingRight,
            CharacterAction action,
            int actionValue,
            int lineNumber,
            int fatigue,
            int damage,
            AreaKind currentArea)
        {
            X = x;
            Y = y;
            SpeedX = speedX;
            SpeedY = speedY;
            Attributes = attributes;
            Pose = pose;
            IsFacingRight = isFacingRight;
            Action = action;
            ActionValue = actionValue;
            LineNumber = lineNumber;
            Fatigue = fatigue;
            Damage = damage;
            CurrentArea = currentArea;
        }

        /// <summary>左端の位置 (ピクセル、1/8 刻み)。</summary>
        public double X { get; }

        /// <summary>上端の位置 (ピクセル、1/8 刻み)。</summary>
        public double Y { get; }

        /// <summary>横方向の速度 (1 フレームあたりのピクセル数、1/8 刻み)。右が正です。</summary>
        public double SpeedX { get; }

        /// <summary>縦方向の速度 (1 フレームあたりのピクセル数、1/8 刻み)。下が正です。</summary>
        public double SpeedY { get; }

        /// <summary>性質。</summary>
        public CharacterAttributes Attributes { get; }

        /// <summary>姿勢の番号。キャラクター画像の左から何番目の絵を使うかを表します。64 以上なら表示されません。</summary>
        public int Pose { get; }

        /// <summary>右を向いているかどうか。</summary>
        public bool IsFacingRight { get; }

        /// <summary>行動。定義にない値もそのまま返します。</summary>
        public CharacterAction Action { get; }

        /// <summary>行動ごとに意味の変わる値 (残り時間など)。</summary>
        public int ActionValue { get; }

        /// <summary>乗っている線の番号。空中なら -1 です。</summary>
        public int LineNumber { get; }

        /// <summary>疲労度。</summary>
        public int Fatigue { get; }

        /// <summary>受けているダメージ。</summary>
        public int Damage { get; }

        /// <summary>現在入っている範囲の種類。</summary>
        public AreaKind CurrentArea { get; }
    }
}
