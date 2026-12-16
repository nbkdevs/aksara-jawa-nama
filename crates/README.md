# aksara-jawa-nama

Pustaka dan CLI Rust untuk mengubah **nama** berhuruf Latin menjadi **Aksara Jawa** menurut bunyinya. Tanpa dependensi, jalan offline, dan memakai Unicode blok Javanese (U+A980–U+A9DF).

Selain hasil aksara, crate ini memenggal suku kata dan memberi catatan tentang ejaan yang sering ambigu pada nama, misalnya huruf *e* (pepet atau taling), vokal berurutan, dan gugus konsonan di awal kata.

Ingin mencoba langsung di peramban? Buka [Aksara Jawa nama](https://alihaksarajawa.id/aksara-jawa-nama/), konverter nama ke Aksara Jawa dengan opsi murda dan swara.

## Pasang

```sh
cargo add aksara-jawa-nama        # pustaka
cargo install aksara-jawa-nama    # CLI
```

## Pustaka

```rust
use aksara_jawa_nama::{ubah_nama, Opsi};

let hasil = ubah_nama("Sari Wulandari", &Opsi::default());
println!("{}", hasil.aksara); // ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ

let opsi = Opsi { murda: true, suku_kata: true, ..Opsi::default() };
let hasil = ubah_nama("Bagus Setiawan", &opsi);
for catatan in &hasil.catatan {
    println!("{catatan}");
}
```

| Opsi | Arti |
|---|---|
| `murda` | pakai aksara murda untuk konsonan awal yang ditulis huruf kapital (bantuan saja) |
| `swara` | tulis vokal di awal kata dengan aksara swara (ꦄ ꦆ ꦈ ꦌ ꦎ) |
| `e_taling` | baca huruf *e* tanpa tanda sebagai taling (é), bukan pepet |
| `suku_kata` | pisahkan suku kata dengan tanda hubung agar mudah diperiksa |

Fungsi lain: `ke_aksara` (langsung mengembalikan teks), `kode_unicode` (daftar kode titik Unicode), dan `nama_aksara` (nama aksara dalam bahasa Indonesia).

## Baris perintah

```sh
aksara-jawa-nama "Sari Wulandari"
aksara-jawa-nama --murda --urai "Bagus Setiawan"   # uraian tiap aksara + kode Unicode
aksara-jawa-nama --suku-kata --catatan Seno        # pemenggalan suku kata dan catatan
aksara-jawa-nama --swara Indah
aksara-jawa-nama --e-taling Dewi
aksara-jawa-nama --json "Budi"                     # keluaran JSON
echo "Dewi" | aksara-jawa-nama                     # dari masukan standar
```

## Aturan yang dipakai

| Kasus | Cara penulisan |
|---|---|
| Aksara dasar | 20 aksara nglegena, vokal bawaan *a* |
| Vokal | wulu (i), suku (u), taling (é/è), taling tarung (o), pepet (e) |
| Penutup suku kata | `-ng` → cecak, `-r` → layar, `-h` → wignyan, lainnya → pangkon |
| Gugus dengan r/y | `-ra-` → cakra, `-re-` → keret, `-ya-` → pengkal |
| Rekan | f/v, z, kh/x, sy/sh, dz, gh memakai cecak telu; q → ka |
| Vokal tanpa konsonan | dibawa aksara ha, atau aksara swara di awal kata bila opsi swara aktif |
| Apostrof | `Nur'aini` memisahkan suku kata; vokal setelah apostrof dibawa ha |
| Angka dan tanda | angka 0–9, koma, dan titik menjadi angka dan tanda Jawa |

Agar aksara tampil benar, perangkat perlu font yang mendukung Aksara Jawa, misalnya Noto Sans Javanese.

## Catatan

Hasil adalah draf ejaan berdasarkan bunyi Latin yang dimasukkan, bukan jaminan bentuk baku untuk setiap nama. Huruf kapital tidak otomatis menjadi murda, dan bunyi *e* bisa ditulis pepet atau taling. Anggap hasil sebagai saran alih aksara yang perlu diperiksa kembali, terutama untuk tato, dokumen, atau ukiran.

## Tes

```sh
cargo test
```

## Lisensi

MIT. Dibuat oleh Alih Aksara Jawa. Kontak: nbkdevs@gmail.com.
