//! # aksara-jawa-nama
//!
//! Mengubah **nama** yang ditulis dengan huruf Latin menjadi **Aksara Jawa** menurut bunyinya.
//! Pustaka ini tanpa dependensi dan jalan offline.
//!
//! ```
//! use aksara_jawa_nama::{ubah_nama, Opsi};
//!
//! let hasil = ubah_nama("Sari Wulandari", &Opsi::default());
//! assert_eq!(hasil.aksara, "ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ");
//! ```
//!
//! Hasil adalah draf ejaan: bunyi *e*, gugus konsonan, dan pemakaian murda bisa berbeda
//! menurut pemilik nama, jadi periksa kembali sebelum dipakai.

#![forbid(unsafe_code)]

// ---------------------------------------------------------------- aksara
const CECAK: char = '\u{A981}';
const LAYAR: char = '\u{A982}';
const WIGNYAN: char = '\u{A983}';
const REKAN: char = '\u{A9B3}';
const TARUNG: char = '\u{A9B4}';
const WULU: char = '\u{A9B6}';
const SUKU: char = '\u{A9B8}';
const TALING: char = '\u{A9BA}';
const PEPET: char = '\u{A9BC}';
const KERET: char = '\u{A9BD}';
const PENGKAL: char = '\u{A9BE}';
const CAKRA: char = '\u{A9BF}';
const PANGKON: char = '\u{A9C0}';
const HA: char = '\u{A9B2}';

/// Opsi alih aksara nama.
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub struct Opsi {
    /// Pakai aksara murda untuk konsonan awal yang ditulis huruf kapital
    /// (hanya bantuan; murda mengikuti kaidah, bukan kapitalisasi otomatis).
    pub murda: bool,
    /// Tulis vokal di awal kata dengan aksara swara (ꦄ, ꦆ, ꦈ, ꦌ, ꦎ).
    pub swara: bool,
    /// Baca huruf *e* tanpa tanda sebagai taling (é), bukan pepet.
    pub e_taling: bool,
    /// Pisahkan tiap suku kata dengan tanda hubung agar mudah diperiksa.
    pub suku_kata: bool,
}

impl Default for Opsi {
    fn default() -> Self {
        Opsi { murda: false, swara: false, e_taling: false, suku_kata: false }
    }
}

/// Satu bagian hasil: satu kata beserta suku katanya.
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct Bagian {
    /// Teks Latin bagian ini (kata atau tanda).
    pub latin: String,
    /// Bentuk Aksara Jawa bagian ini.
    pub aksara: String,
    /// Suku kata dalam Aksara Jawa, berurutan.
    pub suku: Vec<String>,
    /// `true` jika bagian ini kata yang dialihaksarakan, `false` untuk tanda/spasi.
    pub kata: bool,
}

/// Hasil lengkap beserta catatan ejaan yang perlu diperiksa.
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct Hasil {
    /// Seluruh teks dalam Aksara Jawa.
    pub aksara: String,
    /// Bagian-bagian hasil.
    pub bagian: Vec<Bagian>,
    /// Catatan dalam bahasa Indonesia tentang ejaan yang mungkin ambigu.
    pub catatan: Vec<String>,
}

#[derive(Debug, Clone, PartialEq, Eq)]
enum Tok {
    /// konsonan (latin), huruf kapital?
    K(String, bool),
    /// vokal: a i u e é o
    V(char),
    Lain(char),
}

const GABUNGAN: [&str; 9] = ["ng", "ny", "dh", "th", "kh", "sy", "sh", "dz", "gh"];

