using System;
using System.Collections.Generic;
using System.Linq;

namespace WindowsFormsApp1
{
    // Kết quả 1 giải
    public class PrizeResult
    {
        public string Prize { get; set; }            // "Dac Biet","Nhat",...
        public List<string> Numbers { get; set; }    // danh sách số
    }

    // Kết quả theo miền/tỉnh trong 1 ngày (đang không dùng chi tiết trong FormTongHop)
    public class RegionResult
    {
        public DateTime Date { get; set; }
        public string Region { get; set; }   // "Bac","Trung","Nam"
        public string Province { get; set; } // có thể rỗng
        public List<PrizeResult> Prizes { get; set; } = new List<PrizeResult>();
    }

    public static class PrizeMap
    {
        // THỨ TỰ CHUẨN: luôn đủ 10 hàng (ĐB → Chín)
        public static readonly string[] ORDER_10 = {
            "Dac Biet","Nhat","Nhi","Ba","Tu","Nam","Sau","Bay","Tam","Chin"
        };

        // Chuẩn hoá các nhãn giải về key chuẩn ở trên
        public static string Normalize(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            var t = raw.Trim().ToLowerInvariant();

            if (t.StartsWith("đb") || t.StartsWith("dac") || t.Contains("đặc")) return "Dac Biet";
            if (t == "1" || t.Contains("nhất") || t.Contains("nhat")) return "Nhat";
            if (t == "2" || t.Contains("nhì") || t.Contains("nhi")) return "Nhi";
            if (t == "3" || t.Contains("ba")) return "Ba";
            if (t == "4" || t.Contains("tư") || t.Contains("tu")) return "Tu";
            if (t == "5" || t.Contains("năm") || t.Contains("nam")) return "Nam";
            if (t == "6" || t.Contains("sáu") || t.Contains("sau")) return "Sau";
            if (t == "7" || t.Contains("bảy") || t.Contains("bay")) return "Bay";
            if (t == "8" || t.Contains("tám") || t.Contains("tam")) return "Tam";
            if (t == "9" || t.Contains("chín") || t.Contains("chin")) return "Chin";

            return null; // nhãn lạ thì bỏ qua
        }

    }
}
