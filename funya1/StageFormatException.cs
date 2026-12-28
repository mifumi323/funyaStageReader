using System;

namespace funyaStageReader.funya1
{
    /// <summary>ステージファイルの内容が不正な場合の例外。</summary>
    public sealed class StageFormatException : FormatException
    {
        internal StageFormatException(int? mapNumber, string itemName, string reason)
            : base((mapNumber.HasValue ? $"{mapNumber}面の" : "") + $"「{itemName}」が不正です。{reason}")
        {
            MapNumber = mapNumber;
            ItemName = itemName;
        }

        /// <summary>問題のあった面の番号 (1 から)。ステージ全体の項目なら null です。</summary>
        public int? MapNumber { get; }

        /// <summary>問題のあった項目の名前。</summary>
        public string ItemName { get; }
    }
}