fn konsonan_dasar(k: &str) -> Option<char> {
    Some(match k {
        "h" => '\u{A9B2}',
        "n" => '\u{A9A4}',
        "c" => '\u{A995}',
        "r" => '\u{A9AB}',
        "k" | "q" => '\u{A98F}',
        "d" => '\u{A9A2}',
        "t" => '\u{A9A0}',
        "s" => '\u{A9B1}',
        "w" => '\u{A9AE}',
        "l" => '\u{A9AD}',
        "p" => '\u{A9A5}',
        "dh" => '\u{A99D}',
        "j" => '\u{A997}',
        "y" => '\u{A9AA}',
        "ny" => '\u{A99A}',
        "m" => '\u{A9A9}',
        "g" => '\u{A992}',
        "b" => '\u{A9A7}',
        "th" => '\u{A99B}',
        "ng" => '\u{A994}',
        _ => return None,
    })
}

fn murda_dari(k: &str) -> Option<char> {
    Some(match k {
        "n" => '\u{A99F}',
        "k" | "q" => '\u{A991}',
        "c" => '\u{A996}',
        "t" => '\u{A9A1}',
        "s" => '\u{A9AF}',
        "p" => '\u{A9A6}',
        "ny" => '\u{A998}',
        "g" => '\u{A993}',
        "b" => '\u{A9A8}',
        _ => return None,
    })
}

/// Konsonan rekan: (dasar, perlu cecak telu?)
fn rekan_dari(k: &str) -> Option<&'static str> {
    Some(match k {
        "f" | "v" => "p",
        "z" => "j",
        "kh" | "x" => "k",
        "sy" | "sh" => "s",
        "dz" => "d",
        "gh" => "g",
        _ => return None,
    })
}

fn bentuk_konsonan(k: &str, kapital: bool, opsi: &Opsi) -> String {
    if let Some(dasar) = rekan_dari(k) {
        let mut s = String::new();
        s.push(konsonan_dasar(dasar).unwrap());
        s.push(REKAN);
        return s;
    }
    if opsi.murda && kapital {
        if let Some(m) = murda_dari(k) {
            return m.to_string();
        }
    }
    konsonan_dasar(k).map(|c| c.to_string()).unwrap_or_default()
}

fn tanda_vokal(v: char) -> String {
    match v {
        'i' => WULU.to_string(),
        'u' => SUKU.to_string(),
        'é' => TALING.to_string(),
        'o' => format!("{TALING}{TARUNG}"),
        'e' => PEPET.to_string(),
        _ => String::new(),
    }
}

fn swara_dari(v: char) -> Option<char> {
    Some(match v {
        'a' => '\u{A984}',
        'i' => '\u{A986}',
        'u' => '\u{A988}',
        'é' => '\u{A98C}',
        'o' => '\u{A98E}',
        _ => return None,
    })
}

fn lain_ke_jawa(c: char) -> char {
    if c.is_ascii_digit() {
        return char::from_u32(0xA9D0 + (c as u32 - '0' as u32)).unwrap();
    }
    match c {
        ',' => '\u{A9C8}',
        '.' => '\u{A9C9}',
        _ => c,
    }
}

fn huruf_kecil_khusus(c: char) -> char {
    // Huruf beraksen yang lazim pada ejaan nama.
    match c {
        'É' => 'é',
        'È' => 'è',
        'Ê' => 'ê',
        'Ë' => 'e',
        'é' | 'è' | 'ê' | 'ë' | 'e' => c,
        _ => c,
    }
}

fn tokenisasi(kata: &str, opsi: &Opsi) -> Vec<Tok> {
    let huruf: Vec<char> = kata.chars().map(huruf_kecil_khusus).collect();
    let mut out = Vec::new();
    let mut i = 0;
    while i < huruf.len() {
        let c = huruf[i];
        let kecil = c.to_lowercase().next().unwrap_or(c);
        let dua: String = huruf[i..(i + 2).min(huruf.len())]
            .iter()
            .map(|x| x.to_lowercase().next().unwrap_or(*x))
            .collect();
        if dua.chars().count() == 2 && GABUNGAN.contains(&dua.as_str()) {
            out.push(Tok::K(dua, c.is_uppercase()));
            i += 2;
            continue;
        }
        let vokal = match kecil {
            'a' => Some('a'),
            'i' => Some('i'),
            'u' => Some('u'),
            'o' => Some('o'),
            'é' | 'è' => Some('é'),
            'e' => Some(if opsi.e_taling { 'é' } else { 'e' }),
            'ê' | 'ë' => Some('e'),
            _ => None,
        };
        if let Some(v) = vokal {
            out.push(Tok::V(v));
            i += 1;
            continue;
        }
        let ks = kecil.to_string();
        if konsonan_dasar(&ks).is_some() || rekan_dari(&ks).is_some() {
            out.push(Tok::K(ks, c.is_uppercase()));
            i += 1;
            continue;
        }
        out.push(Tok::Lain(c));
        i += 1;
    }
    out
}

