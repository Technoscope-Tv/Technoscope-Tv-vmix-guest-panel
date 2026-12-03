// Technoscope vMix Guest Panel
// by Kamil Özgen · Technoscope — MIT License
// 3 konuklu vMix yayın grafiği (Web Browser girişi) için kontrol programı (Windows, .NET Framework 4.x)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Technoscope vMix Guest Panel")]
[assembly: AssemblyProduct("Technoscope vMix Guest Panel")]
[assembly: AssemblyCompany("Kamil Özgen · Technoscope")]
[assembly: AssemblyCopyright("© 2026 Kamil Özgen · Technoscope")]
[assembly: AssemblyDescription("3 konuklu vMix yayın grafiği kontrol programı")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace Technoscope
{
    static class Dil
    {
        public static int K;
        public static readonly string[] Kodlar = { "tr", "en", "de" };
        public static readonly string[] Adlar = { "Türkçe", "English", "Deutsch" };
        public static string T(string tr, string en, string de) { return K == 1 ? en : K == 2 ? de : tr; }
        public static System.Globalization.CultureInfo Kultur { get { return new System.Globalization.CultureInfo(K == 1 ? "en-US" : K == 2 ? "de-DE" : "tr-TR"); } }

        // Kayıtlı dil; yoksa Windows'un dili
        public static void Yukle(string dosya)
        {
            string w = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            K = w == "tr" ? 0 : w == "de" ? 2 : 1;
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                        if (s.StartsWith("AYAR|dil|")) { int i = Array.IndexOf(Kodlar, s.Substring(9)); if (i >= 0) K = i; }
            }
            catch { }
        }
    }


    // Koyu / açık tema. İlk açılışta Windows'un temasına uyar, sonra seçim hatırlanır.
    static class Tema
    {
        public static bool Koyu;

        public static Color Zemin { get { return Koyu ? Color.FromArgb(28, 30, 34) : Color.FromArgb(244, 247, 251); } }
        public static Color Yuzey { get { return Koyu ? Color.FromArgb(38, 41, 46) : Color.White; } }
        public static Color Giris { get { return Koyu ? Color.FromArgb(22, 24, 28) : Color.White; } }
        public static Color Dugme { get { return Koyu ? Color.FromArgb(54, 58, 66) : SystemColors.Control; } }
        public static Color Kenar { get { return Koyu ? Color.FromArgb(78, 84, 94) : Color.FromArgb(200, 205, 212); } }
        public static Color Metin { get { return Koyu ? Color.FromArgb(228, 232, 238) : Color.FromArgb(40, 50, 65); } }
        public static Color Ikincil { get { return Koyu ? Color.FromArgb(160, 170, 185) : Color.FromArgb(60, 70, 85); } }
        public static Color Yesil { get { return Koyu ? Color.FromArgb(95, 210, 135) : Color.FromArgb(20, 130, 70); } }
        public static Color Kirmizi { get { return Koyu ? Color.FromArgb(255, 120, 120) : Color.FromArgb(200, 40, 40); } }
        public static Color SatirDolu { get { return Koyu ? Color.FromArgb(82, 40, 42) : Color.FromArgb(253, 228, 225); } }
        public static Color SatirBos { get { return Koyu ? Color.FromArgb(30, 66, 46) : Color.FromArgb(226, 245, 233); } }
        public static readonly Color Mavi = Color.FromArgb(30, 144, 255);
        public static readonly Color Baslik = Color.FromArgb(8, 16, 32);

        // Kayıtlı tema; yoksa Windows'un "uygulama modu"
        public static void Yukle(string dosya)
        {
            Koyu = false;
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var v = k == null ? null : k.GetValue("AppsUseLightTheme");
                    if (v is int) Koyu = (int)v == 0;
                }
            }
            catch { }
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                        if (s.StartsWith("AYAR|tema|")) Koyu = s.Substring(10) == "koyu";
            }
            catch { }
        }

        public static string AyarSatiri() { return "AYAR|tema|" + (Koyu ? "koyu" : "acik"); }

        // Başlıktaki ☾ / ☀ düğmesi
        public static Button Dugmesi(Point konum, Action degisti)
        {
            var b = new Button
            {
                Text = Koyu ? "☀" : "☾", Location = konum, Size = new Size(30, 24), Tag = "sabit",
                FlatStyle = FlatStyle.Flat, BackColor = Baslik, ForeColor = Color.White, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Symbol", 10f), TabStop = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            new ToolTip().SetToolTip(b, Koyu ? Dil.T("Açık tema", "Light theme", "Helles Design") : Dil.T("Koyu tema", "Dark theme", "Dunkles Design"));
            b.Click += (o, e) => { Koyu = !Koyu; degisti(); };
            return b;
        }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);

        static void TutamactaCalistir(Control c, Action<Control> is_)
        {
            if (c.IsHandleCreated) { try { is_(c); } catch { } }
            else c.HandleCreated += (o, e) => { try { is_(c); } catch { } };
        }

        // Pencereyi ve içindeki her şeyi seçili temaya boya
        public static void Uygula(Form f)
        {
            f.BackColor = Zemin; f.ForeColor = Metin;
            if (Koyu)
                TutamactaCalistir(f, c =>
                {
                    int v = 1;
                    if (DwmSetWindowAttribute(c.Handle, 20, ref v, 4) != 0) DwmSetWindowAttribute(c.Handle, 19, ref v, 4);
                });
            foreach (Control c in f.Controls) Boya(c);
        }

        static void KoyuKaydirma(Control c)
        {
            if (Koyu) TutamactaCalistir(c, k => SetWindowTheme(k.Handle, "DarkMode_Explorer", null));
        }

        static void Boya(Control c)
        {
            if ("baslik".Equals(c.Tag) || "sabit".Equals(c.Tag)) return;
            if (c is Button)
            {
                var b = (Button)c;
                if (Koyu) { b.FlatStyle = FlatStyle.Flat; b.BackColor = Dugme; b.ForeColor = Metin; b.FlatAppearance.BorderColor = Kenar; }
            }
            else if (c is TextBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
                KoyuKaydirma(c);
            }
            else if (c is ComboBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((ComboBox)c).FlatStyle = FlatStyle.Flat;
            }
            else if (c is ListBox) { c.BackColor = Giris; c.ForeColor = Metin; if (Koyu) ((ListBox)c).BorderStyle = BorderStyle.FixedSingle; KoyuKaydirma(c); }
            else if (c is ListView) { c.BackColor = Giris; c.ForeColor = Metin; ListeBasligi((ListView)c); KoyuKaydirma(c); }
            else if (c is GroupBox) { c.ForeColor = Metin; if (Koyu) ((GroupBox)c).FlatStyle = FlatStyle.Flat; }
            else if (c is CheckBox || c is RadioButton) c.ForeColor = Metin;
            else if (c is LinkLabel) { }
            else if (c is Label) c.ForeColor = c.ForeColor.ToArgb() == Color.FromArgb(60, 70, 85).ToArgb() ? Ikincil : Metin;
            else if (c is NumericUpDown) { c.BackColor = Giris; c.ForeColor = Metin; if (Koyu) ((NumericUpDown)c).BorderStyle = BorderStyle.FixedSingle; }
            else if (c is UserControl || c is Panel) c.BackColor = Yuzey;
            foreach (Control k in c.Controls) Boya(k);
        }

        // Koyu temada liste başlıklarını da koyu çiz
        static void ListeBasligi(ListView lv)
        {
            if (!Koyu) return;
            lv.OwnerDraw = true;
            lv.DrawColumnHeader += (o, e) =>
            {
                using (var b = new SolidBrush(Dugme)) e.Graphics.FillRectangle(b, e.Bounds);
                using (var p = new Pen(Kenar)) e.Graphics.DrawLine(p, e.Bounds.Right - 1, e.Bounds.Top + 3, e.Bounds.Right - 1, e.Bounds.Bottom - 4);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, lv.Font, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), Metin,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            };
            lv.DrawItem += (o, e) => e.DrawDefault = true;
            lv.DrawSubItem += (o, e) => e.DrawDefault = true;
        }
    }


    // ================= Ayarlar =================
    class Konuk
    {
        public string Ad = "", Unvan = "";
        public bool Goster = true;
    }

    class Ayar
    {
        public Konuk[] K = { new Konuk(), new Konuk(), new Konuk() };
        public string GundemEtiketi = "GÜNDEM", Baslik = "", Kayan = "";
        public int KayanSure = 28;
        public string UstEtiket = "TECHNOSCOPE • CANLI YAYIN STÜDYOSU";
        public bool UstGoster = true;
        public string CanliEtiketi = "CANLI";
        public bool CanliGoster = true, SaatGoster = true;
        public string Yer = "";
        public bool YerGoster = true;
        public int Logo;              // 0 yuvarlak, 1 banner, 2 kendi logom
        public string OzelLogo = "";  // kaynak dosyanın tam yolu
        public int OzelSekil;         // 0 yuvarlak, 1 yatay
        public int Cozunurluk;        // 0 2160p, 1 1080p
        public string Klasor = "";
        public bool Otomatik;
        public List<Konuk> Liste = new List<Konuk>();
    }

    // Ayar dosyası: düz metin, satır başına bir değer (diğer Technoscope araçlarıyla aynı biçim)
    static class Depo
    {
        static string Tek(string s) { return (s ?? "").Replace("\r", " ").Replace("\n", " "); }

        public static void Kaydet(string dosya, Ayar a)
        {
            var l = new List<string> { "AYAR|dil|" + Dil.Kodlar[Dil.K], Tema.AyarSatiri() };
            Action<string, object> n = (k, v) => l.Add("N|" + k + "|" + Tek(Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture)));
            for (int i = 0; i < 3; i++) { n("k" + i + "ad", a.K[i].Ad); n("k" + i + "unvan", a.K[i].Unvan); n("k" + i + "goster", a.K[i].Goster ? 1 : 0); }
            n("gundemEtiketi", a.GundemEtiketi); n("baslik", a.Baslik); n("kayan", a.Kayan); n("kayanSure", a.KayanSure);
            n("ust", a.UstEtiket); n("ustGoster", a.UstGoster ? 1 : 0); n("canli", a.CanliEtiketi); n("canliGoster", a.CanliGoster ? 1 : 0);
            n("saat", a.SaatGoster ? 1 : 0); n("yer", a.Yer); n("yerGoster", a.YerGoster ? 1 : 0);
            n("logo", a.Logo); n("ozelLogo", a.OzelLogo); n("ozelSekil", a.OzelSekil); n("cozunurluk", a.Cozunurluk);
            n("klasor", a.Klasor); n("otomatik", a.Otomatik ? 1 : 0);
            foreach (var k in a.Liste) l.Add("L|" + Tek(k.Ad).Replace("|", "/") + "|" + Tek(k.Unvan));
            Directory.CreateDirectory(Path.GetDirectoryName(dosya));
            File.WriteAllLines(dosya, l.ToArray(), Encoding.UTF8);
        }

        public static Ayar Yukle(string dosya)
        {
            var a = new Ayar();
            var d = new Dictionary<string, string>();
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                    {
                        var p = s.Split(new[] { '|' }, 3);
                        if (p.Length != 3) continue;
                        if (p[0] == "N") d[p[1]] = p[2];
                        else if (p[0] == "L" && p[1].Trim() != "") a.Liste.Add(new Konuk { Ad = p[1], Unvan = p[2] });
                    }
            }
            catch { }
            if (d.Count == 0)
            {
                a.GundemEtiketi = Dil.T("GÜNDEM", "TOPIC", "THEMA");
                a.CanliEtiketi = Dil.T("CANLI", "LIVE", "LIVE");
                a.UstEtiket = Dil.T("TECHNOSCOPE • CANLI YAYIN STÜDYOSU", "TECHNOSCOPE • LIVE STUDIO", "TECHNOSCOPE • LIVE-STUDIO");
            }
            Func<string, string, string> al = (k, v) => { string x; return d.TryGetValue(k, out x) ? x : v; };
            Func<string, bool, bool> ev = (k, v) => al(k, v ? "1" : "0") == "1";
            Func<string, int, int, int, int> sayi = (k, v, min, max) => { int x; return int.TryParse(al(k, ""), out x) && x >= min && x <= max ? x : v; };
            for (int i = 0; i < 3; i++) { a.K[i].Ad = al("k" + i + "ad", ""); a.K[i].Unvan = al("k" + i + "unvan", ""); a.K[i].Goster = ev("k" + i + "goster", true); }
            a.GundemEtiketi = al("gundemEtiketi", a.GundemEtiketi); a.Baslik = al("baslik", ""); a.Kayan = al("kayan", "");
            a.KayanSure = sayi("kayanSure", 28, 5, 300);
            a.UstEtiket = al("ust", a.UstEtiket); a.UstGoster = ev("ustGoster", true);
            a.CanliEtiketi = al("canli", a.CanliEtiketi); a.CanliGoster = ev("canliGoster", true);
            a.SaatGoster = ev("saat", true); a.Yer = al("yer", ""); a.YerGoster = ev("yerGoster", true);
            a.Logo = sayi("logo", 0, 0, 2); a.OzelLogo = al("ozelLogo", ""); a.OzelSekil = sayi("ozelSekil", 0, 0, 1);
            a.Cozunurluk = sayi("cozunurluk", 0, 0, 1); a.Klasor = al("klasor", ""); a.Otomatik = ev("otomatik", false);
            return a;
        }
    }

    // ================= vMix şablonu ve ayarlar.js =================
    static class Cikti
    {
        public const string SablonAdi = "Technoscope_3Konuk_Overlay.html";
        public const string AyarAdi = "ayarlar.js";

        public static string Sablon()
        {
            var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("overlay.html");
            if (s == null) return null;
            using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd();
        }

        // JavaScript dizesi: tırnak, ters bölü, satır sonu ve </script> güvenli
        public static string Js(string s)
        {
            var sb = new StringBuilder("\"");
            foreach (char c in s ?? "")
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': break;
                    case '\t': sb.Append(' '); break;
                    case '<': sb.Append("\\u003c"); break;
                    case '\u2028': sb.Append("\\u2028"); break;
                    case '\u2029': sb.Append("\\u2029"); break;
                    default: if (c < ' ') sb.Append(' '); else sb.Append(c); break;
                }
            }
            return sb.Append('"').ToString();
        }

        static string B(bool b) { return b ? "true" : "false"; }

        public static string AyarlarJs(Ayar a, string ozelLogoAdresi)
        {
            var sb = new StringBuilder();
            sb.Append("// Technoscope vMix Guest Panel tarafından yazıldı · ").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append("\n");
            sb.Append("// Bu dosyayı elle düzenlemeyin; programdan değiştirin.\n");
            sb.Append("window.VMIX_CONFIG = {\n");
            sb.Append("  \"cozunurluk\": ").Append(Js(a.Cozunurluk == 1 ? "1080p" : "2160p")).Append(",\n");
            for (int i = 0; i < 3; i++)
                sb.Append("  \"konuk").Append(i + 1).Append("\": { \"isim\": ").Append(Js(a.K[i].Ad)).Append(", \"unvan\": ").Append(Js(a.K[i].Unvan))
                  .Append(", \"goster\": ").Append(B(a.K[i].Goster)).Append(" },\n");
            sb.Append("  \"gundemEtiketi\": ").Append(Js(a.GundemEtiketi)).Append(",\n");
            sb.Append("  \"yayinBasligi\": ").Append(Js(a.Baslik)).Append(",\n");
            sb.Append("  \"altKayanYazi\": ").Append(Js(a.Kayan)).Append(",\n");
            sb.Append("  \"kayanYaziSure\": ").Append(a.KayanSure).Append(",\n");
            sb.Append("  \"ustEtiket\": ").Append(Js(a.UstEtiket)).Append(", \"ustEtiketGoster\": ").Append(B(a.UstGoster)).Append(",\n");
            sb.Append("  \"canliEtiketi\": ").Append(Js(a.CanliEtiketi)).Append(", \"canliGoster\": ").Append(B(a.CanliGoster)).Append(",\n");
            sb.Append("  \"saatGoster\": ").Append(B(a.SaatGoster)).Append(",\n");
            sb.Append("  \"yerBilgisi\": ").Append(Js(a.Yer)).Append(", \"yerGoster\": ").Append(B(a.YerGoster)).Append(",\n");
            string tip = a.Logo == 1 ? "banner" : a.Logo == 2 && !string.IsNullOrEmpty(ozelLogoAdresi) ? "ozel" : "yuvarlak";
            sb.Append("  \"logoTipi\": ").Append(Js(tip)).Append(", \"ozelLogoYolu\": ").Append(Js(tip == "ozel" ? ozelLogoAdresi : ""))
              .Append(", \"ozelLogoSekli\": ").Append(Js(a.OzelSekil == 1 ? "banner" : "yuvarlak")).Append(",\n");
            sb.Append("  \"dil\": ").Append(Js(Dil.Kodlar[Dil.K])).Append("\n");
            sb.Append("};\n");
            return sb.ToString();
        }

        // Yarım yazılmış dosya okunmasın diye önce geçici dosyaya yaz, sonra yerine koy
        static void GuvenliYaz(string hedef, string metin)
        {
            var enc = new UTF8Encoding(false);
            string gecici = hedef + ".yaziliyor";
            File.WriteAllText(gecici, metin, enc);
            try
            {
                if (File.Exists(hedef)) File.Replace(gecici, hedef, null);
                else File.Move(gecici, hedef);
            }
            catch
            {
                File.Copy(gecici, hedef, true);
                try { File.Delete(gecici); } catch { }
            }
        }

        public static bool Kurulu(string klasor)
        {
            return !string.IsNullOrEmpty(klasor) && File.Exists(Path.Combine(klasor, SablonAdi));
        }

        public static void SablonKur(string klasor)
        {
            string s = Sablon();
            if (s == null) throw new Exception(Dil.T("Şablon programın içinde bulunamadı.", "Template not found inside the program.", "Vorlage im Programm nicht gefunden."));
            Directory.CreateDirectory(klasor);
            GuvenliYaz(Path.Combine(klasor, SablonAdi), s);
        }

        // Kendi logomu şablon klasörüne kopyalar ve sayfanın kullanacağı adresi döndürür
        static string LogoKopyala(Ayar a, string klasor)
        {
            if (a.Logo != 2 || string.IsNullOrEmpty(a.OzelLogo) || !File.Exists(a.OzelLogo)) return null;
            string uzanti = Path.GetExtension(a.OzelLogo).ToLowerInvariant();
            if (uzanti != ".png" && uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".webp" && uzanti != ".gif" && uzanti != ".svg") uzanti = ".png";
            string ad = "ozel_logo" + uzanti, hedef = Path.Combine(klasor, ad);
            var kaynak = new FileInfo(a.OzelLogo);
            bool ayni = string.Equals(Path.GetFullPath(a.OzelLogo), Path.GetFullPath(hedef), StringComparison.OrdinalIgnoreCase);
            if (!ayni)
            {
                var h = new FileInfo(hedef);
                if (!h.Exists || h.Length != kaynak.Length || h.LastWriteTimeUtc != kaynak.LastWriteTimeUtc)
                {
                    File.Copy(a.OzelLogo, hedef, true);
                    File.SetLastWriteTimeUtc(hedef, kaynak.LastWriteTimeUtc);
                }
            }
            // ?v=... dosya değişince tarayıcının eski resmi göstermesini önler
            return ad + "?v=" + kaynak.LastWriteTimeUtc.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture) + "-" + kaynak.Length;
        }

        public static void Yaz(Ayar a)
        {
            string klasor = a.Klasor;
            if (!Kurulu(klasor)) SablonKur(klasor);
            GuvenliYaz(Path.Combine(klasor, AyarAdi), AyarlarJs(a, LogoKopyala(a, klasor)));
        }

        public static string Url(string klasor)
        {
            if (string.IsNullOrEmpty(klasor)) return "";
            try { return new Uri(Path.Combine(klasor, SablonAdi)).AbsoluteUri; } catch { return ""; }
        }
    }


    static class Kilavuz
    {
        public static string Md(string kod)
        {
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("kilavuz-" + kod + ".md");
                if (s == null) return null;
                using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd();
            }
            catch { return null; }
        }

        static string Esc(string s) { return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;"); }

        static string Satir(string s)
        {
            s = Esc(s);
            s = Regex.Replace(s, @"`([^`]+)`", "<code>$1</code>");
            s = Regex.Replace(s, @"\*\*(.+?)\*\*", "<b>$1</b>");
            s = Regex.Replace(s, @"\[([^\]]+)\]\(([^)\s]+)\)", "<a href=\"$2\">$1</a>");
            return s;
        }

        // Kılavuzda kullanılan kadar Markdown: başlık {#id}, paragraf, liste, tablo, kod, alıntı. Resimler programda gösterilmez.
        public static string Html(string md)
        {
            var sb = new StringBuilder();
            var para = new List<string>(); string liste = null; List<string[]> tablo = null; bool kod = false;
            Action kapat = () =>
            {
                if (para.Count > 0) { sb.Append("<p>").Append(string.Join(" ", para)).Append("</p>\n"); para.Clear(); }
                if (liste != null) { sb.Append("</").Append(liste).Append(">\n"); liste = null; }
                if (tablo != null)
                {
                    sb.Append("<table>");
                    for (int i = 0; i < tablo.Count; i++)
                    {
                        sb.Append("<tr>");
                        foreach (var c in tablo[i]) sb.Append(i == 0 ? "<th>" : "<td>").Append(Satir(c)).Append(i == 0 ? "</th>" : "</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>\n"); tablo = null;
                }
            };
            foreach (var ham in (md ?? "").Replace("\r", "").Split('\n'))
            {
                if (kod) { if (ham.StartsWith("```")) { sb.Append("</pre>\n"); kod = false; } else sb.Append(Esc(ham)).Append("\n"); continue; }
                if (ham.StartsWith("```")) { kapat(); sb.Append("<pre>"); kod = true; continue; }
                string t = ham.Trim();
                if (t == "") { kapat(); continue; }
                var m = Regex.Match(t, @"^(#{1,3})\s+(.*?)(?:\s+\{#([\w-]+)\})?$");
                if (m.Success)
                {
                    kapat(); int n = m.Groups[1].Length;
                    sb.Append("<h").Append(n).Append(m.Groups[3].Success ? " id=\"" + m.Groups[3].Value + "\"" : "").Append(">").Append(Satir(m.Groups[2].Value)).Append("</h").Append(n).Append(">\n");
                    continue;
                }
                if (t.StartsWith("|"))
                {
                    if (tablo == null) { kapat(); tablo = new List<string[]>(); }
                    var h = t.Trim('|').Split('|').Select(x => x.Trim()).ToArray();
                    if (!h.All(x => Regex.IsMatch(x, @"^:?-+:?$"))) tablo.Add(h);
                    continue;
                }
                if (Regex.IsMatch(t, @"^!\[[^\]]*\]\([^)]+\)$")) { kapat(); continue; }
                m = Regex.Match(t, @"^([-*]|\d+\.)\s+(.*)$");
                if (m.Success)
                {
                    string tur = char.IsDigit(m.Groups[1].Value[0]) ? "ol" : "ul";
                    if (liste != tur) { kapat(); sb.Append("<").Append(tur).Append(">\n"); liste = tur; }
                    sb.Append("<li>").Append(Satir(m.Groups[2].Value)).Append("</li>\n");
                    continue;
                }
                if (t.StartsWith(">")) { kapat(); sb.Append("<blockquote>").Append(Satir(t.TrimStart('>').Trim())).Append("</blockquote>\n"); continue; }
                if (liste != null || tablo != null) kapat();
                para.Add(Satir(t));
            }
            kapat();
            if (kod) sb.Append("</pre>\n");
            return sb.ToString();
        }

        public static string Sayfa(string md, bool koyu)
        {
            string z = koyu ? "#1c1e22" : "#f4f7fb", y = koyu ? "#26292e" : "#ffffff", m = koyu ? "#e4e8ee" : "#283241", k = koyu ? "#4e545e" : "#c8cdd4", a = koyu ? "#9fd0ff" : "#1565c0", kz = koyu ? "#16181c" : "#eef2f7";
            return "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><style>" +
                "body{margin:0;background:" + z + ";color:" + m + ";font:15px/1.55 'Segoe UI',sans-serif}" +
                ".s{max-width:760px;margin:0 auto;padding:18px 26px 40px;background:" + y + ";min-height:100%}" +
                "h1{font:600 24px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:6px 0 4px;color:#1e90ff}" +
                "h2{font:600 19px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:28px 0 8px;padding-top:12px;border-top:1px solid " + k + "}" +
                "h3{font:600 16px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:18px 0 6px}" +
                "a{color:" + a + "}code{font:13px Consolas,monospace;background:" + kz + ";padding:1px 4px;border-radius:3px}" +
                "pre{font:13px/1.45 Consolas,monospace;background:" + kz + ";border:1px solid " + k + ";padding:10px 12px;overflow:auto}" +
                "table{border-collapse:collapse;width:100%;margin:8px 0}th,td{border:1px solid " + k + ";padding:6px 8px;text-align:left;vertical-align:top}th{background:" + kz + "}" +
                "blockquote{margin:12px 0;padding:8px 12px;border-left:4px solid #1e90ff;background:" + kz + "}li{margin:3px 0}" +
                "</style></head><body><div class=\"s\">" + Html(md) + "</div></body></html>";
        }
    }

    class KilavuzForm : Form
    {
        static KilavuzForm acik;
        readonly WebBrowser wb;
        string bekleyen;

        public static void Goster(string bolum)
        {
            if (acik == null || acik.IsDisposed) { acik = new KilavuzForm(); acik.Show(); }
            else { if (acik.WindowState == FormWindowState.Minimized) acik.WindowState = FormWindowState.Normal; acik.Activate(); }
            acik.Git(bolum);
        }

        KilavuzForm()
        {
            Text = Dil.T("Kılavuz", "Manual", "Handbuch") + " · " + AnaForm.Baslik;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(860, Math.Min(820, Screen.PrimaryScreen.WorkingArea.Height - 40));
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            wb = new WebBrowser { Dock = DockStyle.Fill, IsWebBrowserContextMenuEnabled = false, AllowWebBrowserDrop = false, ScriptErrorsSuppressed = true };
            wb.Navigating += (o, e) =>
            {
                string u = e.Url.ToString();
                if (u.StartsWith("http") || u.StartsWith("mailto:")) { e.Cancel = true; AnaForm.Ac(u); }
            };
            wb.DocumentCompleted += (o, e) => { if (bekleyen != null) { Kaydir(bekleyen); bekleyen = null; } };
            Controls.Add(wb);
            Tema.Uygula(this);
            string md = Kilavuz.Md(Dil.Kodlar[Dil.K]) ?? Kilavuz.Md("tr") ?? "# " + AnaForm.Baslik;
            wb.DocumentText = Kilavuz.Sayfa(md, Tema.Koyu);
        }

        void Git(string b)
        {
            if (string.IsNullOrEmpty(b)) return;
            if (wb.ReadyState == WebBrowserReadyState.Complete && wb.Document != null) Kaydir(b); else bekleyen = b;
        }

        void Kaydir(string b) { try { var el = wb.Document.GetElementById(b); if (el != null) el.ScrollIntoView(true); } catch { } }
    }


    // ================= Güncelleme (soran) =================
    // Açılışta GitHub'daki son sürüme bir kez bakar. Yeni sürüm varsa başlıkta sarı bir bağlantı gösterir.
    // Asla kendiliğinden kurmaz: kullanıcı "Güncelle"ye basıp onaylarsa zip'i indirir, yeni exe'yi aynı klasöre koyar,
    // yeni programı açar ve eski exe'yi sildirir. Ayarlar (%APPDATA%) olduğu gibi kalır.
    static class Guncelleme
    {
        const string Repo = "Technoscope-Tv/vmix-guest-panel";
        static readonly object kilit = new object();
        static bool soruldu, indiriliyor;
        static string yeniSurum, zipAdres, sayfaAdres;
        static Action bulundu;

        static bool TestModu()
        {
            foreach (var a in Environment.GetCommandLineArgs()) if (a == "--selftest" || a == "--ekran") return true;
            return false;
        }

        // Yeni sürüm açılınca eskisini siler (eski program kapanana kadar birkaç saniye dener)
        public static void EskiyiSil()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--eskisini-sil");
            if (i < 0 || i + 1 >= args.Length) return;
            string eski = args[i + 1];
            if (string.Equals(Path.GetFullPath(eski), Path.GetFullPath(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase)) return;
            new Thread(() =>
            {
                for (int k = 0; k < 60; k++)
                {
                    try { if (!File.Exists(eski)) return; File.Delete(eski); return; }
                    catch { Thread.Sleep(500); }
                }
            }) { IsBackground = true }.Start();
        }

        // Başlıktaki "by Kamil Özgen · Technoscope" yazısının yerine bağlantıyı koyar
        public static void Bagla(Form f, Label by, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (TestModu() || by.Parent == null) return;
            var lnk = new LinkLabel
            {
                AutoSize = true, Location = by.Location, BackColor = by.BackColor, Font = new Font(by.Font, FontStyle.Bold),
                LinkColor = Color.FromArgb(255, 204, 51), ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Visible = false
            };
            by.Parent.Controls.Add(lnk);
            lnk.BringToFront();
            Action goster = () =>
            {
                if (lnk.IsDisposed || yeniSurum == null) return;
                lnk.Text = string.Format(Dil.T("Yeni sürüm v{0} hazır · Güncelle", "New version v{0} available · Update", "Neue Version v{0} verfügbar · Aktualisieren"), yeniSurum);
                lnk.Visible = true;
                by.Visible = false;
            };
            lnk.LinkClicked += (o, e) => Tikla(f, lnk, mesgul, baslik, mesgulYazi);
            if (yeniSurum != null) { goster(); return; }
            Action bul = () =>
            {
                try
                {
                    if (f.IsDisposed) return;
                    if (f.IsHandleCreated) f.BeginInvoke(goster);
                    else f.HandleCreated += (o, e) => f.BeginInvoke(goster);
                }
                catch { }
            };
            lock (kilit) bulundu += bul;
            f.FormClosed += (o, e) => { lock (kilit) bulundu -= bul; };
            if (soruldu) return;
            soruldu = true;
            new Thread(Sor) { IsBackground = true }.Start();
        }

        static HttpWebRequest Istek(string adres, int sure)
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            var r = (HttpWebRequest)WebRequest.Create(adres);
            r.UserAgent = "Technoscope-Tools";
            r.Timeout = sure;
            r.ReadWriteTimeout = sure;
            return r;
        }

        static void Sor()
        {
            try
            {
                var r = Istek("https://api.github.com/repos/" + Repo + "/releases/latest", 8000);
                r.Accept = "application/vnd.github+json";
                string j;
                using (var y = r.GetResponse())
                using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) j = s.ReadToEnd();
                var m = Regex.Match(j, "\"tag_name\"\\s*:\\s*\"v?(\\d+)\\.(\\d+)");
                if (!m.Success) return;
                int maj = int.Parse(m.Groups[1].Value), min = int.Parse(m.Groups[2].Value);
                var bu = Assembly.GetExecutingAssembly().GetName().Version;
                if (maj < bu.Major || (maj == bu.Major && min <= bu.Minor)) return;
                var z = Regex.Match(j, "\"browser_download_url\"\\s*:\\s*\"([^\"]+\\.zip)\"");
                var h = Regex.Match(j, "\"html_url\"\\s*:\\s*\"([^\"]+/releases/tag/[^\"]+)\"");
                zipAdres = z.Success ? z.Groups[1].Value : null;
                sayfaAdres = h.Success ? h.Groups[1].Value : "https://github.com/" + Repo + "/releases/latest";
                yeniSurum = maj + "." + min;
                Action a;
                lock (kilit) a = bulundu;
                if (a != null) a();
            }
            catch { } // İnternet yoksa sessizce geç
        }

        static void SayfayiAc()
        {
            try { Process.Start(new ProcessStartInfo(sayfaAdres ?? "https://github.com/" + Repo + "/releases/latest") { UseShellExecute = true }); } catch { }
        }

        static bool Yazilabilir(string klasor)
        {
            try
            {
                string t = Path.Combine(klasor, ".technoscope-yazma-testi");
                File.WriteAllText(t, "x");
                File.Delete(t);
                return true;
            }
            catch { return false; }
        }

        static void Tikla(Form f, LinkLabel lnk, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (indiriliyor) return;
            if (mesgul != null && mesgul()) { MessageBox.Show(f, mesgulYazi, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string exe = Application.ExecutablePath, klasor = Path.GetDirectoryName(exe);
            if (zipAdres == null || !Yazilabilir(klasor))
            {
                MessageBox.Show(f, Dil.T("Program bu klasöre yeni sürümü yazamıyor. Sürüm sayfası tarayıcıda açılacak; yeni zip dosyasını oradan indirin.",
                                         "The program cannot write the new version to this folder. The release page will open in your browser; download the new zip there.",
                                         "Das Programm kann die neue Version nicht in diesen Ordner schreiben. Die Release-Seite wird im Browser geöffnet; dort die neue Zip-Datei herunterladen."),
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                SayfayiAc();
                return;
            }
            if (MessageBox.Show(f, string.Format(Dil.T("{0} v{1} indirilip bu klasöre konsun mu?\n\nProgram kapanır, yeni sürüm açılır ve eski exe silinir. Ayarlarınız korunur.",
                                                       "Download {0} v{1} into this folder?\n\nThe program closes, the new version opens and the old exe is deleted. Your settings are kept.",
                                                       "{0} v{1} herunterladen und in diesen Ordner legen?\n\nDas Programm schließt sich, die neue Version startet und die alte exe wird gelöscht. Ihre Einstellungen bleiben erhalten."), baslik, yeniSurum),
                    baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            indiriliyor = true;
            string eskiYazi = lnk.Text;
            lnk.Text = Dil.T("Yeni sürüm indiriliyor…", "Downloading new version…", "Neue Version wird geladen…");
            lnk.Enabled = false;
            new Thread(() =>
            {
                string yeniExe = null, hata = null;
                try
                {
                    var ms = new MemoryStream();
                    using (var y = Istek(zipAdres, 30000).GetResponse())
                    using (var s = y.GetResponseStream()) s.CopyTo(ms);
                    ms.Position = 0;
                    using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
                    {
                        var g = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase));
                        if (g == null) throw new Exception(Dil.T("Zip dosyasında program bulunamadı.", "No program found in the zip file.", "Kein Programm in der Zip-Datei gefunden."));
                        string hedef = Path.Combine(klasor, g.Name);
                        if (string.Equals(hedef, exe, StringComparison.OrdinalIgnoreCase))
                            hedef = Path.Combine(klasor, Path.GetFileNameWithoutExtension(g.Name) + "_yeni.exe");
                        string gecici = hedef + ".indiriliyor";
                        using (var es = g.Open())
                        using (var fs = File.Create(gecici)) es.CopyTo(fs);
                        if (File.Exists(hedef)) File.Delete(hedef);
                        File.Move(gecici, hedef);
                        yeniExe = hedef;
                    }
                }
                catch (Exception ex) { hata = ex.Message; }
                try { f.BeginInvoke((Action)(() => Bitti(f, lnk, eskiYazi, yeniExe, hata, exe, mesgul, baslik, mesgulYazi))); } catch { }
            }) { IsBackground = true }.Start();
        }

        static void Bitti(Form f, LinkLabel lnk, string eskiYazi, string yeniExe, string hata, string exe, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            indiriliyor = false;
            if (!lnk.IsDisposed) { lnk.Text = eskiYazi; lnk.Enabled = true; }
            if (yeniExe == null)
            {
                if (MessageBox.Show(f, Dil.T("Yeni sürüm indirilemedi:\n", "The new version could not be downloaded:\n", "Die neue Version konnte nicht geladen werden:\n") + hata +
                        Dil.T("\n\nSürüm sayfası tarayıcıda açılsın mı?", "\n\nOpen the release page in the browser?", "\n\nRelease-Seite im Browser öffnen?"),
                        baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) SayfayiAc();
                return;
            }
            if (mesgul != null && mesgul())
            {
                MessageBox.Show(f, mesgulYazi + "\n\n" + Dil.T("Yeni sürüm indirildi: ", "The new version was downloaded: ", "Die neue Version wurde geladen: ") + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try { Process.Start(new ProcessStartInfo(yeniExe, "--eskisini-sil \"" + exe + "\"") { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(yeniExe) }); }
            catch (Exception ex)
            {
                MessageBox.Show(f, Dil.T("Yeni sürüm açılamadı:\n", "The new version could not be started:\n", "Die neue Version konnte nicht gestartet werden:\n") + ex.Message + "\n\n" + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Application.Exit();
        }
    }

    static class Program
    {
        public static bool Yeniden;
        public static Point? SonKonum;
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--selftest") return KendiniSina(args.Length > 1 ? args[1] : "selftest.txt");
            if (args.Length > 0 && args[0] == "--ekran") return EkranGoruntusu(args);
            Dil.Yukle(AnaForm.AyarDosyasi);
            try { if (Environment.OSVersion.Version.Major >= 6) SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Tema.Yukle(AnaForm.AyarDosyasi);
            Guncelleme.EskiyiSil();
            do { Yeniden = false; Application.Run(new AnaForm()); } while (Yeniden);
            return 0;
        }

        // Derleme sırasında çalışan otomatik test
        static int KendiniSina(string dosya)
        {
            var sb = new StringBuilder(); bool ok = true;
            Action<bool, string> kontrol = (sart, ad) => { sb.AppendLine((sart ? "OK   " : "HATA ") + ad); if (!sart) ok = false; };
            string tmp = Path.Combine(Path.GetTempPath(), "technoscope-vmix-test-" + Guid.NewGuid().ToString("N").Substring(0, 8));
            try
            {
                Dil.K = 0;
                kontrol(Cikti.Js("a\"b\\c\nd</script>") == "\"a\\\"b\\\\c\\nd\\u003c/script>\"", "JS dizesi kaçışları");
                kontrol(Cikti.Js("ÇĞİÖŞÜ çğıöşü ß ä") == "\"ÇĞİÖŞÜ çğıöşü ß ä\"", "Türkçe / Almanca karakterler korunur");

                var a = new Ayar();
                a.K[0].Ad = "AYŞE DEMİR"; a.K[0].Unvan = "Ses \"Mühendisi\"";
                a.K[1].Ad = "MEHMET KAYA"; a.K[1].Goster = false;
                a.K[2].Ad = "KAMİL ÖZGEN"; a.K[2].Unvan = "Senior Broadcast Engineer";
                a.Baslik = "YAYIN TEKNOLOJİLERİ"; a.Kayan = "ABONE OLUN • @TECHNOSCOPE_TV"; a.KayanSure = 40;
                a.Yer = "BAD KREUZNACH"; a.YerGoster = true; a.Cozunurluk = 1; a.Logo = 1;
                var js = Cikti.AyarlarJs(a, null);
                kontrol(js.Contains("window.VMIX_CONFIG = {") && js.TrimEnd().EndsWith("};"), "ayarlar.js biçimi");
                kontrol(js.Contains("\"konuk1\": { \"isim\": \"AYŞE DEMİR\", \"unvan\": \"Ses \\\"Mühendisi\\\"\", \"goster\": true }"), "Konuk 1 yazıldı");
                kontrol(js.Contains("\"konuk2\": { \"isim\": \"MEHMET KAYA\", \"unvan\": \"\", \"goster\": false }"), "Konuk 2 gizli");
                kontrol(js.Contains("\"cozunurluk\": \"1080p\"") && js.Contains("\"kayanYaziSure\": 40") && js.Contains("\"logoTipi\": \"banner\""), "Çözünürlük / hız / logo");
                kontrol(js.Contains("\"yerBilgisi\": \"BAD KREUZNACH\", \"yerGoster\": true"), "Yer bilgisi");
                a.Logo = 2;
                kontrol(Cikti.AyarlarJs(a, null).Contains("\"logoTipi\": \"yuvarlak\""), "Kendi logo dosyası yoksa yuvarlak logoya döner");

                string s = Cikti.Sablon();
                kontrol(s != null && s.Contains("ayarlar.js?v=") && s.Contains("window.VMIX_CONFIG") && s.Contains("data:image/png;base64,"), "Şablon programın içinde");
                kontrol(s != null && !s.Contains("localStorage") && !s.Contains("editor-drawer"), "Şablonda eski panel yok");

                a.Klasor = tmp;
                string logo = Path.Combine(tmp, "kaynak", "logom.png");
                Directory.CreateDirectory(Path.GetDirectoryName(logo));
                using (var bmp = new Bitmap(8, 8)) bmp.Save(logo, System.Drawing.Imaging.ImageFormat.Png);
                a.OzelLogo = logo; a.OzelSekil = 1;
                Cikti.Yaz(a);
                kontrol(File.Exists(Path.Combine(tmp, Cikti.SablonAdi)), "Şablon klasöre kuruldu");
                string yazilan = File.ReadAllText(Path.Combine(tmp, Cikti.AyarAdi), Encoding.UTF8);
                kontrol(yazilan.Contains("\"logoTipi\": \"ozel\"") && yazilan.Contains("\"ozelLogoYolu\": \"ozel_logo.png?v=") && yazilan.Contains("\"ozelLogoSekli\": \"banner\""), "Kendi logom kopyalandı");
                kontrol(File.Exists(Path.Combine(tmp, "ozel_logo.png")), "ozel_logo.png var");
                var bayt = File.ReadAllBytes(Path.Combine(tmp, Cikti.AyarAdi));
                kontrol(!(bayt.Length > 2 && bayt[0] == 0xEF && bayt[1] == 0xBB), "ayarlar.js BOM'suz UTF-8");
                a.K[0].Ad = "DEĞİŞTİ";
                Cikti.Yaz(a);
                kontrol(File.ReadAllText(Path.Combine(tmp, Cikti.AyarAdi), Encoding.UTF8).Contains("DEĞİŞTİ") && !File.Exists(Path.Combine(tmp, Cikti.AyarAdi + ".yaziliyor")), "Üzerine güvenli yazma");
                kontrol(Cikti.Url(tmp).StartsWith("file:///") && Cikti.Url(tmp).EndsWith(Cikti.SablonAdi), "vMix adresi");

                a.Liste.Add(new Konuk { Ad = "AYŞE DEMİR", Unvan = "Ses Mühendisi" });
                a.Liste.Add(new Konuk { Ad = "A|B", Unvan = "x|y" });
                a.Otomatik = true; a.Baslik = "çok\nsatır";
                string ayarDosya = Path.Combine(tmp, "ayar.txt");
                Depo.Kaydet(ayarDosya, a);
                var b = Depo.Yukle(ayarDosya);
                kontrol(b.K[0].Ad == "DEĞİŞTİ" && b.K[0].Unvan == "Ses \"Mühendisi\"" && !b.K[1].Goster && b.KayanSure == 40, "Ayar kaydet / yükle: konuklar");
                kontrol(b.Liste.Count == 2 && b.Liste[0].Ad == "AYŞE DEMİR" && b.Liste[1].Ad == "A/B" && b.Liste[1].Unvan == "x|y", "Ayar kaydet / yükle: konuk listesi");
                kontrol(b.Otomatik && b.Logo == 2 && b.OzelSekil == 1 && b.Cozunurluk == 1 && b.Baslik == "çok satır" && b.Klasor == tmp, "Ayar kaydet / yükle: diğerleri");

                foreach (var kod in Dil.Kodlar)
                {
                    var kmd = Kilavuz.Md(kod);
                    var html = kmd == null ? "" : Kilavuz.Html(kmd);
                    var eksik = new[] { "hizli", "vmix", "konuklar", "yayin", "logo", "sorunlar" }.Where(x => !html.Contains("id=\"" + x + "\"")).ToList();
                    kontrol(kmd != null && eksik.Count == 0, "Kılavuz gömülü (" + kod + ")" + (eksik.Count > 0 ? " eksik: " + string.Join(",", eksik) : ""));
                }
            }
            catch (Exception ex) { kontrol(false, "İstisna: " + ex); }
            try { Directory.Delete(tmp, true); } catch { }
            sb.AppendLine(ok ? "SONUC: BASARILI" : "SONUC: BASARISIZ");
            try { File.WriteAllText(dosya, sb.ToString(), Encoding.UTF8); } catch { }
            Console.Write(sb.ToString());
            return ok ? 0 : 1;
        }

        // Web sitesi için örnek verili ekran görüntüsü:  --ekran dosya.png tr|en|de acik|koyu
        static int EkranGoruntusu(string[] a)
        {
            try
            {
                Dil.K = Math.Max(0, Array.IndexOf(Dil.Kodlar, a.Length > 2 ? a[2] : "tr"));
                Tema.Koyu = a.Length > 3 && a[3] == "koyu";
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                AnaForm.Demo = true;
                using (var f = new AnaForm { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), ShowInTaskbar = false })
                {
                    f.Show();
                    for (int i = 0; i < 30; i++) { Application.DoEvents(); Thread.Sleep(20); }
                    f.CizimeHazirla();
                    using (var tum = new Bitmap(f.Width, f.Height))
                    {
                        f.DrawToBitmap(tum, new Rectangle(Point.Empty, f.Size));
                        var ic = f.PointToScreen(Point.Empty);
                        var kayma = new Point(ic.X - f.Left, ic.Y - f.Top);
                        using (var b = tum.Clone(new Rectangle(kayma, f.ClientSize), tum.PixelFormat))
                            b.Save(a[1], System.Drawing.Imaging.ImageFormat.Png);
                    }
                    f.Close();
                }
                return 0;
            }
            catch (Exception ex) { Console.WriteLine(ex); return 1; }
        }
    }

    // ================= Ana pencere =================
    class AnaForm : Form
    {
        static readonly Color Koyu = Tema.Baslik;
        static readonly Color AcikMavi = Color.FromArgb(150, 200, 255);
        static Color Zemin { get { return Tema.Zemin; } }
        static Color Metin { get { return Tema.Metin; } }
        static Color Turuncu { get { return Tema.Koyu ? Color.FromArgb(255, 190, 90) : Color.FromArgb(190, 110, 0); } }
        static readonly Color Mavi = Tema.Mavi;

        public static bool Demo; // ekran görüntüsü için örnek veri
        protected override void OnLoad(EventArgs e) { Tema.Uygula(this); base.OnLoad(e); if (Demo) DemoDoldur(); }
        internal static readonly string AyarDosyasi = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Technoscope", "VmixKonukPaneli.txt");
        public static string Baslik { get { return "Technoscope vMix Guest Panel"; } }

        const string YouTubeAdres = "https://www.youtube.com/@Technoscope_Tv";
        const string InstagramAdres = "https://www.instagram.com/technoscope_tv/";
        const string FacebookAdres = "https://www.facebook.com/profile.php?id=61595733611951";
        const string GitHubAdres = "https://github.com/Technoscope-Tv/vmix-guest-panel";
        const string MailAdres = "info@technoscopetv.com";

        Ayar A = new Ayar();
        bool yukleniyor, degisti;
        readonly TextBox[] txtAd = new TextBox[3], txtUnvan = new TextBox[3];
        readonly ComboBox[] cmbListe = new ComboBox[3];
        readonly CheckBox[] chkGoster = new CheckBox[3];
        TextBox txtEtiket, txtBaslik, txtKayan, txtUst, txtCanli, txtYer, txtKlasor, txtUrl;
        NumericUpDown nudSure;
        CheckBox chkUst, chkCanli, chkSaat, chkYer, chkOto;
        ComboBox cmbLogo, cmbSekil, cmbCoz;
        Button btnLogoSec, btnGonder;
        Label lblLogo, lblDurum, lblAltDurum;
        System.Windows.Forms.Timer gecikme;

        public AnaForm()
        {
            Text = Baslik;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            if (Program.SonKonum.HasValue) { StartPosition = FormStartPosition.Manual; Location = Program.SonKonum.Value; }
            else StartPosition = FormStartPosition.CenterScreen;
            BackColor = Zemin;
            Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(980, 690);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // ---- Başlık ----
            var header = new Panel { Location = new Point(0, 0), Size = new Size(980, 118), BackColor = Koyu, Tag = "baslik" };
            Controls.Add(header);
            var pic = new PictureBox { Location = new Point(16, 11), Size = new Size(96, 96), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Koyu };
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
                if (s != null) pic.Image = Image.FromStream(s);
            }
            catch { }
            header.Controls.Add(pic);
            var cmbDil = new ComboBox { Location = new Point(864, 12), Size = new Size(102, 24), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f) };
            cmbDil.Items.AddRange(Dil.Adlar);
            cmbDil.SelectedIndex = Dil.K;
            cmbDil.SelectedIndexChanged += (o, e) =>
            {
                if (cmbDil.SelectedIndex == Dil.K) return;
                Dil.K = cmbDil.SelectedIndex;
                Kaydet();
                Program.Yeniden = true;
                Program.SonKonum = Location;
                BeginInvoke((Action)Close);
            };
            header.Controls.Add(cmbDil);
            header.Controls.Add(Tema.Dugmesi(new Point(828, 12), () =>
            {
                Kaydet();
                Program.Yeniden = true;
                Program.SonKonum = Location;
                BeginInvoke((Action)Close);
            }));
            var btnYardim = new Button
            {
                Text = "?", Location = new Point(792, 12), Size = new Size(30, 24), Tag = "sabit", FlatStyle = FlatStyle.Flat, BackColor = Tema.Baslik, ForeColor = Color.White,
                Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), TabStop = false
            };
            btnYardim.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            new ToolTip().SetToolTip(btnYardim, Dil.T("Kılavuz (F1)", "Manual (F1)", "Handbuch (F1)"));
            btnYardim.Click += (o, e) => KilavuzForm.Goster(null);
            header.Controls.Add(btnYardim);
            KeyPreview = true;
            KeyDown += (o, e) =>
            {
                if (e.KeyCode == Keys.F1) { e.Handled = true; KilavuzForm.Goster(null); }
                else if (e.KeyCode == Keys.F5 || (e.Control && e.KeyCode == Keys.Enter)) { e.Handled = true; e.SuppressKeyPress = true; Gonder(); }
            };
            SosyalEkle(header, 870);
            header.Controls.Add(new Label { Text = Dil.T("vMix Konuk Paneli", "vMix Guest Panel", "vMix-Gästepanel"), Location = new Point(126, 22), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 20f), BackColor = Koyu });
            header.Controls.Add(new Label { Text = Dil.T("3 konuklu vMix yayın grafiği · isimler, gündem, kayan yazı, saat, logo", "3-guest vMix broadcast graphics · names, topic, ticker, clock, logo", "vMix-Sendegrafik für 3 Gäste · Namen, Thema, Laufschrift, Uhr, Logo"), Location = new Point(129, 64), AutoSize = true, ForeColor = AcikMavi, Font = new Font("Segoe UI", 10.5f), BackColor = Koyu });
            var lblBy = new Label { Text = "by Kamil Özgen  ·  Technoscope", Location = new Point(129, 86), AutoSize = true, ForeColor = Color.FromArgb(120, 140, 170), Font = new Font("Segoe UI", 9f), BackColor = Koyu };
            header.Controls.Add(lblBy);
            Guncelleme.Bagla(this, lblBy, null, Baslik, "");

            Controls.Add(new Label
            {
                Text = Dil.T("Bilgileri girip \"Yayına gönder\"e basın. vMix'teki grafik yaklaşık 1 saniyede değişir; Reload gerekmez.",
                             "Enter the details and press \"Send to air\". The graphic in vMix changes in about 1 second; no Reload needed.",
                             "Angaben eintragen und \"Auf Sendung\" drücken. Die Grafik in vMix ändert sich nach etwa 1 Sekunde; kein Reload nötig."),
                Location = new Point(16, 126), Size = new Size(948, 22), ForeColor = Color.FromArgb(60, 70, 85)
            });

            var ipucu = new ToolTip();

            // ---- Konuklar ----
            var grpK = new GroupBox { Text = Dil.T("Konuklar (soldan sağa)", "Guests (left to right)", "Gäste (von links nach rechts)"), Location = new Point(12, 150), Size = new Size(956, 172) };
            Controls.Add(grpK);
            grpK.Controls.Add(new Label { Text = Dil.T("İsim", "Name", "Name"), Location = new Point(40, 22), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) });
            grpK.Controls.Add(new Label { Text = Dil.T("Unvan", "Title", "Funktion"), Location = new Point(316, 22), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) });
            grpK.Controls.Add(new Label { Text = Dil.T("Konuk listesinden seç", "Pick from guest list", "Aus Gästeliste wählen"), Location = new Point(592, 22), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) });
            grpK.Controls.Add(new Label { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(886, 22), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) });
            for (int i = 0; i < 3; i++)
            {
                int k = i, y = 46 + i * 40;
                grpK.Controls.Add(new Label { Text = (i + 1).ToString(), Location = new Point(16, y + 3), AutoSize = true, Font = new Font("Segoe UI Semibold", 10f) });
                txtAd[i] = new TextBox { Location = new Point(40, y), Size = new Size(268, 26) };
                txtUnvan[i] = new TextBox { Location = new Point(316, y), Size = new Size(268, 26) };
                cmbListe[i] = new ComboBox { Location = new Point(592, y), Size = new Size(216, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                var bEkle = new Button { Text = "+", Location = new Point(812, y - 1), Size = new Size(30, 28), FlatStyle = FlatStyle.System };
                var bSil = new Button { Text = "−", Location = new Point(844, y - 1), Size = new Size(30, 28), FlatStyle = FlatStyle.System };
                chkGoster[i] = new CheckBox { Location = new Point(898, y + 4), Size = new Size(20, 20), Checked = true };
                ipucu.SetToolTip(bEkle, Dil.T("Bu konuğu listeye kaydet", "Save this guest to the list", "Diesen Gast in der Liste speichern"));
                ipucu.SetToolTip(bSil, Dil.T("Seçili kişiyi listeden sil", "Remove the selected person from the list", "Ausgewählte Person aus der Liste löschen"));
                ipucu.SetToolTip(chkGoster[i], Dil.T("İsim bandını göster / gizle", "Show / hide the name strap", "Namensbauchbinde zeigen / ausblenden"));
                cmbListe[i].SelectionChangeCommitted += (o, e) => ListedenSec(k);
                bEkle.Click += (o, e) => ListeyeEkle(k);
                bSil.Click += (o, e) => ListedenSil(k);
                grpK.Controls.AddRange(new Control[] { txtAd[i], txtUnvan[i], cmbListe[i], bEkle, bSil, chkGoster[i] });
            }

            // ---- Yayın bilgileri ----
            var grpY = new GroupBox { Text = Dil.T("Yayın bilgileri", "Broadcast details", "Sendungsangaben"), Location = new Point(12, 330), Size = new Size(600, 262) };
            Controls.Add(grpY);
            Func<string, int, Label> etiket = (t, y) => { var l = new Label { Text = t, Location = new Point(14, y + 3), Size = new Size(150, 22) }; grpY.Controls.Add(l); return l; };
            etiket(Dil.T("Gündem etiketi", "Topic label", "Themen-Label"), 26);
            txtEtiket = new TextBox { Location = new Point(170, 26), Size = new Size(130, 26) };
            etiket(Dil.T("Gündem başlığı", "Topic", "Thema"), 58);
            txtBaslik = new TextBox { Location = new Point(170, 58), Size = new Size(414, 26) };
            etiket(Dil.T("Kayan yazı", "Ticker", "Laufschrift"), 90);
            txtKayan = new TextBox { Location = new Point(170, 90), Size = new Size(414, 26) };
            etiket(Dil.T("Kayan yazı hızı", "Ticker speed", "Laufschrift-Tempo"), 122);
            nudSure = new NumericUpDown { Location = new Point(170, 122), Size = new Size(64, 26), Minimum = 5, Maximum = 300, Value = 28 };
            grpY.Controls.Add(new Label { Text = Dil.T("saniyede bir tur (küçük = hızlı)", "seconds per pass (smaller = faster)", "Sekunden pro Durchlauf (kleiner = schneller)"), Location = new Point(240, 125), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) });
            etiket(Dil.T("Üst etiket", "Top label", "Oberes Label"), 154);
            txtUst = new TextBox { Location = new Point(170, 154), Size = new Size(330, 26) };
            chkUst = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(510, 156), AutoSize = true };
            etiket(Dil.T("CANLI rozeti", "LIVE badge", "LIVE-Badge"), 186);
            txtCanli = new TextBox { Location = new Point(170, 186), Size = new Size(120, 26) };
            chkCanli = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(298, 188), AutoSize = true };
            chkSaat = new CheckBox { Text = Dil.T("Saat ve tarihi göster", "Show clock and date", "Uhr und Datum zeigen"), Location = new Point(400, 188), AutoSize = true };
            etiket(Dil.T("Yer bilgisi", "Location", "Ort"), 218);
            txtYer = new TextBox { Location = new Point(170, 218), Size = new Size(330, 26) };
            chkYer = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(510, 220), AutoSize = true };
            ipucu.SetToolTip(txtYer, Dil.T("Saatin altında görünür, örn. İSTANBUL ya da STÜDYO 2", "Shown under the clock, e.g. ISTANBUL or STUDIO 2", "Erscheint unter der Uhr, z. B. MAINZ oder STUDIO 2"));
            grpY.Controls.AddRange(new Control[] { txtEtiket, txtBaslik, txtKayan, nudSure, txtUst, chkUst, txtCanli, chkCanli, chkSaat, txtYer, chkYer });

            // ---- Logo ve vMix ----
            var grpL = new GroupBox { Text = Dil.T("Logo ve vMix", "Logo and vMix", "Logo und vMix"), Location = new Point(620, 330), Size = new Size(348, 262) };
            Controls.Add(grpL);
            grpL.Controls.Add(new Label { Text = "Logo", Location = new Point(12, 29), AutoSize = true });
            cmbLogo = new ComboBox { Location = new Point(96, 26), Size = new Size(238, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbLogo.Items.AddRange(new object[] { Dil.T("technoscope · yuvarlak", "technoscope · round", "technoscope · rund"), Dil.T("technoscope · yatay banner", "technoscope · wide banner", "technoscope · breites Banner"), Dil.T("Kendi logom", "My own logo", "Eigenes Logo") });
            btnLogoSec = new Button { Text = Dil.T("Dosya seç…", "Choose file…", "Datei wählen…"), Location = new Point(96, 57), Size = new Size(112, 28), FlatStyle = FlatStyle.System };
            cmbSekil = new ComboBox { Location = new Point(214, 58), Size = new Size(120, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSekil.Items.AddRange(new object[] { Dil.T("Yuvarlak", "Round", "Rund"), Dil.T("Yatay", "Wide", "Breit") });
            lblLogo = new Label { Location = new Point(12, 90), Size = new Size(322, 20), ForeColor = Tema.Ikincil, AutoEllipsis = true, Tag = "sabit" };
            grpL.Controls.Add(new Label { Text = Dil.T("Çözünürlük", "Resolution", "Auflösung"), Location = new Point(12, 121), AutoSize = true });
            cmbCoz = new ComboBox { Location = new Point(96, 118), Size = new Size(238, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCoz.Items.AddRange(new object[] { "2160p · 3840 × 2160 (4K)", "1080p · 1920 × 1080 (HD)" });
            grpL.Controls.Add(new Label { Text = Dil.T("Klasör", "Folder", "Ordner"), Location = new Point(12, 153), AutoSize = true });
            txtKlasor = new TextBox { Location = new Point(96, 150), Size = new Size(200, 26), ReadOnly = true };
            var btnKlasor = new Button { Text = "…", Location = new Point(302, 149), Size = new Size(32, 28), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnKlasor, Dil.T("Şablonun duracağı klasörü seç", "Choose the folder for the template", "Ordner für die Vorlage wählen"));
            var btnKur = new Button { Text = Dil.T("Şablonu kur / yenile", "Install / refresh template", "Vorlage installieren"), Location = new Point(12, 184), Size = new Size(160, 30), FlatStyle = FlatStyle.System };
            var btnUrl = new Button { Text = Dil.T("vMix adresini kopyala", "Copy vMix address", "vMix-Adresse kopieren"), Location = new Point(176, 184), Size = new Size(158, 30), FlatStyle = FlatStyle.System };
            txtUrl = new TextBox { Location = new Point(12, 222), Size = new Size(322, 26), ReadOnly = true, Font = new Font("Consolas", 8.5f) };
            ipucu.SetToolTip(txtUrl, Dil.T("vMix → Add Input → Web Browser → URL kutusuna yapıştırın", "Paste into vMix → Add Input → Web Browser → URL", "In vMix → Add Input → Web Browser → URL einfügen"));
            grpL.Controls.AddRange(new Control[] { cmbLogo, btnLogoSec, cmbSekil, lblLogo, cmbCoz, txtKlasor, btnKlasor, btnKur, btnUrl, txtUrl });
            btnLogoSec.Click += (o, e) => LogoSec();
            btnKlasor.Click += (o, e) => KlasorSec();
            btnKur.Click += (o, e) => SablonuKur(true);
            btnUrl.Click += (o, e) =>
            {
                if (txtUrl.Text == "") { KlasorSec(); return; }
                try { Clipboard.SetText(txtUrl.Text); } catch { }
                lblAltDurum.Text = Dil.T("Kopyalandı. vMix → Add Input → Web Browser → URL kutusuna yapıştırın; Width ve Height: ", "Copied. Paste into vMix → Add Input → Web Browser → URL; Width and Height: ", "Kopiert. In vMix → Add Input → Web Browser → URL einfügen; Width und Height: ") + CozYazi();
            };

            // ---- Gönder ----
            btnGonder = new Button { Text = Dil.T("▶  Yayına gönder   (F5)", "▶  Send to air   (F5)", "▶  Auf Sendung   (F5)"), Location = new Point(12, 602), Size = new Size(280, 44), FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11.5f), Tag = "sabit", Cursor = Cursors.Hand };
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.Click += (o, e) => Gonder();
            Controls.Add(btnGonder);
            chkOto = new CheckBox { Text = Dil.T("Her değişiklikte otomatik gönder", "Send automatically on every change", "Bei jeder Änderung automatisch senden"), Location = new Point(306, 614), AutoSize = true };
            Controls.Add(chkOto);
            lblDurum = new Label { Location = new Point(590, 604), Size = new Size(378, 40), TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI Semibold", 10f), Tag = "sabit", ForeColor = Metin };
            Controls.Add(lblDurum);
            lblAltDurum = new Label { Location = new Point(16, 662), Size = new Size(948, 20), ForeColor = Color.FromArgb(60, 70, 85) };
            Controls.Add(lblAltDurum);

            gecikme = new System.Windows.Forms.Timer { Interval = 500 };
            gecikme.Tick += (o, e) => { gecikme.Stop(); Gonder(); };

            if (!Demo) { A = Depo.Yukle(AyarDosyasi); Doldur(); }

            // Her değişiklik: kaydedilmemiş işareti, otomatik moddaysa kısa gecikmeyle gönder
            EventHandler degis = (o, e) => Degisti();
            foreach (var t in txtAd.Concat(txtUnvan).Concat(new[] { txtEtiket, txtBaslik, txtKayan, txtUst, txtCanli, txtYer })) t.TextChanged += degis;
            foreach (var c in chkGoster.Concat(new[] { chkUst, chkCanli, chkSaat, chkYer })) c.CheckedChanged += degis;
            nudSure.ValueChanged += degis;
            // Yer yazılınca "Göster" kendiliğinden açılır (yazdığı halde görünmüyor şaşkınlığı olmasın)
            txtYer.TextChanged += (o, e) => { if (!yukleniyor && txtYer.Text.Trim() != "" && !chkYer.Checked) chkYer.Checked = true; };
            cmbLogo.SelectedIndexChanged += (o, e) => { LogoDurumu(); Degisti(); };
            cmbSekil.SelectedIndexChanged += degis;
            cmbCoz.SelectedIndexChanged += (o, e) => { Degisti(); lblAltDurum.Text = Dil.T("vMix'te bu girişin Width / Height değerleri de ", "Also set Width / Height of this input in vMix to ", "In vMix auch Width / Height dieses Eingangs auf ") + CozYazi() + Dil.T(" olmalı.", ".", " stellen."); };
            chkOto.CheckedChanged += (o, e) => { A.Otomatik = chkOto.Checked; Kaydet(); if (chkOto.Checked && degisti) Gonder(); };

            FormClosing += (o, e) =>
            {
                Topla(); Kaydet();
                if (degisti && !Demo && !Program.Yeniden)
                {
                    var c = MessageBox.Show(this, Dil.T("Gönderilmemiş değişiklikler var. Kapatmadan önce yayına gönderilsin mi?", "There are unsent changes. Send them to air before closing?", "Es gibt nicht gesendete Änderungen. Vor dem Schließen senden?"),
                        Baslik, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (c == DialogResult.Cancel) e.Cancel = true;
                    else if (c == DialogResult.Yes) Gonder();
                }
            };
        }

        string CozYazi() { return cmbCoz.SelectedIndex == 1 ? "1920 × 1080" : "3840 × 2160"; }

        // ---- Ayar ↔ ekran ----
        void Doldur()
        {
            yukleniyor = true;
            for (int i = 0; i < 3; i++) { txtAd[i].Text = A.K[i].Ad; txtUnvan[i].Text = A.K[i].Unvan; chkGoster[i].Checked = A.K[i].Goster; }
            txtEtiket.Text = A.GundemEtiketi; txtBaslik.Text = A.Baslik; txtKayan.Text = A.Kayan; nudSure.Value = Math.Max(5, Math.Min(300, A.KayanSure));
            txtUst.Text = A.UstEtiket; chkUst.Checked = A.UstGoster; txtCanli.Text = A.CanliEtiketi; chkCanli.Checked = A.CanliGoster;
            chkSaat.Checked = A.SaatGoster; txtYer.Text = A.Yer; chkYer.Checked = A.YerGoster;
            cmbLogo.SelectedIndex = A.Logo; cmbSekil.SelectedIndex = A.OzelSekil; cmbCoz.SelectedIndex = A.Cozunurluk;
            chkOto.Checked = A.Otomatik;
            ListeleriYenile();
            KlasorGoster();
            LogoDurumu();
            yukleniyor = false;
            degisti = false;
            if (string.IsNullOrEmpty(A.Klasor)) Durum(Dil.T("Önce şablon klasörünü seçin (Logo ve vMix → …)", "First choose the template folder (Logo and vMix → …)", "Zuerst den Vorlagenordner wählen (Logo und vMix → …)"), Turuncu);
            else if (!Cikti.Kurulu(A.Klasor)) Durum(Dil.T("Şablon bu klasörde yok; \"Yayına gönder\" kurar", "Template not in this folder; \"Send to air\" installs it", "Vorlage fehlt im Ordner; \"Auf Sendung\" installiert sie"), Turuncu);
            else Durum(Dil.T("Hazır", "Ready", "Bereit"), Metin);
        }

        void Topla()
        {
            for (int i = 0; i < 3; i++) { A.K[i].Ad = txtAd[i].Text.Trim(); A.K[i].Unvan = txtUnvan[i].Text.Trim(); A.K[i].Goster = chkGoster[i].Checked; }
            A.GundemEtiketi = txtEtiket.Text.Trim(); A.Baslik = txtBaslik.Text.Trim(); A.Kayan = txtKayan.Text.Trim(); A.KayanSure = (int)nudSure.Value;
            A.UstEtiket = txtUst.Text.Trim(); A.UstGoster = chkUst.Checked; A.CanliEtiketi = txtCanli.Text.Trim(); A.CanliGoster = chkCanli.Checked;
            A.SaatGoster = chkSaat.Checked; A.Yer = txtYer.Text.Trim(); A.YerGoster = chkYer.Checked;
            A.Logo = Math.Max(0, cmbLogo.SelectedIndex); A.OzelSekil = Math.Max(0, cmbSekil.SelectedIndex); A.Cozunurluk = Math.Max(0, cmbCoz.SelectedIndex);
            A.Otomatik = chkOto.Checked;
        }

        void Kaydet()
        {
            if (Demo) return;
            try { Depo.Kaydet(AyarDosyasi, A); } catch { }
        }

        void Degisti()
        {
            if (yukleniyor) return;
            degisti = true;
            if (chkOto.Checked) { gecikme.Stop(); gecikme.Start(); }
            else Durum(Dil.T("● Gönderilmemiş değişiklik var (F5)", "● Unsent changes (F5)", "● Nicht gesendete Änderungen (F5)"), Turuncu);
        }

        void Durum(string t, Color c) { lblDurum.Text = t; lblDurum.ForeColor = c; }

        // ---- Gönder ----
        void Gonder()
        {
            gecikme.Stop();
            Topla();
            if (string.IsNullOrEmpty(A.Klasor))
            {
                KlasorSec();
                if (string.IsNullOrEmpty(A.Klasor)) return;
            }
            try
            {
                bool yeniKurulum = !Cikti.Kurulu(A.Klasor);
                Cikti.Yaz(A);
                Kaydet();
                degisti = false;
                Durum("✓ " + Dil.T("Gönderildi ", "Sent ", "Gesendet ") + DateTime.Now.ToString("HH:mm:ss"), Tema.Yesil);
                lblAltDurum.Text = yeniKurulum
                    ? Dil.T("Şablon kuruldu. vMix'e eklemek için \"vMix adresini kopyala\"ya basın.", "Template installed. Press \"Copy vMix address\" to add it to vMix.", "Vorlage installiert. Mit \"vMix-Adresse kopieren\" in vMix einfügen.")
                    : Dil.T("vMix'teki grafik yaklaşık 1 saniye içinde güncellenir.", "The graphic in vMix updates within about 1 second.", "Die Grafik in vMix aktualisiert sich in etwa 1 Sekunde.");
                KlasorGoster();
            }
            catch (Exception ex)
            {
                Durum("✗ " + Dil.T("Gönderilemedi", "Not sent", "Nicht gesendet"), Tema.Kirmizi);
                lblAltDurum.Text = ex.Message;
            }
        }

        // ---- Konuk listesi ----
        void ListeleriYenile()
        {
            for (int i = 0; i < 3; i++)
            {
                var c = cmbListe[i];
                c.BeginUpdate();
                c.Items.Clear();
                foreach (var k in A.Liste.OrderBy(x => x.Ad, StringComparer.Create(Dil.Kultur, true)))
                    c.Items.Add(new ListeOgesi { K = k });
                c.EndUpdate();
                for (int j = 0; j < c.Items.Count; j++)
                    if (string.Equals(((ListeOgesi)c.Items[j]).K.Ad, txtAd[i].Text.Trim(), StringComparison.CurrentCultureIgnoreCase)) { c.SelectedIndex = j; break; }
            }
        }

        class ListeOgesi
        {
            public Konuk K;
            public override string ToString() { return string.IsNullOrEmpty(K.Unvan) ? K.Ad : K.Ad + "  ·  " + K.Unvan; }
        }

        void ListedenSec(int i)
        {
            var o = cmbListe[i].SelectedItem as ListeOgesi;
            if (o == null) return;
            txtAd[i].Text = o.K.Ad;
            txtUnvan[i].Text = o.K.Unvan;
            chkGoster[i].Checked = true;
        }

        void ListeyeEkle(int i)
        {
            string ad = txtAd[i].Text.Trim(), unvan = txtUnvan[i].Text.Trim();
            if (ad == "") { lblAltDurum.Text = Dil.T("Önce bir isim yazın.", "Enter a name first.", "Zuerst einen Namen eingeben."); return; }
            var var_ = A.Liste.FirstOrDefault(x => string.Equals(x.Ad, ad, StringComparison.CurrentCultureIgnoreCase));
            if (var_ != null) var_.Unvan = unvan; else A.Liste.Add(new Konuk { Ad = ad, Unvan = unvan });
            Kaydet();
            yukleniyor = true; ListeleriYenile(); yukleniyor = false;
            lblAltDurum.Text = (var_ != null ? Dil.T("Listede güncellendi: ", "Updated in the list: ", "In der Liste aktualisiert: ") : Dil.T("Listeye eklendi: ", "Added to the list: ", "Zur Liste hinzugefügt: ")) + ad;
        }

        void ListedenSil(int i)
        {
            var o = cmbListe[i].SelectedItem as ListeOgesi;
            if (o == null) { lblAltDurum.Text = Dil.T("Silmek için önce listeden bir kişi seçin.", "Pick a person from the list first.", "Zuerst eine Person aus der Liste wählen."); return; }
            if (MessageBox.Show(this, o.K.Ad + Dil.T(" listeden silinsin mi?", " — remove from the list?", " aus der Liste löschen?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            A.Liste.Remove(o.K);
            Kaydet();
            yukleniyor = true; ListeleriYenile(); yukleniyor = false;
            lblAltDurum.Text = Dil.T("Listeden silindi: ", "Removed from the list: ", "Aus der Liste gelöscht: ") + o.K.Ad;
        }

        // ---- Logo ----
        void LogoDurumu()
        {
            bool ozel = cmbLogo.SelectedIndex == 2;
            btnLogoSec.Enabled = ozel; cmbSekil.Enabled = ozel;
            if (!ozel) { lblLogo.Text = Dil.T("Şablonun içindeki technoscope logosu kullanılır.", "The technoscope logo inside the template is used.", "Das technoscope-Logo aus der Vorlage wird verwendet."); lblLogo.ForeColor = Tema.Ikincil; return; }
            if (string.IsNullOrEmpty(A.OzelLogo)) { lblLogo.Text = Dil.T("Logo dosyası seçilmedi", "No logo file chosen", "Keine Logodatei gewählt"); lblLogo.ForeColor = Turuncu; }
            else if (!File.Exists(A.OzelLogo)) { lblLogo.Text = Dil.T("Dosya bulunamadı: ", "File not found: ", "Datei nicht gefunden: ") + Path.GetFileName(A.OzelLogo); lblLogo.ForeColor = Turuncu; }
            else { lblLogo.Text = Path.GetFileName(A.OzelLogo); lblLogo.ForeColor = Metin; }
        }

        void LogoSec()
        {
            using (var d = new OpenFileDialog
            {
                Title = Dil.T("Logo seç", "Choose logo", "Logo wählen"),
                Filter = Dil.T("Resimler", "Images", "Bilder") + " (*.png;*.jpg;*.jpeg;*.webp;*.svg;*.gif)|*.png;*.jpg;*.jpeg;*.webp;*.svg;*.gif"
            })
            {
                if (!string.IsNullOrEmpty(A.OzelLogo)) try { d.InitialDirectory = Path.GetDirectoryName(A.OzelLogo); } catch { }
                if (d.ShowDialog(this) != DialogResult.OK) return;
                A.OzelLogo = d.FileName;
                try { using (var img = Image.FromFile(d.FileName)) cmbSekil.SelectedIndex = img.Width > img.Height * 1.6 ? 1 : 0; } catch { }
                LogoDurumu();
                Kaydet();
                Degisti();
            }
        }

        // ---- Klasör ve şablon ----
        void KlasorGoster()
        {
            txtKlasor.Text = A.Klasor;
            txtUrl.Text = Cikti.Url(A.Klasor);
        }

        void KlasorSec()
        {
            using (var d = new FolderBrowserDialog
            {
                Description = Dil.T("vMix şablonunun duracağı klasörü seçin. Program şablonu ve ayarlar.js dosyasını buraya yazar.",
                                    "Choose the folder for the vMix template. The program writes the template and ayarlar.js here.",
                                    "Ordner für die vMix-Vorlage wählen. Das Programm schreibt die Vorlage und ayarlar.js hierher."),
                ShowNewFolderButton = true
            })
            {
                if (!string.IsNullOrEmpty(A.Klasor) && Directory.Exists(A.Klasor)) d.SelectedPath = A.Klasor;
                if (d.ShowDialog(this) != DialogResult.OK) return;
                A.Klasor = d.SelectedPath;
                Kaydet();
                KlasorGoster();
                SablonuKur(false);
            }
        }

        void SablonuKur(bool soru)
        {
            if (string.IsNullOrEmpty(A.Klasor)) { KlasorSec(); return; }
            try
            {
                if (soru && Cikti.Kurulu(A.Klasor) && MessageBox.Show(this, Dil.T("Klasördeki şablon programdaki sürümle değiştirilsin mi? İsimler ve ayarlar korunur.", "Replace the template in the folder with the version in this program? Names and settings are kept.", "Vorlage im Ordner durch die Version aus dem Programm ersetzen? Namen und Einstellungen bleiben erhalten."),
                        Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                Cikti.SablonKur(A.Klasor);
                Topla();
                Cikti.Yaz(A);
                degisti = false;
                Durum("✓ " + Dil.T("Şablon kuruldu", "Template installed", "Vorlage installiert"), Tema.Yesil);
                lblAltDurum.Text = Dil.T("vMix → Add Input → Web Browser → URL: \"vMix adresini kopyala\" ile alın. Width / Height: ", "vMix → Add Input → Web Browser → URL: use \"Copy vMix address\". Width / Height: ", "vMix → Add Input → Web Browser → URL: mit \"vMix-Adresse kopieren\". Width / Height: ") + CozYazi();
            }
            catch (Exception ex)
            {
                Durum("✗ " + Dil.T("Kurulamadı", "Not installed", "Nicht installiert"), Tema.Kirmizi);
                lblAltDurum.Text = ex.Message;
            }
        }

        // ---- Ekran görüntüsü için örnek veri ----
        void DemoDoldur()
        {
            A = new Ayar();
            A.K[0].Ad = "AYŞE DEMİR"; A.K[0].Unvan = Dil.T("Ses Mühendisi", "Sound Engineer", "Toningenieurin");
            A.K[1].Ad = "MEHMET KAYA"; A.K[1].Unvan = Dil.T("Görüntü Yönetmeni", "Director of Photography", "Kameramann");
            A.K[2].Ad = "KAMİL ÖZGEN"; A.K[2].Unvan = "Senior Broadcast Engineer";
            A.Baslik = Dil.T("IP TABANLI YAYIN SİSTEMLERİ", "IP-BASED BROADCAST SYSTEMS", "IP-BASIERTE SENDESYSTEME");
            A.Kayan = Dil.T("CANLI YAYIN • YOUTUBE.COM/@TECHNOSCOPE_TV • SORULARINIZI YORUMLARA YAZIN", "LIVE • YOUTUBE.COM/@TECHNOSCOPE_TV • ASK YOUR QUESTIONS IN THE COMMENTS", "LIVE • YOUTUBE.COM/@TECHNOSCOPE_TV • FRAGEN IN DIE KOMMENTARE");
            A.GundemEtiketi = Dil.T("GÜNDEM", "TOPIC", "THEMA"); A.CanliEtiketi = Dil.T("CANLI", "LIVE", "LIVE");
            A.UstEtiket = Dil.T("TECHNOSCOPE • CANLI YAYIN STÜDYOSU", "TECHNOSCOPE • LIVE STUDIO", "TECHNOSCOPE • LIVE-STUDIO");
            A.Yer = "BAD KREUZNACH"; A.YerGoster = true;
            A.Klasor = @"D:\vMix\Technoscope";
            A.Liste.Add(new Konuk { Ad = "AYŞE DEMİR", Unvan = A.K[0].Unvan });
            A.Liste.Add(new Konuk { Ad = "MEHMET KAYA", Unvan = A.K[1].Unvan });
            A.Liste.Add(new Konuk { Ad = "KAMİL ÖZGEN", Unvan = A.K[2].Unvan });
            Doldur();
            Durum("✓ " + Dil.T("Gönderildi ", "Sent ", "Gesendet ") + "20:31:05", Tema.Yesil);
            lblAltDurum.Text = Dil.T("vMix'teki grafik yaklaşık 1 saniye içinde güncellenir.", "The graphic in vMix updates within about 1 second.", "Die Grafik in vMix aktualisiert sich in etwa 1 Sekunde.");
        }

        public void CizimeHazirla() { ActiveControl = btnGonder; Refresh(); Application.DoEvents(); }



        // ================= Sosyal medya ve iletişim =================
        internal static void Ac(string adres)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", "\"" + adres + "\"") { UseShellExecute = true }); }
            catch
            {
                try { Process.Start(new ProcessStartInfo(adres) { UseShellExecute = true }); } catch { }
            }
        }

        static Bitmap Simge(int tur)
        {
            int s = 26;
            var b = new Bitmap(s, s);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                if (tur == 0)
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 5, s - 2, s - 10), 6)) g.FillPath(new SolidBrush(Color.FromArgb(255, 0, 0)), yol);
                    g.FillPolygon(Brushes.White, new[] { new PointF(10.5f, 9), new PointF(10.5f, 17), new PointF(17.5f, 13) });
                }
                else if (tur == 1)
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 1, s - 2, s - 2), 7))
                    using (var fr = new System.Drawing.Drawing2D.LinearGradientBrush(new Point(0, s), new Point(s, 0), Color.FromArgb(254, 218, 117), Color.FromArgb(150, 47, 191)))
                    {
                        fr.InterpolationColors = new System.Drawing.Drawing2D.ColorBlend
                        {
                            Colors = new[] { Color.FromArgb(254, 218, 117), Color.FromArgb(250, 126, 30), Color.FromArgb(214, 41, 118), Color.FromArgb(150, 47, 191) },
                            Positions = new[] { 0f, 0.3f, 0.6f, 1f }
                        };
                        g.FillPath(fr, yol);
                    }
                    using (var pen = new Pen(Color.White, 2f))
                    {
                        using (var yol = Yuvarlak(new Rectangle(6, 6, 14, 14), 4)) g.DrawPath(pen, yol);
                        g.DrawEllipse(pen, 9.5f, 9.5f, 7, 7);
                    }
                    g.FillEllipse(Brushes.White, 16.5f, 7.5f, 2.2f, 2.2f);
                }
                else
                {
                    g.FillEllipse(new SolidBrush(Color.FromArgb(24, 119, 242)), 1, 1, s - 2, s - 2);
                    using (var f = new Font("Arial", 15f, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("f", f, Brushes.White, new RectangleF(1, 3, s, s), sf);
                    }
                }
            }
            return b;
        }

        static System.Drawing.Drawing2D.GraphicsPath Yuvarlak(Rectangle r, int y)
        {
            var p = new System.Drawing.Drawing2D.GraphicsPath();
            int d = y * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }


        void SosyalEkle(Panel header, int x0)
        {
            var ipucu = new ToolTip();
            var liste = new[]
            {
                new { Tur = 0, Adres = YouTubeAdres, Yazi = Dil.T("YouTube'da abone ol", "Subscribe on YouTube", "Auf YouTube abonnieren") },
                new { Tur = 1, Adres = InstagramAdres, Yazi = Dil.T("Instagram'da takip et", "Follow on Instagram", "Auf Instagram folgen") },
                new { Tur = 2, Adres = FacebookAdres, Yazi = Dil.T("Facebook'ta takip et", "Follow on Facebook", "Auf Facebook folgen") },
            };
            int x = x0;
            foreach (var s in liste)
            {
                var pb = new PictureBox { Image = Simge(s.Tur), Location = new Point(x, 44), Size = new Size(26, 26), Cursor = Cursors.Hand, BackColor = Koyu };
                string adres = s.Adres;
                pb.Click += (o, e) => Ac(adres);
                ipucu.SetToolTip(pb, s.Yazi);
                header.Controls.Add(pb);
                x += 34;
            }
            var lnkMail = new LinkLabel { Text = Dil.T("İletişim", "Contact", "Kontakt"), AutoSize = true, Location = new Point(x0, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkMail.LinkClicked += (o, e) => MailAc();
            ipucu.SetToolTip(lnkMail, MailAdres);
            header.Controls.Add(lnkMail);
            var lnkGit = new LinkLabel { Text = "GitHub", AutoSize = true, Location = new Point(x0 + 54, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkGit.LinkClicked += (o, e) => Ac(GitHubAdres);
            ipucu.SetToolTip(lnkGit, Dil.T("Yeni sürümler", "New versions", "Neue Versionen"));
            header.Controls.Add(lnkGit);
            lnkGit.Left = lnkMail.Right + 4;
        }

        void MailAc()
        {
            string surum = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            string konu = Dil.T("Technoscope vMix Guest Panel – Soru / Öneri", "Technoscope vMix Guest Panel – Question / Feedback", "Technoscope vMix Guest Panel – Frage / Feedback");
            string govde = Dil.T("Merhaba,\n\n\n\n", "Hello,\n\n\n\n", "Hallo,\n\n\n\n") +
                           "---\n" + Dil.T("Program sürümü: ", "Program version: ", "Programmversion: ") + surum +
                           "\nWindows: " + Environment.OSVersion.Version;
            try { Clipboard.SetText(MailAdres); } catch { }
            Ac("mailto:" + MailAdres + "?subject=" + Uri.EscapeDataString(konu) + "&body=" + Uri.EscapeDataString(govde.Replace("\n", "\r\n")));
            lblAltDurum.Text = Dil.T("Mail adresi kopyalandı: ", "Email address copied: ", "E-Mail-Adresse kopiert: ") + MailAdres;
        }
    }
}
