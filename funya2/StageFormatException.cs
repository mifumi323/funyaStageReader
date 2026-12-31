using System;

namespace funyaStageReader.funya2
{
    /// <summary>ステージファイルの内容が不正な場合の例外。</summary>
    public sealed class StageFormatException : FormatException
    {
        internal StageFormatException(string fileName, string itemName, string reason)
            : base((fileName != null ? $"{fileName}の" : "") + $"「{itemName}」が不正です。{reason}")
        {
            FileName = fileName;
            ItemName = itemName;
        }

        /// <summary>問題のあった格納ファイルの名前。ステージファイル全体の問題なら null です。</summary>
        public string FileName { get; }

        /// <summary>問題のあった項目の名前。</summary>
        public string ItemName { get; }
    }
}