/// Ubah satu kata; kembalikan suku kata dalam Aksara Jawa dan catatan.
fn ubah_kata(kata: &str, opsi: &Opsi, catatan: &mut Vec<String>) -> Vec<String> {
    let tok = tokenisasi(kata, opsi);
    let mut suku: Vec<String> = Vec::new();
    let mut terbuka = false; // suku kata terakhir masih terbuka (punya vokal, belum ditutup)
    let mut i = 0;
    let catat = |c: &mut Vec<String>, s: String| {
        if !c.contains(&s) {
            c.push(s);
        }
    };

    while i < tok.len() {
        match &tok[i] {
            Tok::Lain(c) => {
                suku.push(lain_ke_jawa(*c).to_string());
                terbuka = false;
                i += 1;
            }
            Tok::V(v) => {
                let v = *v;
                let awal_kata = i == 0;
                // vokal "i"/"u" setelah vokal lain sering menjadi bunyi luncur
                if let (false, Some(Tok::V(_))) = (awal_kata, i.checked_sub(1).map(|j| &tok[j])) {
                    if v == 'i' || v == 'u' {
                        catat(catatan, format!(
                            "Vokal berurutan dengan '{v}' pada \"{kata}\": bisa dibaca sebagai bunyi luncur (y/w); periksa pelafalannya."
                        ));
                    }
                }
                let s = if opsi.swara && awal_kata && swara_dari(v).is_some() {
                    swara_dari(v).unwrap().to_string()
                } else {
                    if v == 'e' && opsi.swara && awal_kata {
                        catat(catatan, "Aksara swara untuk pepet (e) jarang dipakai; vokal awal ditulis dengan ha.".into());
                    }
                    format!("{HA}{}", tanda_vokal(v))
                };
                if v == 'e' || v == 'é' {
                    catat_e(kata, opsi, &mut *catatan);
                }
                suku.push(s);
                terbuka = true;
                i += 1;
            }
            Tok::K(k, kapital) => {
                let k = k.clone();
                let kapital = *kapital;
                let berikut = tok.get(i + 1);
                let berikut2 = tok.get(i + 2);

                // konsonan + vokal
                if let Some(Tok::V(v)) = berikut {
                    if *v == 'e' || *v == 'é' {
                        catat_e(kata, opsi, &mut *catatan);
                    }
                    suku.push(format!("{}{}", bentuk_konsonan(&k, kapital, opsi), tanda_vokal(*v)));
                    terbuka = true;
                    i += 2;
                    continue;
                }

                // gugus dengan y atau r: pengkal, cakra, keret
                if let (Some(Tok::K(m, _)), Some(Tok::V(v))) = (berikut, berikut2) {
                    let penutup_dulu = terbuka && (k == "h" || k == "r" || k == "ng");
                    if !penutup_dulu && k != "r" && k != "y" && k != "ng" && (m == "y" || m == "r") {
                        let dasar = bentuk_konsonan(&k, kapital, opsi);
                        if m == "y" {
                            suku.push(format!("{dasar}{PENGKAL}{}", tanda_vokal(*v)));
                        } else if *v == 'e' {
                            suku.push(format!("{dasar}{KERET}"));
                        } else {
                            if *v == 'é' {
                                catat_e(kata, opsi, &mut *catatan);
                            }
                            suku.push(format!("{dasar}{CAKRA}{}", tanda_vokal(*v)));
                        }
                        terbuka = true;
                        i += 3;
                        continue;
                    }
                }

                // konsonan tanpa vokal: penutup suku kata, atau konsonan mati
                if terbuka {
                    // penutup suku kata menempel pada suku kata sebelumnya
                    let tutup = match k.as_str() {
                        "ng" => CECAK.to_string(),
                        "r" => LAYAR.to_string(),
                        "h" => WIGNYAN.to_string(),
                        _ => format!("{}{PANGKON}", bentuk_konsonan(&k, kapital, opsi)),
                    };
                    if rekan_dari(&k).is_some() {
                        catat(catatan, format!("Huruf rekan pada \"{kata}\" ditulis dengan cecak telu."));
                    }
                    match suku.last_mut() {
                        Some(akhir) => akhir.push_str(&tutup),
                        None => suku.push(tutup),
                    }
                } else {
                    if rekan_dari(&k).is_some() {
                        catat(catatan, format!("Huruf rekan pada \"{kata}\" ditulis dengan cecak telu."));
                    }
                    if i == 0 && berikut.is_some() && !matches!(berikut, Some(Tok::Lain(_))) {
                        catat(catatan, format!(
                            "\"{kata}\" diawali gugus konsonan; konsonan pertama dimatikan dengan pangkon."
                        ));
                    }
                    suku.push(format!("{}{PANGKON}", bentuk_konsonan(&k, kapital, opsi)));
                }
                terbuka = false;
                i += 1;
            }
        }
    }
    suku
}

