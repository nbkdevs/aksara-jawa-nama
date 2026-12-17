using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AlihAksaraJawa.Nama;

internal static class Program
{
    private const string Bantuan = @"aksara-jawa-nama — ubah nama Latin menjadi Aksara Jawa menurut bunyinya

PEMAKAIAN:
    aksara-jawa-nama [OPSI] [NAMA...]
    echo ""Sari"" | aksara-jawa-nama

Jika NAMA tidak diberikan, nama dibaca dari masukan standar (satu nama per baris).

OPSI:
    -m, --murda        pakai aksara murda untuk konsonan awal berhuruf kapital
    -s, --swara        tulis vokal awal kata dengan aksara swara
    -e, --e-taling     baca huruf e tanpa tanda sebagai taling (é), bukan pepet
    -k, --suku-kata    pisahkan suku kata dengan tanda hubung
    -u, --urai         tampilkan uraian tiap aksara beserta kode Unicode
    -c, --catatan      tampilkan catatan ejaan yang perlu diperiksa
        --json         keluaran JSON (aksara, suku kata, catatan)
    -h, --bantuan      tampilkan bantuan ini
    -V, --versi        tampilkan versi

CONTOH:
    aksara-jawa-nama ""Sari Wulandari""
    aksara-jawa-nama --murda --urai ""Bagus Setiawan""
    aksara-jawa-nama --suku-kata --catatan Seno

Hasil adalah draf ejaan berdasarkan bunyi; periksa kembali sebelum dipakai.
Dibuat oleh Alih Aksara Jawa (MIT).";

    private static string JsonStr(string s)
    {
        var o = new StringBuilder("\"");
        foreach (char c in s)
        {
            switch (c)
            {
                case '"': o.Append("\\\""); break;
                case '\\': o.Append("\\\\"); break;
                case '\n': o.Append("\\n"); break;
                case '\r': o.Append("\\r"); break;
                case '\t': o.Append("\\t"); break;
                default:
                    if (c < 0x20) o.Append("\\u" + ((int)c).ToString("x4"));
                    else o.Append(c);
                    break;
            }
        }
        return o.Append('"').ToString();
    }

    private static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        var opsi = new Opsi();
        bool urai = false, catatan = false, json = false, hanyaNama = false;
        var nama = new List<string>();
        foreach (var a in args)
        {
            if (hanyaNama || !a.StartsWith("-", StringComparison.Ordinal) || a == "-")
            {
                if (a == "-" && !hanyaNama) continue;
                nama.Add(a);
                continue;
            }
            switch (a)
            {
                case "--": hanyaNama = true; break;
                case "-m": case "--murda": opsi.Murda = true; break;
                case "-s": case "--swara": opsi.Swara = true; break;
                case "-e": case "--e-taling": opsi.ETaling = true; break;
                case "-k": case "--suku-kata": opsi.SukuKata = true; break;
                case "-u": case "--urai": urai = true; break;
                case "-c": case "--catatan": catatan = true; break;
                case "--json": json = true; break;
                case "-h": case "--bantuan": case "--help":
                    Console.WriteLine(Bantuan);
                    return 0;
                case "-V": case "--versi": case "--version":
                    Console.WriteLine("aksara-jawa-nama " + PengubahNama.Versi);
                    return 0;
                default:
                    Console.Error.WriteLine($"Opsi tidak dikenal: {a}\nCoba: aksara-jawa-nama --bantuan");
                    return 2;
            }
        }
        if (nama.Count == 0)
        {
            string buf;
            try
            {
                using var pembaca = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
                buf = pembaca.ReadToEnd();
            }
            catch (IOException)
            {
                Console.Error.WriteLine("Gagal membaca masukan standar.");
                return 1;
            }
            nama = buf.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
        }
        if (nama.Count == 0)
        {
            Console.Error.WriteLine("Tidak ada nama yang diberikan.\nCoba: aksara-jawa-nama --bantuan");
            return 2;
        }

        var barisJson = new List<string>();
        foreach (var n in nama)
        {
            var h = PengubahNama.UbahNama(n, opsi);
            if (json)
            {
                var bagian = h.Bagian.Where(b => b.Kata).Select(b =>
                    $"{{\"latin\":{JsonStr(b.Latin)},\"aksara\":{JsonStr(b.Aksara)},\"suku\":[{string.Join(",", b.Suku.Select(JsonStr))}]}}");
                var cat = h.Catatan.Select(JsonStr);
                barisJson.Add($"{{\"nama\":{JsonStr(n)},\"aksara\":{JsonStr(h.Aksara)},\"bagian\":[{string.Join(",", bagian)}],\"catatan\":[{string.Join(",", cat)}]}}");
                continue;
            }
            Console.WriteLine(h.Aksara);
            if (urai)
            {
                foreach (var b in h.Bagian.Where(b => b.Kata))
                {
                    Console.WriteLine($"  {b.Latin} → {string.Join(" · ", b.Suku)}");
                    foreach (char c in b.Aksara.Where(c => c != '-'))
                    {
                        Console.WriteLine($"    {c}  {PengubahNama.KodeUnicode(c.ToString())[0]}  {PengubahNama.NamaAksara(c) ?? "?"}");
                    }
                }
            }
            if (catatan)
            {
                foreach (var c in h.Catatan)
                {
                    Console.WriteLine($"  Catatan: {c}");
                }
            }
        }
        if (json)
        {
            Console.WriteLine($"[{string.Join(",", barisJson)}]");
        }
        return 0;
    }
}
