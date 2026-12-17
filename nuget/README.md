# AlihAksaraJawa.Nama

Pustaka C# (.NET) untuk mengubah **nama** berhuruf Latin menjadi **Aksara Jawa** menurut bunyinya. Tanpa dependensi, jalan offline, dan memakai Unicode blok Javanese (U+A980–U+A9DF). Logikanya sama dengan crate Rust `aksara-jawa-nama` dan paket PHP `alihaksarajawa/aksara-jawa-nama`, sehingga ketiga versi memberi hasil yang sama.

Selain hasil aksara, pustaka ini memenggal suku kata dan memberi catatan tentang ejaan yang sering ambigu pada nama, misalnya huruf *e* (pepet atau taling), vokal berurutan, dan gugus konsonan di awal kata.

Situs: https://alihaksarajawa.id/

## Pasang

```sh
dotnet add package AlihAksaraJawa.Nama
```

Mendukung .NET 8 dan .NET Standard 2.0 (.NET Framework 4.6.1+, .NET Core 2.0+).

## Pemakaian

```csharp
using AlihAksaraJawa.Nama;

string aksara = PengubahNama.KeAksara("Sari Wulandari");
Console.WriteLine(aksara); // ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ

var hasil = PengubahNama.UbahNama("Seno Aulia", new Opsi { SukuKata = true });
foreach (var bagian in hasil.Bagian.Where(b => b.Kata))
    Console.WriteLine($"{bagian.Latin} → {string.Join(" · ", bagian.Suku)}");
foreach (var catatan in hasil.Catatan)
    Console.WriteLine(catatan);
```

| Opsi | Arti |
|---|---|
| `Murda` | pakai aksara murda untuk konsonan awal yang ditulis huruf kapital (bantuan saja) |
| `Swara` | tulis vokal di awal kata dengan aksara swara (ꦄ ꦆ ꦈ ꦌ ꦎ) |
| `ETaling` | baca huruf *e* tanpa tanda sebagai taling (é), bukan pepet |
| `SukuKata` | pisahkan suku kata dengan tanda hubung agar mudah diperiksa |

Fungsi lain: `PengubahNama.KeAksara` (langsung mengembalikan teks), `PengubahNama.KodeUnicode` (daftar kode titik Unicode), dan `PengubahNama.NamaAksara` (nama aksara dalam bahasa Indonesia). `UbahNama` mengembalikan `Hasil` berisi `Aksara`, daftar `Bagian` (teks Latin, aksara, suku kata), dan daftar `Catatan`.

## Baris perintah

Kode sumber CLI ada di folder `nuget/cli` repositori:

```sh
dotnet run --project nuget/cli -- "Sari Wulandari"
dotnet run --project nuget/cli -- --murda --urai "Bagus Setiawan"   # uraian tiap aksara + kode Unicode
dotnet run --project nuget/cli -- --suku-kata --catatan Seno        # pemenggalan suku kata dan catatan
dotnet run --project nuget/cli -- --swara Indah
dotnet run --project nuget/cli -- --e-taling Dewi
dotnet run --project nuget/cli -- --json "Budi"                     # keluaran JSON
echo "Dewi" | dotnet run --project nuget/cli                        # dari masukan standar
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
dotnet test nuget/tests
```

## Lisensi

MIT. Dibuat oleh Alih Aksara Jawa. Kontak: nbkdevs@gmail.com.