fn catat_e(kata: &str, opsi: &Opsi, catatan: &mut Vec<String>) {
    let polos = kata.chars().any(|c| c == 'e' || c == 'E');
    if !polos {
        return;
    }
    let s = if opsi.e_taling {
        format!("Huruf e pada \"{kata}\" dibaca taling (é) karena opsi e-taling; tanpa opsi dibaca pepet.")
    } else {
        format!("Huruf e pada \"{kata}\" dibaca pepet; jika dilafalkan é/è, tulis é atau pakai opsi e-taling.")
    };
    if !catatan.contains(&s) {
        catatan.push(s);
    }
}

fn huruf_latin(c: char) -> bool {
    c.is_alphabetic() || c.is_ascii_digit()
}

/// Ubah nama (atau beberapa nama) dari Latin ke Aksara Jawa.
pub fn ubah_nama(nama: &str, opsi: &Opsi) -> Hasil {
    let teks: String = nama.chars().collect::<String>().replace('\u{2019}', "'");
    let chars: Vec<char> = teks.chars().collect();
    let mut bagian = Vec::new();
    let mut catatan = Vec::new();
    let mut i = 0;
    while i < chars.len() {
        let mulai = i;
        let kata = huruf_latin(chars[i]) || chars[i] == '\'';
        while i < chars.len() && ((huruf_latin(chars[i]) || chars[i] == '\'') == kata) {
            i += 1;
        }
        let potong: String = chars[mulai..i].iter().collect();
        if kata {
            // apostrof di dalam nama (mis. Ma'ruf) memisahkan suku kata: ha sebagai pembawa vokal
            let bersih: String = potong.chars().filter(|c| *c != '\'').collect();
            let suku = if potong.contains('\'') {
                let mut s = Vec::new();
                let potongan: Vec<&str> = potong.split('\'').collect();
                for (n, p) in potongan.iter().enumerate() {
                    if p.is_empty() {
                        continue;
                    }
                    let mut bagian_suku = ubah_kata(p, opsi, &mut catatan);
                    // setelah apostrof, vokal di awal potongan berikutnya dibawa ha
                    if n > 0 && !opsi.swara {
                        if let Some(Tok::V(v)) = tokenisasi(p, opsi).first() {
                            if swara_dari(*v).is_some() || *v == 'e' {
                                if let Some(awal) = bagian_suku.first_mut() {
                                    *awal = format!("{HA}{}", tanda_vokal(*v));
                                }
                            }
                        }
                    }
                    s.extend(bagian_suku);
                }
                s
            } else {
                ubah_kata(&bersih, opsi, &mut catatan)
            };
            let aksara: String = if opsi.suku_kata { suku.join("-") } else { suku.concat() };
            bagian.push(Bagian { latin: potong, aksara, suku, kata: true });
        } else {
            let aksara: String = potong.chars().map(lain_ke_jawa).collect();
            bagian.push(Bagian { latin: potong.clone(), aksara: aksara.clone(), suku: vec![aksara], kata: false });
        }
    }
    if opsi.murda {
        catatan.push("Murda hanya bantuan untuk huruf kapital; pemakaian murda mengikuti kaidah, bukan kapitalisasi otomatis.".into());
    }
    let aksara = bagian.iter().map(|b| b.aksara.as_str()).collect::<Vec<_>>().join("");
    Hasil { aksara, bagian, catatan }
}

