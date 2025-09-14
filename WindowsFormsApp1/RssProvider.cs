using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace WindowsFormsApp1
{
    internal static class RssProvider
    {
        // Nhiều nguồn dự phòng (ít bị chặn hơn)
        private static readonly string[] SRC_MB =
        {
            "https://www.minhngoc.net.vn/rss/xo-so-mien-bac.rss",
            "https://r.jina.ai/http://www.minhngoc.net.vn/rss/xo-so-mien-bac.rss",
            "https://xskt.com.vn/rss-feed/mien-bac-xsmb.rss"
        };
        private static readonly string[] SRC_MT =
        {
            "https://www.minhngoc.net.vn/rss/xo-so-mien-trung.rss",
            "https://r.jina.ai/http://www.minhngoc.net.vn/rss/xo-so-mien-trung.rss",
            "https://xskt.com.vn/rss-feed/mien-trung-xsmt.rss"
        };
        private static readonly string[] SRC_MN =
        {
            "https://www.minhngoc.net.vn/rss/xo-so-mien-nam.rss",
            "https://r.jina.ai/http://www.minhngoc.net.vn/rss/xo-so-mien-nam.rss",
            "https://xskt.com.vn/rss-feed/mien-nam-xsmn.rss"
        };

        private static readonly HttpClient http = Create();

        private static HttpClient Create()
        {
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12 |
                System.Net.SecurityProtocolType.Tls11 |
                System.Net.SecurityProtocolType.Tls;

            // Dùng proxy hệ thống nếu có (qua tường lửa công ty)
            var sysProxy = WebRequest.DefaultWebProxy;
            if (sysProxy != null)
                sysProxy.Credentials = CredentialCache.DefaultCredentials;

            var h = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                AllowAutoRedirect = true,
                UseCookies = true,
                Proxy = sysProxy,
                UseProxy = (sysProxy != null)
            };

            var c = new HttpClient(h);
            c.Timeout = TimeSpan.FromSeconds(25);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            c.DefaultRequestHeaders.Accept.ParseAdd("application/rss+xml, application/xml, text/xml, */*");
            c.DefaultRequestHeaders.AcceptEncoding.ParseAdd("gzip, deflate");
            c.DefaultRequestHeaders.AcceptLanguage.ParseAdd("vi-VN,vi;q=0.9,en-US;q=0.8");
            return c;
        }

        private static IEnumerable<string> GetSources(string region)
        {
            var m = (region ?? "Bac").Trim().ToLowerInvariant();
            if (m == "trung") return SRC_MT;
            if (m == "nam") return SRC_MN;
            return SRC_MB;
        }

        public static async Task<Dictionary<string, List<string>>> GetByDateAsync(string region, DateTime date)
        {
            Exception lastErr = null;

            foreach (var url in GetSources(region))
            {
                try
                {
                    var raw = await http.GetStringAsync(url).ConfigureAwait(false);
                    if (LooksLikeHtml(raw))
                        throw new Exception("Nguon tra ve HTML (co the bi chan).");

                    var xml = SanitizeRss(raw);

                    var doc = new XmlDocument { XmlResolver = null };
                    var settings = new XmlReaderSettings
                    {
                        DtdProcessing = DtdProcessing.Ignore,
                        IgnoreComments = true,
                        IgnoreWhitespace = true
                    };

                    try
                    {
                        using (var xr = XmlReader.Create(new System.IO.StringReader(xml), settings))
                            doc.Load(xr);
                    }
                    catch
                    {
                        // fallback: sửa <br> & quấn CDATA trong description
                        xml = ForceWrapDescriptionCdata(FixBadHtmlInDescription(raw));
                        using (var xr = XmlReader.Create(new System.IO.StringReader(xml), settings))
                            doc.Load(xr);
                    }

                    var items = doc.GetElementsByTagName("item");
                    if (items.Count == 0) throw new Exception("RSS khong co <item>.");

                    // chọn item sát ngày nhất
                    XmlNode found = null;
                    double best = double.MaxValue;
                    foreach (XmlNode item in items)
                    {
                        string pub = item["pubDate"] != null ? item["pubDate"].InnerText : "";
                        DateTime dt;
                        if (DateTime.TryParse(pub, out dt))
                        {
                            var diff = Math.Abs((dt.Date - date.Date).TotalDays);
                            if (diff < best) { best = diff; found = item; }
                        }
                    }
                    if (found == null) found = items[0];

                    string desc = "";
                    var descNode = found["description"];
                    if (descNode != null)
                    {
                        if (descNode.FirstChild is XmlCDataSection cd && !string.IsNullOrEmpty(cd.Value)) desc = cd.Value;
                        else desc = descNode.InnerText ?? "";
                    }

                    var parsed = ParseDescription(desc);
                    if (parsed.Count > 0) return parsed;
                    lastErr = new Exception("Parse duoc RSS nhung khong thay so.");
                }
                catch (Exception ex)
                {
                    lastErr = ex; // thử nguồn tiếp
                }
            }

            throw new Exception("Khong lay duoc RSS tu cac nguon du phong. Ly do cuoi: " + (lastErr?.Message ?? "unknown"));
        }

        // ------------ Helpers ------------
        private static bool LooksLikeHtml(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            var t = s.TrimStart();
            if (t.StartsWith("<!DOCTYPE html", StringComparison.OrdinalIgnoreCase)) return true;
            if (t.StartsWith("<html", StringComparison.OrdinalIgnoreCase)) return true;
            if (t.IndexOf("<div", StringComparison.OrdinalIgnoreCase) >= 0 &&
                t.IndexOf("<rss", StringComparison.OrdinalIgnoreCase) < 0) return true;
            return false;
        }

        private static string SanitizeRss(string xml)
        {
            if (xml == null) return "";
            xml = xml.Trim('\uFEFF', '\u200B', '\u0000');
            xml = Regex.Replace(xml, @"&(?!amp;|lt;|gt;|apos;|quot;|#\d+;|#x[0-9A-Fa-f]+;)", "&amp;");
            xml = FixBadHtmlInDescription(xml);
            xml = ForceWrapDescriptionCdata(xml);
            return xml;
        }

        private static string FixBadHtmlInDescription(string xml)
        {
            // chuẩn hoá <br> / </br> trong description
            return Regex.Replace(
                xml ?? "",
                @"(<description[^>]*>)(.*?)(</description>)",
                m =>
                {
                    var head = m.Groups[1].Value;
                    var body = m.Groups[2].Value;
                    var tail = m.Groups[3].Value;

                    body = Regex.Replace(body, @"</\s*br\s*>", "", RegexOptions.IgnoreCase);
                    body = Regex.Replace(body, @"<\s*br\s*>", "<br/>", RegexOptions.IgnoreCase);

                    return head + body + tail;
                },
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );
        }

        private static string ForceWrapDescriptionCdata(string xml)
        {
            // nếu description chứa HTML mà không phải CDATA → quấn lại
            return Regex.Replace(
                xml ?? "",
                @"(<description[^>]*>)(.*?)(</description>)",
                m =>
                {
                    var head = m.Groups[1].Value;
                    var body = m.Groups[2].Value;
                    var tail = m.Groups[3].Value;

                    if (body.IndexOf("<![CDATA[", StringComparison.OrdinalIgnoreCase) >= 0)
                        return m.Value;

                    body = body.Replace("]]>", "]]]]><![CDATA[>");
                    return head + "<![CDATA[" + body + "]]>" + tail;
                },
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );
        }

        // >>> Parser MỚI: cắt theo NHÃN KẾ TIẾP (lookahead) để mỗi giải là một khối riêng
        private static Dictionary<string, List<string>> ParseDescription(string html)
        {
            string t = Regex.Replace(html ?? "", @"(?i)<br\s*/?>", " ");
            t = Regex.Replace(t, "<.*?>", " ");
            t = WebUtility.HtmlDecode(t);
            t = Regex.Replace(t, @"\s+", " ").Trim();

            var result = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            const string LABEL = @"(ĐB|Đặc\s*biệt|Giải\s*nhất|Giải\s*nhì|Giải\s*ba|Giải\s*tư|Giải\s*năm|Giải\s*sáu|Giải\s*bảy|Giải\s*tám|Giải\s*chín|[1-9])";
            var rx = new Regex(LABEL + @"\s*:?\s*(.*?)(?=" + LABEL + @"\s*:|$)",
                               RegexOptions.IgnoreCase | RegexOptions.Singleline);

            var ms = rx.Matches(t);
            foreach (Match m in ms)
            {
                var lab = m.Groups[1].Value;
                var body = m.Groups[2].Value;

                var prize = PrizeMap.Normalize(lab);
                if (prize == null) continue;

                var nums = Regex.Matches(body, @"\b\d{2,6}\b")
                                .Cast<Match>().Select(x => x.Value).ToList();

                if (!result.ContainsKey(prize)) result[prize] = new List<string>();
                result[prize].AddRange(nums);
            }
            return result;
        }
    }
}
