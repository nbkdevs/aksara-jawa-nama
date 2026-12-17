using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace AlihAksaraJawa.Nama
{
    /// <summary>Opsi alih aksara nama.</summary>
    public sealed class Opsi
    {
        /// <summary>
        /// Pakai aksara murda untuk konsonan awal yang ditulis huruf kapital
        /// (hanya bantuan; murda mengikuti kaidah, bukan kapitalisasi otomatis).
        /// </summary>
        public bool Murda { get; set; }

        /// <summary>Tulis vokal di awal kata dengan aksara swara (ꦄ, ꦆ, ꦈ, ꦌ, ꦎ).</summary>
        public bool Swara { get; set; }

        /// <summary>Baca huruf <c>e</c> tanpa tanda sebagai taling (é), bukan pepet.</summary>
        public bool ETaling { get; set; }

        /// <summary>Pisahkan tiap suku kata dengan tanda hubung agar mudah diperiksa.</summary>
        public bool SukuKata { get; set; }
    }

    /// <summary>Satu bagian hasil: satu kata beserta suku katanya.</summary>
    public sealed class Bagian
    {
        internal Bagian(string latin, string aksara, IReadOnlyList<string> suku, bool kata)
        {
            Latin = latin;
            Aksara = aksara;
            Suku = suku;
            Kata = kata;
        }

        /// <summary>Teks Latin bagian ini (kata atau tanda).</summary>
        public string Latin { get; }

        /// <summary>Bentuk Aksara Jawa bagian ini.</summary>
        public string Aksara { get; }

        /// <summary>Suku kata dalam Aksara Jawa, berurutan.</summary>
        public IReadOnlyList<string> Suku { get; }

        /// <summary><c>true</c> jika bagian ini kata yang dialihaksarakan, <c>false</c> untuk tanda/spasi.</summary>
        public bool Kata { get; }
    }

    /// <summary>Hasil lengkap beserta catatan ejaan yang perlu diperiksa.</summary>
    public sealed class Hasil
    {
        internal Hasil(string aksara, IReadOnlyList<Bagian> bagian, IReadOnlyList<string> catatan)
        {
            Aksara = aksara;
            Bagian = bagian;
            Catatan = catatan;
        }

        /// <summary>Seluruh teks dalam Aksara Jawa.</summary>
        public string Aksara { get; }

        /// <summary>Bagian-bagian hasil.</summary>
        public IReadOnlyList<Bagian> Bagian { get; }

        /// <summary>Catatan dalam bahasa Indonesia tentang ejaan yang mungkin ambigu.</summary>
        public IReadOnlyList<string> Catatan { get; }
    }

    /// <summary>
    /// Mengubah <b>nama</b> yang ditulis dengan huruf Latin menjadi <b>Aksara Jawa</b> menurut bunyinya.
    /// Tanpa dependensi dan jalan offline. Hasil adalah draf ejaan: bunyi <i>e</i>, gugus konsonan,
    /// dan pemakaian murda bisa berbeda menurut pemilik nama, jadi periksa kembali sebelum dipakai.
    /// </summary>
    public static class PengubahNama
    {
        /// <summary>Versi pustaka.</summary>
        public const string Versi = "1.0.0";

        private const char Cecak = '\uA981';
        private const char Layar = '\uA982';
        private const char Wignyan = '\uA983';
        private const char Rekan = '\uA9B3';
        private const char Tarung = '\uA9B4';
        private const char Wulu = '\uA9B6';
        private const char Suku = '\uA9B8';
        private const char Taling = '\uA9BA';
        private const char Pepet = '\uA9BC';
        private const char Keret = '\uA9BD';
        private const char Pengkal = '\uA9BE';
        private const char Cakra = '\uA9BF';
        private const char Pangkon = '\uA9C0';
        private const char Ha = '\uA9B2';

        private static readonly string[] Gabungan = { "ng", "ny", "dh", "th", "kh", "sy", "sh", "dz", "gh" };

        private enum Jenis { K, V, Lain }

        private sealed class Tok
        {
            public Tok(Jenis jenis, string nilai, bool kapital)
            {
                Jenis = jenis;
                Nilai = nilai;
                Kapital = kapital;
            }

            public Jenis Jenis { get; }
            public string Nilai { get; }
            public bool Kapital { get; }
        }

        /// <summary>Ubah nama dan kembalikan hasil lengkap.</summary>
        public static Hasil UbahNama(string nama, Opsi? opsi = null)
        {
            if (nama == null) throw new ArgumentNullException(nameof(nama));
            var o = opsi ?? new Opsi();
            var chars = nama.Replace("\u2019", "'").ToCharArray();
            var bagian = new List<Bagian>();
            var catatan = new List<string>();
            int i = 0;
            while (i < chars.Length)
            {
                int mulai = i;
                bool kata = HurufLatin(chars[i]) || chars[i] == '\'';
                while (i < chars.Length && ((HurufLatin(chars[i]) || chars[i] == '\'') == kata))
                {
                    i++;
                }
                string potong = new string(chars, mulai, i - mulai);
                if (kata)
                {
                    List<string> suku;
                    if (potong.IndexOf('\'') >= 0)
                    {
                        // apostrof di dalam nama (mis. Ma'ruf) memisahkan suku kata: ha sebagai pembawa vokal
                        suku = new List<string>();
                        var potongan = potong.Split('\'');
                        for (int n = 0; n < potongan.Length; n++)
                        {
                            string p = potongan[n];
                            if (p.Length == 0) continue;
                            var bagianSuku = UbahKata(p, o, catatan);
                            // setelah apostrof, vokal di awal potongan berikutnya dibawa ha
                            if (n > 0 && !o.Swara)
                            {
                                var tok = Tokenisasi(p, o);
                                if (tok.Count > 0 && tok[0].Jenis == Jenis.V)
                                {
                                    char v = tok[0].Nilai[0];
                                    if (SwaraDari(v) != null || v == 'e')
                                    {
                                        if (bagianSuku.Count > 0)
                                        {
                                            bagianSuku[0] = Ha + TandaVokal(v);
                                        }
                                    }
                                }
                            }
                            suku.AddRange(bagianSuku);
                        }
                    }
                    else
                    {
                        suku = UbahKata(potong, o, catatan);
                    }
                    string aksara = o.SukuKata ? string.Join("-", suku) : string.Concat(suku);
                    bagian.Add(new Bagian(potong, aksara, suku, true));
                }
                else
                {
                    string aksara = string.Concat(potong.Select(LainKeJawa));
                    bagian.Add(new Bagian(potong, aksara, new List<string> { aksara }, false));
                }
            }
            if (o.Murda)
            {
                catatan.Add("Murda hanya bantuan untuk huruf kapital; pemakaian murda mengikuti kaidah, bukan kapitalisasi otomatis.");
            }
            return new Hasil(string.Concat(bagian.Select(b => b.Aksara)), bagian, catatan);
        }

        /// <summary>Versi ringkas: hanya mengembalikan teks Aksara Jawa.</summary>
        public static string KeAksara(string nama, Opsi? opsi = null) => UbahNama(nama, opsi).Aksara;

        /// <summary>Daftar kode titik Unicode (mis. <c>U+A9B1</c>) dari sebuah teks, berguna untuk memeriksa hasil.</summary>
        public static IReadOnlyList<string> KodeUnicode(string teks)
        {
            if (teks == null) throw new ArgumentNullException(nameof(teks));
            var hasil = new List<string>();
            for (int i = 0; i < teks.Length; i++)
            {
                int cp = char.ConvertToUtf32(teks, i);
                if (char.IsHighSurrogate(teks[i])) i++;
                hasil.Add("U+" + cp.ToString("X4", CultureInfo.InvariantCulture));
            }
            return hasil;
        }

        /// <summary>Nama aksara dalam bahasa Indonesia untuk satu karakter Jawa, bila dikenal; selain itu <c>null</c>.</summary>
        public static string? NamaAksara(char c)
        {
            switch (c)
            {
                case '\uA980': return "panyangga";
                case '\uA981': return "cecak";
                case '\uA982': return "layar";
                case '\uA983': return "wignyan";
                case '\uA984': return "aksara swara a";
                case '\uA986': return "aksara swara i";
                case '\uA988': return "aksara swara u";
                case '\uA98C': return "aksara swara e";
                case '\uA98E': return "aksara swara o";
                case '\uA98F': return "ka";
                case '\uA991': return "ka murda";
                case '\uA992': return "ga";
                case '\uA993': return "ga murda";
                case '\uA994': return "nga";
                case '\uA995': return "ca";
                case '\uA996': return "ca murda";
                case '\uA997': return "ja";
                case '\uA998': return "nya murda";
                case '\uA99A': return "nya";
                case '\uA99B': return "tha";
                case '\uA99D': return "dha";
                case '\uA99F': return "na murda";
                case '\uA9A0': return "ta";
                case '\uA9A1': return "ta murda";
                case '\uA9A2': return "da";
                case '\uA9A4': return "na";
                case '\uA9A5': return "pa";
                case '\uA9A6': return "pa murda";
                case '\uA9A7': return "ba";
                case '\uA9A8': return "ba murda";
                case '\uA9A9': return "ma";
                case '\uA9AA': return "ya";
                case '\uA9AB': return "ra";
                case '\uA9AD': return "la";
                case '\uA9AE': return "wa";
                case '\uA9AF': return "sa murda";
                case '\uA9B1': return "sa";
                case '\uA9B2': return "ha";
                case '\uA9B3': return "cecak telu";
                case '\uA9B4': return "tarung";
                case '\uA9B6': return "wulu";
                case '\uA9B8': return "suku";
                case '\uA9BA': return "taling";
                case '\uA9BC': return "pepet";
                case '\uA9BD': return "keret";
                case '\uA9BE': return "pengkal";
                case '\uA9BF': return "cakra";
                case '\uA9C0': return "pangkon";
                case '\uA9C8': return "pada lingsa";
                case '\uA9C9': return "pada lungsi";
                case ' ': return "spasi";
                default: return null;
            }
        }

        // ------------------------------------------------------------ pembantu

        private static bool HurufLatin(char c)
        {
            var kat = char.GetUnicodeCategory(c);
            bool alfabet = kat == UnicodeCategory.UppercaseLetter || kat == UnicodeCategory.LowercaseLetter
                || kat == UnicodeCategory.TitlecaseLetter || kat == UnicodeCategory.ModifierLetter
                || kat == UnicodeCategory.OtherLetter;
            return alfabet || (c >= '0' && c <= '9');
        }

        private static char? KonsonanDasar(string k)
        {
            switch (k)
            {
                case "h": return '\uA9B2';
                case "n": return '\uA9A4';
                case "c": return '\uA995';
                case "r": return '\uA9AB';
                case "k": case "q": return '\uA98F';
                case "d": return '\uA9A2';
                case "t": return '\uA9A0';
                case "s": return '\uA9B1';
                case "w": return '\uA9AE';
                case "l": return '\uA9AD';
                case "p": return '\uA9A5';
                case "dh": return '\uA99D';
                case "j": return '\uA997';
                case "y": return '\uA9AA';
                case "ny": return '\uA99A';
                case "m": return '\uA9A9';
                case "g": return '\uA992';
                case "b": return '\uA9A7';
                case "th": return '\uA99B';
                case "ng": return '\uA994';
                default: return null;
            }
        }

        private static char? MurdaDari(string k)
        {
            switch (k)
            {
                case "n": return '\uA99F';
                case "k": case "q": return '\uA991';
                case "c": return '\uA996';
                case "t": return '\uA9A1';
                case "s": return '\uA9AF';
                case "p": return '\uA9A6';
                case "ny": return '\uA998';
                case "g": return '\uA993';
                case "b": return '\uA9A8';
                default: return null;
            }
        }

        /// <summary>Konsonan rekan: dasar yang diberi cecak telu.</summary>
        private static string? RekanDari(string k)
        {
            switch (k)
            {
                case "f": case "v": return "p";
                case "z": return "j";
                case "kh": case "x": return "k";
                case "sy": case "sh": return "s";
                case "dz": return "d";
                case "gh": return "g";
                default: return null;
            }
        }

        private static string BentukKonsonan(string k, bool kapital, Opsi opsi)
        {
            var dasar = RekanDari(k);
            if (dasar != null)
            {
                return KonsonanDasar(dasar)!.Value.ToString() + Rekan;
            }
            if (opsi.Murda && kapital)
            {
                var m = MurdaDari(k);
                if (m != null) return m.Value.ToString();
            }
            var d = KonsonanDasar(k);
            return d != null ? d.Value.ToString() : string.Empty;
        }

        private static string TandaVokal(char v)
        {
            switch (v)
            {
                case 'i': return Wulu.ToString();
                case 'u': return Suku.ToString();
                case 'é': return Taling.ToString();
                case 'o': return string.Concat(Taling, Tarung);
                case 'e': return Pepet.ToString();
                default: return string.Empty;
            }
        }

        private static char? SwaraDari(char v)
        {
            switch (v)
            {
                case 'a': return '\uA984';
                case 'i': return '\uA986';
                case 'u': return '\uA988';
                case 'é': return '\uA98C';
                case 'o': return '\uA98E';
                default: return null;
            }
        }

        private static char LainKeJawa(char c)
        {
            if (c >= '0' && c <= '9')
            {
                return (char)(0xA9D0 + (c - '0'));
            }
            switch (c)
            {
                case ',': return '\uA9C8';
                case '.': return '\uA9C9';
                default: return c;
            }
        }

        private static char HurufKecilKhusus(char c)
        {
            // Huruf beraksen yang lazim pada ejaan nama.
            switch (c)
            {
                case 'É': return 'é';
                case 'È': return 'è';
                case 'Ê': return 'ê';
                case 'Ë': return 'e';
                default: return c;
            }
        }

        private static char Kecil(char c) => char.ToLowerInvariant(c);

        private static List<Tok> Tokenisasi(string kata, Opsi opsi)
        {
            var huruf = kata.Select(HurufKecilKhusus).ToArray();
            var hasil = new List<Tok>();
            int i = 0;
            while (i < huruf.Length)
            {
                char c = huruf[i];
                char kecil = Kecil(c);
                if (i + 1 < huruf.Length)
                {
                    string dua = string.Concat(kecil, Kecil(huruf[i + 1]));
                    if (Array.IndexOf(Gabungan, dua) >= 0)
                    {
                        hasil.Add(new Tok(Jenis.K, dua, char.IsUpper(c)));
                        i += 2;
                        continue;
                    }
                }
                char? vokal = null;
                switch (kecil)
                {
                    case 'a': case 'i': case 'u': case 'o':
                        vokal = kecil;
                        break;
                    case 'é': case 'è':
                        vokal = 'é';
                        break;
                    case 'e':
                        vokal = opsi.ETaling ? 'é' : 'e';
                        break;
                    case 'ê': case 'ë':
                        vokal = 'e';
                        break;
                }
                if (vokal != null)
                {
                    hasil.Add(new Tok(Jenis.V, vokal.Value.ToString(), false));
                    i++;
                    continue;
                }
                string ks = kecil.ToString();
                if (KonsonanDasar(ks) != null || RekanDari(ks) != null)
                {
                    hasil.Add(new Tok(Jenis.K, ks, char.IsUpper(c)));
                    i++;
                    continue;
                }
                hasil.Add(new Tok(Jenis.Lain, c.ToString(), false));
                i++;
            }
            return hasil;
        }

        private static void Catat(List<string> catatan, string s)
        {
            if (!catatan.Contains(s)) catatan.Add(s);
        }

        private static void CatatE(string kata, Opsi opsi, List<string> catatan)
        {
            if (!(kata.IndexOf('e') >= 0 || kata.IndexOf('E') >= 0)) return;
            Catat(catatan, opsi.ETaling
                ? $"Huruf e pada \"{kata}\" dibaca taling (é) karena opsi e-taling; tanpa opsi dibaca pepet."
                : $"Huruf e pada \"{kata}\" dibaca pepet; jika dilafalkan é/è, tulis é atau pakai opsi e-taling.");
        }

        /// <summary>Ubah satu kata; kembalikan suku kata dalam Aksara Jawa dan catatan.</summary>
        private static List<string> UbahKata(string kata, Opsi opsi, List<string> catatan)
        {
            var tok = Tokenisasi(kata, opsi);
            var suku = new List<string>();
            bool terbuka = false; // suku kata terakhir masih terbuka (punya vokal, belum ditutup)
            int i = 0;
            while (i < tok.Count)
            {
                var t = tok[i];
                if (t.Jenis == Jenis.Lain)
                {
                    suku.Add(LainKeJawa(t.Nilai[0]).ToString());
                    terbuka = false;
                    i++;
                    continue;
                }
                if (t.Jenis == Jenis.V)
                {
                    char v = t.Nilai[0];
                    bool awalKata = i == 0;
                    // vokal "i"/"u" setelah vokal lain sering menjadi bunyi luncur
                    if (!awalKata && tok[i - 1].Jenis == Jenis.V && (v == 'i' || v == 'u'))
                    {
                        Catat(catatan, $"Vokal berurutan dengan '{v}' pada \"{kata}\": bisa dibaca sebagai bunyi luncur (y/w); periksa pelafalannya.");
                    }
                    string s;
                    if (opsi.Swara && awalKata && SwaraDari(v) != null)
                    {
                        s = SwaraDari(v)!.Value.ToString();
                    }
                    else
                    {
                        if (v == 'e' && opsi.Swara && awalKata)
                        {
                            Catat(catatan, "Aksara swara untuk pepet (e) jarang dipakai; vokal awal ditulis dengan ha.");
                        }
                        s = Ha + TandaVokal(v);
                    }
                    if (v == 'e' || v == 'é') CatatE(kata, opsi, catatan);
                    suku.Add(s);
                    terbuka = true;
                    i++;
                    continue;
                }

                // konsonan
                string k = t.Nilai;
                bool kapital = t.Kapital;
                Tok? berikut = i + 1 < tok.Count ? tok[i + 1] : null;
                Tok? berikut2 = i + 2 < tok.Count ? tok[i + 2] : null;

                // konsonan + vokal
                if (berikut != null && berikut.Jenis == Jenis.V)
                {
                    char v = berikut.Nilai[0];
                    if (v == 'e' || v == 'é') CatatE(kata, opsi, catatan);
                    suku.Add(BentukKonsonan(k, kapital, opsi) + TandaVokal(v));
                    terbuka = true;
                    i += 2;
                    continue;
                }

                // gugus dengan y atau r: pengkal, cakra, keret
                if (berikut != null && berikut.Jenis == Jenis.K && berikut2 != null && berikut2.Jenis == Jenis.V)
                {
                    string m = berikut.Nilai;
                    char v = berikut2.Nilai[0];
                    bool penutupDulu = terbuka && (k == "h" || k == "r" || k == "ng");
                    if (!penutupDulu && k != "r" && k != "y" && k != "ng" && (m == "y" || m == "r"))
                    {
                        string dasar = BentukKonsonan(k, kapital, opsi);
                        if (m == "y")
                        {
                            suku.Add(dasar + Pengkal + TandaVokal(v));
                        }
                        else if (v == 'e')
                        {
                            suku.Add(dasar + Keret);
                        }
                        else
                        {
                            if (v == 'é') CatatE(kata, opsi, catatan);
                            suku.Add(dasar + Cakra + TandaVokal(v));
                        }
                        terbuka = true;
                        i += 3;
                        continue;
                    }
                }

                // konsonan tanpa vokal: penutup suku kata, atau konsonan mati
                if (terbuka)
                {
                    // penutup suku kata menempel pada suku kata sebelumnya
                    string tutup;
                    switch (k)
                    {
                        case "ng": tutup = Cecak.ToString(); break;
                        case "r": tutup = Layar.ToString(); break;
                        case "h": tutup = Wignyan.ToString(); break;
                        default: tutup = BentukKonsonan(k, kapital, opsi) + Pangkon; break;
                    }
                    if (RekanDari(k) != null)
                    {
                        Catat(catatan, $"Huruf rekan pada \"{kata}\" ditulis dengan cecak telu.");
                    }
                    if (suku.Count > 0) suku[suku.Count - 1] += tutup;
                    else suku.Add(tutup);
                }
                else
                {
                    if (RekanDari(k) != null)
                    {
                        Catat(catatan, $"Huruf rekan pada \"{kata}\" ditulis dengan cecak telu.");
                    }
                    if (i == 0 && berikut != null && berikut.Jenis != Jenis.Lain)
                    {
                        Catat(catatan, $"\"{kata}\" diawali gugus konsonan; konsonan pertama dimatikan dengan pangkon.");
                    }
                    suku.Add(BentukKonsonan(k, kapital, opsi) + Pangkon);
                }
                terbuka = false;
                i++;
            }
            return suku;
        }
    }
}
