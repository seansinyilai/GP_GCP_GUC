using System;
using System.Collections.Generic;
using System.Text;

namespace GP_GCP_GUC
{
    /// <summary> S1F3 擴充格式設定（存於 MongoDB GCP_GUC / SYS / EquipmentID）</summary>
    public class S1F3Setting
    {
        /// <summary> S1F3 擴充格式要比對的設備 ID；空白表示不檢查</summary>
        public string EquipmentID { get; set; } = string.Empty;
    }

    /// <summary> S1F3 轉換結果</summary>
    public class S1F3ConvertResult
    {
        /// <summary> 是否為 L,2 &lt;A 設備ID&gt; &lt;L,n SVID...&gt; 擴充格式</summary>
        public bool HasEquipmentId { get; set; }
        /// <summary> 擴充格式時的設備 ID</summary>
        public string EquipmentId { get; set; }
        /// <summary> 是否有把 ASCII 的 SVID 轉成 U4</summary>
        public bool AsciiSvidConverted { get; set; }
        /// <summary> 轉換後要交給 QuickGEM 的標準 S1F3 內容；與原內容相同時為原陣列</summary>
        public byte[] StandardBody { get; set; }
        /// <summary> 無法轉換時的原因（例如 ASCII SVID 不是數字）；可轉換時為 null</summary>
        public string Error { get; set; }
        /// <summary> 內容是否有被改寫</summary>
        public bool Changed => HasEquipmentId || AsciiSvidConverted;
    }

    /// <summary>
    /// 處理客戶擴充的 S1F3 格式，轉成 QuickGEM 認得的標準格式 L,n &lt;U4 SVID...&gt;：
    /// 1. 外層 L,2 &lt;A 設備ID&gt; &lt;L,n SVID...&gt;：拆出設備 ID，只保留內層 SVID List。
    /// 2. SVID 為 ASCII（例如 &lt;A "1000"&gt;）：轉成 &lt;U4 1000&gt;。QuickGEM 的 SVID 固定為 U4，無法用設定變更。
    /// </summary>
    public static class S1F3Extension
    {
        private const int FormatCodeList = SecsIIItem.List;
        private const int FormatCodeAscii = SecsIIItem.Ascii;
        /// <summary> SECS-II U4 的格式位元組（格式碼 0x2C、1 個長度位元組）</summary>
        private const byte FormatByteU4 = 0xB1;

        /// <summary> 把收到的 S1F3 內容轉成標準格式</summary>
        public static S1F3ConvertResult Convert(byte[] raw)
        {
            var result = new S1F3ConvertResult { StandardBody = raw };
            if (raw == null || raw.Length == 0)
                return result;

            byte[] body = raw;
            if (TryUnwrapEquipmentId(raw, out byte[] inner, out string equipmentId))
            {
                result.HasEquipmentId = true;
                result.EquipmentId = equipmentId;
                body = inner;
            }

            byte[] converted = ConvertAsciiSvidToU4(body, out bool anyAscii, out string error);
            if (error != null)
            {
                result.Error = error;
                result.StandardBody = body;
                return result;
            }
            result.AsciiSvidConverted = anyAscii;
            result.StandardBody = converted;
            return result;
        }

        /// <summary> 外層為 L,2 &lt;A 設備ID&gt; &lt;L,n ...&gt; 時，取出設備 ID 與內層 List 的位元組</summary>
        private static bool TryUnwrapEquipmentId(byte[] raw, out byte[] inner, out string equipmentId)
        {
            inner = null;
            equipmentId = null;
            int pos = 0;
            // 外層必須是 L,2
            if (!TryReadItemHeader(raw, ref pos, out int code, out int length) || code != FormatCodeList || length != 2)
                return false;
            // 第一個元素必須是 ASCII（設備 ID）
            if (!TryReadItemHeader(raw, ref pos, out code, out length) || code != FormatCodeAscii || pos + length > raw.Length)
                return false;
            string id = Encoding.ASCII.GetString(raw, pos, length);
            pos += length;
            // 第二個元素必須是 List（SVID 清單），從這裡到結尾就是標準 S1F3 的內容
            int innerStart = pos;
            if (!TryReadItemHeader(raw, ref pos, out code, out _) || code != FormatCodeList)
                return false;

            inner = new byte[raw.Length - innerStart];
            Array.Copy(raw, innerStart, inner, 0, inner.Length);
            equipmentId = id;
            return true;
        }

        /// <summary>
        /// 把 L,n &lt;SVID...&gt; 中的 ASCII SVID 轉成 U4；其他型別原樣保留。
        /// 內容不是 List、或沒有 ASCII 項目時回傳原陣列。
        /// </summary>
        private static byte[] ConvertAsciiSvidToU4(byte[] body, out bool anyAscii, out string error)
        {
            anyAscii = false;
            error = null;
            int pos = 0;
            if (!TryReadItemHeader(body, ref pos, out int code, out int count) || code != FormatCodeList)
                return body;

            var output = new List<byte>(body.Length + count * 4);
            output.AddRange(EncodeHeader(FormatCodeList, count));
            for (int i = 0; i < count; i++)
            {
                int itemStart = pos;
                if (!TryReadItemHeader(body, ref pos, out int itemCode, out int itemLength) || pos + itemLength > body.Length)
                    return body; // 結構不完整，交給 QuickGEM 依原本方式判斷
                if (itemCode == FormatCodeList)
                    return body; // SVID 不會是 List，結構不符就不改
                if (itemCode == FormatCodeAscii)
                {
                    string text = Encoding.ASCII.GetString(body, pos, itemLength).Trim();
                    if (!uint.TryParse(text, out uint svid))
                    {
                        error = $"第 {i + 1} 個 SVID \"{text}\" 不是數字，無法轉成 U4";
                        return body;
                    }
                    anyAscii = true;
                    output.Add(FormatByteU4);
                    output.Add(4);
                    output.Add((byte)(svid >> 24));
                    output.Add((byte)(svid >> 16));
                    output.Add((byte)(svid >> 8));
                    output.Add((byte)svid);
                }
                else
                {
                    for (int b = itemStart; b < pos + itemLength; b++)
                        output.Add(body[b]);
                }
                pos += itemLength;
            }
            return anyAscii ? output.ToArray() : body;
        }

        private static bool TryReadItemHeader(byte[] raw, ref int pos, out int formatCode, out int length)
            => SecsIIItem.TryReadHeader(raw, ref pos, out formatCode, out length);

        private static byte[] EncodeHeader(int formatCode, int length)
            => SecsIIItem.EncodeHeader(formatCode, length);

        /// <summary> 比對設備 ID（忽略前後空白，ASCII 欄位常以空白補齊長度）</summary>
        public static bool IsEquipmentIdMatch(string received, string expected)
        {
            return string.Equals((received ?? string.Empty).Trim(), (expected ?? string.Empty).Trim(), StringComparison.Ordinal);
        }
    }
}
