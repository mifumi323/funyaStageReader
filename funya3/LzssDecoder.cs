namespace funyaStageReader.funya3
{
    /// <summary>yaneSDK の LZSS 圧縮を展開します。</summary>
    internal static class LzssDecoder
    {
        private const int RingBufferSize = 4096;
        private const int LongestMatch = 18;

        /// <summary>展開します。圧縮データが途中で終わっている場合は false を返します。</summary>
        public static bool TryDecode(byte[] source, int offset, int length, int decodedLength, out byte[] decoded)
        {
            decoded = null;

            // フラグ 1 バイトと一致情報 2 バイト × 8 の計 17 バイトから、最大 18 × 8 バイトに展開される。
            // 壊れたファイルで巨大な配列を確保しないよう、あり得ない大きさは先に弾く。
            if (decodedLength > (length / 17L + 1) * LongestMatch * 8)
            {
                return false;
            }

            var result = new byte[decodedLength];
            var ring = new byte[RingBufferSize];
            var ringIndex = RingBufferSize - LongestMatch;
            var index = offset;
            var end = offset + length;
            var written = 0;
            var flags = 0;
            while (written < decodedLength)
            {
                // 上位の 8 ビットは、フラグを 8 個使い切ったことを知るための目印。
                flags >>= 1;
                if ((flags & 0x100) == 0)
                {
                    if (index >= end)
                    {
                        return false;
                    }

                    flags = source[index++] | 0xFF00;
                }

                if ((flags & 1) != 0)
                {
                    if (index >= end)
                    {
                        return false;
                    }

                    var value = source[index++];
                    result[written++] = value;
                    ring[ringIndex] = value;
                    ringIndex = (ringIndex + 1) % RingBufferSize;
                }
                else
                {
                    if (index + 1 >= end)
                    {
                        return false;
                    }

                    var low = source[index++];
                    var high = source[index++];
                    var position = low | ((high & 0xF0) << 4);
                    var matchLength = (high & 0x0F) + 3;
                    for (var i = 0; i < matchLength && written < decodedLength; i++)
                    {
                        var value = ring[(position + i) % RingBufferSize];
                        result[written++] = value;
                        ring[ringIndex] = value;
                        ringIndex = (ringIndex + 1) % RingBufferSize;
                    }
                }
            }

            decoded = result;
            return true;
        }
    }
}
