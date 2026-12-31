using System;

namespace funyaStageReader.funya2
{
    /// <summary>stage.dat のバイト列を先頭から順に読み込みます。</summary>
    internal sealed class StageDataReader
    {
        private readonly string fileName;
        private readonly byte[] data;
        private int index;

        public StageDataReader(string fileName, byte[] data, int index)
        {
            this.fileName = fileName;
            this.data = data;
            this.index = index;
        }

        public bool IsEnd => index >= data.Length;

        /// <summary>これから読む項目に必要なバイト数が残っているか確認します。</summary>
        public void Require(long size, string itemName)
        {
            if (size > data.Length - index)
            {
                throw new StageFormatException(fileName, itemName, "データが途中で終わっています。");
            }
        }

        public byte ReadByte() => data[index++];

        public short ReadInt16()
        {
            var value = BitConverter.ToInt16(data, index);
            index += 2;
            return value;
        }

        public ushort ReadUInt16() => unchecked((ushort)ReadInt16());

        public int ReadInt32()
        {
            var value = BitConverter.ToInt32(data, index);
            index += 4;
            return value;
        }

        /// <summary>1/8 ピクセル単位の値を読み込み、ピクセル単位にします。</summary>
        public double ReadPixel32() => ReadInt32() / 8.0;

        /// <summary>1/8 ピクセル単位の値を読み込み、ピクセル単位にします。</summary>
        public double ReadPixel16() => ReadInt16() / 8.0;

        public void Skip(int size) => index += size;
    }
}
