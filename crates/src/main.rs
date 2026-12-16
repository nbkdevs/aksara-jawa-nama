//! CLI `aksara-jawa-nama`: ubah nama Latin menjadi Aksara Jawa.

use aksara_jawa_nama::{kode_unicode, nama_aksara, ubah_nama, Opsi};
use std::io::{self, Read, Write};
use std::process::exit;

const BANTUAN: &str = "\
aksara-jawa-nama — ubah nama Latin menjadi Aksara Jawa menurut bunyinya

PEMAKAIAN:
    aksara-jawa-nama [OPSI] [NAMA...]
    echo \"Sari\" | aksara-jawa-nama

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
    aksara-jawa-nama \"Sari Wulandari\"
    aksara-jawa-nama --murda --urai \"Bagus Setiawan\"
    aksara-jawa-nama --suku-kata --catatan Seno

Hasil adalah draf ejaan berdasarkan bunyi; periksa kembali sebelum dipakai.
Dibuat oleh Alih Aksara Jawa (MIT).";

fn json_str(s: &str) -> String {
    let mut o = String::from("\"");
    for c in s.chars() {
        match c {
            '"' => o.push_str("\\\""),
            '\\' => o.push_str("\\\\"),
            '\n' => o.push_str("\\n"),
            '\r' => o.push_str("\\r"),
            '\t' => o.push_str("\\t"),
            c if (c as u32) < 0x20 => o.push_str(&format!("\\u{:04x}", c as u32)),
            c => o.push(c),
        }
    }
    o.push('"');
    o
}

fn main() {
    let args: Vec<String> = std::env::args().skip(1).collect();
    let mut opsi = Opsi::default();
    let mut urai = false;
    let mut catatan = false;
    let mut json = false;
    let mut nama: Vec<String> = Vec::new();
    let mut hanya_nama = false;
    for a in args {
        if hanya_nama || !a.starts_with('-') || a == "-" {
            if a == "-" && !hanya_nama {
                continue;
            }
            nama.push(a);
            continue;
        }
        match a.as_str() {
            "--" => hanya_nama = true,
            "-m" | "--murda" => opsi.murda = true,
            "-s" | "--swara" => opsi.swara = true,
            "-e" | "--e-taling" => opsi.e_taling = true,
            "-k" | "--suku-kata" => opsi.suku_kata = true,
            "-u" | "--urai" => urai = true,
            "-c" | "--catatan" => catatan = true,
            "--json" => json = true,
            "-h" | "--bantuan" | "--help" => {
                println!("{BANTUAN}");
                return;
            }
            "-V" | "--versi" | "--version" => {
                println!("aksara-jawa-nama {}", env!("CARGO_PKG_VERSION"));
                return;
            }
            lain => {
                eprintln!("Opsi tidak dikenal: {lain}\nCoba: aksara-jawa-nama --bantuan");
                exit(2);
            }
        }
    }
    if nama.is_empty() {
        let mut buf = String::new();
        if io::stdin().read_to_string(&mut buf).is_err() {
            eprintln!("Gagal membaca masukan standar.");
            exit(1);
        }
        nama = buf.lines().map(|l| l.trim().to_string()).filter(|l| !l.is_empty()).collect();
    }
    if nama.is_empty() {
        eprintln!("Tidak ada nama yang diberikan.\nCoba: aksara-jawa-nama --bantuan");
        exit(2);
    }

    let out = io::stdout();
    let mut w = out.lock();
    let mut baris_json = Vec::new();
    for n in &nama {
        let h = ubah_nama(n, &opsi);
        if json {
            let bagian: Vec<String> = h
                .bagian
                .iter()
                .filter(|b| b.kata)
                .map(|b| {
                    let suku: Vec<String> = b.suku.iter().map(|s| json_str(s)).collect();
                    format!("{{\"latin\":{},\"aksara\":{},\"suku\":[{}]}}", json_str(&b.latin), json_str(&b.aksara), suku.join(","))
                })
                .collect();
            let cat: Vec<String> = h.catatan.iter().map(|c| json_str(c)).collect();
            baris_json.push(format!(
                "{{\"nama\":{},\"aksara\":{},\"bagian\":[{}],\"catatan\":[{}]}}",
                json_str(n),
                json_str(&h.aksara),
                bagian.join(","),
                cat.join(",")
            ));
            continue;
        }
        let _ = writeln!(w, "{}", h.aksara);
        if urai {
            for b in h.bagian.iter().filter(|b| b.kata) {
                let _ = writeln!(w, "  {} → {}", b.latin, b.suku.join(" · "));
                for c in b.aksara.chars().filter(|c| *c != '-') {
                    let nama = nama_aksara(c).unwrap_or("?");
                    let _ = writeln!(w, "    {}  {}  {}", c, kode_unicode(&c.to_string())[0], nama);
                }
            }
        }
        if catatan {
            for c in &h.catatan {
                let _ = writeln!(w, "  Catatan: {c}");
            }
        }
    }
    if json {
        let _ = writeln!(w, "[{}]", baris_json.join(","));
    }
}
