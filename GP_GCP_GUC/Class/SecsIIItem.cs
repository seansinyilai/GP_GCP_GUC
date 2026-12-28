using System;

namespace GP_GCP_GUC
{
    /// <summary> SECS-II 項目編碼的共用工具（格式碼 = 格式位元組 >> 2）</summary>
    internal static class SecsIIItem
    {
        public const int List = 0x00;
        public const int Binary = 0x08;
        public const int Boolean = 0x09;
        public const int Ascii = 0x10;
        public const int I8 = 0x18;
        public const int I1 = 0x19;
        public const int I2 = 0x1A;
        public const int I4 = 0x1C;
        public const int F8 = 0x20;
        public const int F4 = 0x24;
        public const int U8 = 0x28;
        public const int U1 = 0x29;
        public const int U2 = 0x2A;
        public const int U4 = 0x2C;

        /// <summary> 讀取項目表頭（格式位元組＋1~3 個長度位元組），pos 移到資料開頭</summary>
        public static bool TryReadHeader(byte[] raw, ref int pos, out int formatCode, out int length)
        {
            formatCode = 0;
            length = 0;
            if (raw == null || pos >= raw.Length)
                return false;
            byte format = raw[pos];
            int lengthBytes = format & 0x03;
            if (lengthBytes == 0 || pos + 1 + lengthBytes > raw.Length)
                return false;
            formatCode = format >> 2;
            for (int i = 0; i < lengthBytes; i++)
                length = (length << 8) | raw[pos + 1 + i];
            pos += 1 + lengthBytes;
            return true;
        }

        /// <summary> 產生項目表頭（自動選擇長度位元組數）</summary>
        public static byte[] EncodeHeader(int formatCode, int length)
        {
            if (length <= 0xFF)
                return new[] { (byte)((formatCode << 2) | 1), (byte)length };
            if (length <= 0xFFFF)
                return new[] { (byte)((formatCode << 2) | 2), (byte)(length >> 8), (byte)length };
            return new[] { (byte)((formatCode << 2) | 3), (byte)(length >> 16), (byte)(length >> 8), (byte)length };
        }

        /// <summary> 單一整數項目（U1/U2/U4/U8/I1/I2/I4/I8）的位元組數；非整數型別回傳 0</summary>
        public static int IntegerSize(int formatCode)
        {
            switch (formatCode)
            {
                case U1: case I1: return 1;
                case U2: case I2: return 2;
                case U4: case I4: return 4;
                case U8: case I8: return 8;
                default: return 0;
            }
        }

        /// <summary> 把單一整數項目的資料轉成十進位字串（大端序）</summary>
        public static bool TryReadIntegerAsString(byte[] raw, int dataPos, int formatCode, int length, out string text)
        {
            text = null;
            int size = IntegerSize(formatCode);
            if (size == 0 || length != size || dataPos + size > raw.Length)
                return false;
            ulong value = 0;
            for (int i = 0; i < size; i++)
                value = (value << 8) | raw[dataPos + i];
            bool signed = formatCode == I1 || formatCode == I2 || formatCode == I4 || formatCode == I8;
            if (signed)
            {
                int shift = 64 - size * 8;
                text = (((long)(value << shift)) >> shift).ToString();
            }
            else
                text = value.ToString();
            return true;
        }
    }
}
