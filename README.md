# aksara-jawa-nama

Pustaka dan alat baris perintah untuk mengubah **nama** berhuruf Latin menjadi **Aksara Jawa** menurut bunyinya, tersedia dalam Rust (crate `aksara-jawa-nama`) dan PHP (paket `alihaksarajawa/aksara-jawa-nama`). Tanpa dependensi, jalan offline, dan memakai Unicode blok Javanese (U+A980–U+A9DF). Kedua versi memberi hasil yang sama, lengkap dengan pemenggalan suku kata dan catatan tentang ejaan yang sering ambigu pada nama.

Untuk menulis [nama dalam Aksara Jawa](https://alihaksarajawa.id/aksara-jawa-nama/) langsung di peramban, atau untuk [Aksara Jawa nama](https://alihaksarajawa.id/aksara-jawa-nama/) dengan opsi murda dan swara, tersedia konverter nama di situs.

## Isi repositori

| Folder | Isi |
|---|---|
| `crates/` | crate Rust [`aksara-jawa-nama`](https://crates.io/crates/aksara-jawa-nama) (pustaka + CLI) |
| `php/` | paket PHP [`alihaksarajawa/aksara-jawa-nama`](https://packagist.org/packages/alihaksarajawa/aksara-jawa-nama) (pustaka + CLI) |

## Rust

```sh
cargo add aksara-jawa-nama        # pustaka
cargo install aksara-jawa-nama    # CLI
```

```rust
use aksara_jawa_nama::{ke_aksara, Opsi};

let aksara = ke_aksara("Sari Wulandari", &Opsi::default());
// ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ
```

## PHP

Butuh PHP 7.4 atau lebih baru dengan ekstensi mbstring.

```sh
composer require alihaksarajawa/aksara-jawa-nama
```

```php
use AlihAksaraJawa\AksaraJawaNama\PengubahNama;

echo PengubahNama::keAksara('Sari Wulandari'); // ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ

$hasil = PengubahNama::ubahNama('Seno Aulia', ['suku_kata' => true]);
print_r($hasil['catatan']);
```

## Baris perintah

CLI Rust dan PHP memakai opsi yang sama:

```sh
aksara-jawa-nama "Sari Wulandari"
aksara-jawa-nama --murda --urai "Bagus Setiawan"   # uraian tiap aksara + kode Unicode
aksara-jawa-nama --suku-kata --catatan Seno        # pemenggalan suku kata dan catatan
aksara-jawa-nama --swara Indah
aksara-jawa-nama --e-taling Dewi
aksara-jawa-nama --json "Budi"
echo "Dewi" | aksara-jawa-nama
```

| Opsi | Arti |
|---|---|
| `-m, --murda` | pakai aksara murda untuk konsonan awal berhuruf kapital (bantuan saja) |
| `-s, --swara` | tulis vokal awal kata dengan aksara swara |
| `-e, --e-taling` | baca huruf *e* tanpa tanda sebagai taling (é), bukan pepet |
| `-k, --suku-kata` | pisahkan suku kata dengan tanda hubung |
| `-u, --urai` | uraian tiap aksara beserta kode Unicode |
| `-c, --catatan` | catatan ejaan yang perlu diperiksa |
| `--json` | keluaran JSON |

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

Agar aksara tampil benar, perangkat perlu font yang mendukung Aksara Jawa, misalnya Noto Sans Javanese.

## Tes

```sh
cd crates && cargo test
composer test        # atau: php php/tests/jalankan.php
```

## Catatan

Hasil adalah draf ejaan berdasarkan bunyi Latin yang dimasukkan, bukan jaminan bentuk baku untuk setiap nama. Huruf kapital tidak otomatis menjadi murda, dan bunyi *e* bisa ditulis pepet atau taling. Anggap hasil sebagai saran alih aksara yang perlu diperiksa kembali, terutama untuk tato, dokumen, atau ukiran.

## Lisensi

MIT. Dibuat oleh Alih Aksara Jawa. Kontak: nbkdevs@gmail.com.