/// Versi ringkas: hanya mengembalikan teks Aksara Jawa.
pub fn ke_aksara(nama: &str, opsi: &Opsi) -> String {
    ubah_nama(nama, opsi).aksara
}

/// Daftar kode titik Unicode (mis. `U+A9B1`) dari sebuah teks, berguna untuk memeriksa hasil.
pub fn kode_unicode(teks: &str) -> Vec<String> {
    teks.chars().map(|c| format!("U+{:04X}", c as u32)).collect()
}

/// Nama aksara dalam bahasa Indonesia untuk satu karakter Jawa, bila dikenal.
pub fn nama_aksara(c: char) -> Option<&'static str> {
    Some(match c {
        '\u{A980}' => "panyangga",
        '\u{A981}' => "cecak",
        '\u{A982}' => "layar",
        '\u{A983}' => "wignyan",
        '\u{A984}' => "aksara swara a",
        '\u{A986}' => "aksara swara i",
        '\u{A988}' => "aksara swara u",
        '\u{A98C}' => "aksara swara e",
        '\u{A98E}' => "aksara swara o",
        '\u{A98F}' => "ka",
        '\u{A991}' => "ka murda",
        '\u{A992}' => "ga",
        '\u{A993}' => "ga murda",
        '\u{A994}' => "nga",
        '\u{A995}' => "ca",
        '\u{A996}' => "ca murda",
        '\u{A997}' => "ja",
        '\u{A998}' => "nya murda",
        '\u{A99A}' => "nya",
        '\u{A99B}' => "tha",
        '\u{A99D}' => "dha",
        '\u{A99F}' => "na murda",
        '\u{A9A0}' => "ta",
        '\u{A9A1}' => "ta murda",
        '\u{A9A2}' => "da",
        '\u{A9A4}' => "na",
        '\u{A9A5}' => "pa",
        '\u{A9A6}' => "pa murda",
        '\u{A9A7}' => "ba",
        '\u{A9A8}' => "ba murda",
        '\u{A9A9}' => "ma",
        '\u{A9AA}' => "ya",
        '\u{A9AB}' => "ra",
        '\u{A9AD}' => "la",
        '\u{A9AE}' => "wa",
        '\u{A9AF}' => "sa murda",
        '\u{A9B1}' => "sa",
        '\u{A9B2}' => "ha",
        '\u{A9B3}' => "cecak telu",
        '\u{A9B4}' => "tarung",
        '\u{A9B6}' => "wulu",
        '\u{A9B8}' => "suku",
        '\u{A9BA}' => "taling",
        '\u{A9BC}' => "pepet",
        '\u{A9BD}' => "keret",
        '\u{A9BE}' => "pengkal",
        '\u{A9BF}' => "cakra",
        '\u{A9C0}' => "pangkon",
        '\u{A9C8}' => "pada lingsa",
        '\u{A9C9}' => "pada lungsi",
        ' ' => "spasi",
        _ => return None,
    })
}
