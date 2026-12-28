using System;
using System.Collections.Generic;
using System.Text;

namespace GP_GCP_GUC
{
    /// <summary>
    /// 客戶要求的 S6F11 格式：去掉 DATAID，CEID 改為 ASCII。
    /// QuickGEM 產生的標準格式  L,3 &lt;DATAID&gt; &lt;U4 CEID&gt; &lt;L,n 報告...&gt;
    /// 轉換後送給 Host 的格式    L,2 &lt;A CEID&gt; &lt;L,n 報告...&gt;（報告內容原樣保留）
    /// </summary>
    public static class S6F11Extension
    {
        /// <summary> 轉換 S6F11 內容</summary>
        /// <param name="raw">QuickGEM 產生的 S6F11 SECS-II 內容</param>
        /// <param name="error">無法轉換時的原因；成功時為 null</param>
        /// <returns>轉換後的內容；無法轉換時回傳原陣列</returns>
        public static byte[] Convert(byte[] raw, out string error)
        {
            error = null;
            int pos = 0;
            // 外層 L,3
            if (!SecsIIItem.TryReadHeader(raw, ref pos, out int code, out int length) || code != SecsIIItem.List || length != 3)
            {
                error = "外層不是 L,3（可能已是轉換後格式或結構不符）";
                return raw;
            }
            // 第 1 項 DATAID：整數或 ASCII 皆可，直接略過
            if (!SecsIIItem.TryReadHeader(raw, ref pos, out code, out length) || pos + length > raw.Length || code == SecsIIItem.List)
            {
                error = "DATAID 結構不符";
                return raw;
            }
            pos += length;
            // 第 2 項 CEID：整數轉成十進位字串；已是 ASCII 則沿用
            if (!SecsIIItem.TryReadHeader(raw, ref pos, out code, out length) || pos + length > raw.Length)
            {
                error = "CEID 結構不符";
                return raw;
            }
            string ceid;
            if (code == SecsIIItem.Ascii)
                ceid = Encoding.ASCII.GetString(raw, pos, length);
            else if (!SecsIIItem.TryReadIntegerAsString(raw, pos, code, length, out ceid))
            {
                error = $"CEID 型別無法轉換（格式碼 0x{code:X2}，長度 {length}）";
                return raw;
            }
            pos += length;
            // 第 3 項 報告 List：從這裡到結尾原樣保留
            int reportStart = pos;
            if (!SecsIIItem.TryReadHeader(raw, ref pos, out code, out _) || code != SecsIIItem.List)
            {
                error = "報告清單不是 List";
                return raw;
            }

            byte[] ceidBytes = Encoding.ASCII.GetBytes(ceid);
            var output = new List<byte>(raw.Length + ceidBytes.Length);
            output.AddRange(SecsIIItem.EncodeHeader(SecsIIItem.List, 2));
            output.AddRange(SecsIIItem.EncodeHeader(SecsIIItem.Ascii, ceidBytes.Length));
            output.AddRange(ceidBytes);
            for (int i = reportStart; i < raw.Length; i++)
                output.Add(raw[i]);
            return output.ToArray();
        }
    }
}
