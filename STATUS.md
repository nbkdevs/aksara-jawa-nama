# STATUS alihaksarajawa.id softrank
Sheet: https://docs.google.com/spreadsheets/d/1FmeV4d5lJ4V8EcWGSosv0CQSXUEt5xA-fs2I2qOygkE
Rencana: PLAN.md. Diperbarui 14 Des 2026 (tangkap hari 2–4). Rencana diperbarui 11 Des: pembagian: 39 beranda, 22 halaman dalam, 1 halaman privasi (Edge) (diperbarui 11 Des 3:50 PM).

## 12 Des 2026 (Hari 1)
- Dibangun: ekstensi Keyboard Aksara Jawa (Edge/Chrome + Firefox) dan tema Chrome Batik (keyboard-aksara-jawa/release, store/).
- Mozilla Addons (baris 3): DIKIRIM, Pending Review. https://addons.mozilla.org/en-US/addon/keyboard-aksara-jawa/ (belum diverifikasi rel; hanya kolom support URL).
- Chrome Web Store tema Batik (baris 4): LIVE (dicek 14 Des 2026, halaman publik berjudul "Batik", Homepage https://alihaksarajawa.id/). https://chromewebstore.google.com/detail/dnklmkihfgenmcmpbpofaldkdfglgika
- Edge Add-ons (baris 2): TERTUNDA, partner.microsoft.com tidak terjangkau dari browser box (ERR_FAILED); perlu dicoba lagi.

## 14 Des 2026 (Senin): mengejar hari 2–4 (rutin 13 dan 14 Des tidak jalan)
Dicek ulang: Mozilla baris 3 masih Pending Review (API AMO 401 = ada tetapi belum publik). CWS baris 4 sudah LIVE.

Hari 3 (dikerjakan penuh):
- npm `alih-aksara-jawa` 1.0.0 LIVE https://www.npmjs.com/package/alih-aksara-jawa (baris 18; homepage = beranda).
- PyPI `hanacaraka-latih` 1.0.0 LIVE https://pypi.org/project/hanacaraka-latih/ (baris 19; Homepage project_urls = beranda).
- GitHub nbkdevs/hanacaraka-latih LIVE https://github.com/nbkdevs/hanacaraka-latih (baris 20; homepage = /blog/hanacaraka/).

Hari 2 (sebagian):
- GitHub nbkdevs/alih-aksara-jawa LIVE https://github.com/nbkdevs/alih-aksara-jawa (baris 17).
- Aplikasi Android (Flutter) dibangun, diuji (15 tes), APK dan AAB ditandatangani: keyboard-aksara-jawa/release/. KIT AMAZON siap (store/listing-amazon.md), butuh peramban masuk (baris 5–15).
- Tema Firefox Batik dibangun dan lolos web-ext lint: release/batik-firefox-theme-1.0.0.zip. KIT AMO siap (store/listing-amo-theme.md), butuh peramban masuk (baris 16).

Hari 4 (dikerjakan lebih awal):
- Docker Hub iamnazzal/keyboard-aksara-jawa (amd64+arm64, repo publik, README beranda) LIVE https://hub.docker.com/r/iamnazzal/keyboard-aksara-jawa (baris 21).
- HF Space iamnazzal/keyboard-aksara-jawa LIVE https://huggingface.co/spaces/iamnazzal/keyboard-aksara-jawa (baris 22). rel tautan README = nofollow (diverifikasi), jadi kolom Link Type diubah ke Nofollow.
- GitHub nbkdevs/keyboard-aksara-jawa LIVE https://github.com/nbkdevs/keyboard-aksara-jawa (baris 23).
- Mirror otomatis: jsDelivr LIVE (rel nofollow, homepage terbaca) baris 24. UNPKG (500 saat dicek), npmmirror (sinkron masih 0.0.0-stage, sync diminta), Yarn dan PyPI Stats belum menampilkan tautan: Pending Review, cek ulang besok.

## 14 Des 2026, 3:10 PM PKT: pengajuan peramban
- Firefox AMO tema "Batik" (baris 16): Awaiting Review (Pending Review). https://addons.mozilla.org/en-US/firefox/addon/batik-aksara-jawa/ . Homepage dan support: https://alihaksarajawa.id/. Lisensi CC BY 4.0 (AMO tidak menyediakan MIT untuk tema). Tanpa tag.
- Amazon Appstore "Keyboard Aksara Jawa" (baris 5–15, 11 pasar): dikirim 14 Des 2026 3:10 PM PKT. App ID amzn1.devportal.mobileapp.e448ba31af7c48df8027fcc75d9c8b3c. Semua 11 baris Pending Review; Item URL "ASIN pending" (satu pengajuan untuk semua pasar). Kolom situs/dukungan: https://alihaksarajawa.id/. Listing bahasa Inggris (konsol tidak menyediakan bahasa Indonesia); kategori Education.
- Edge Add-ons (baris 2): masih tertunda.

## 15 Des 2026 (Selasa, Hari 4): pengecekan ulang
Hari 4 sudah dikerjakan lebih awal (baris 21-24). Hari ini hanya cek ulang:
- Mozilla Addons ekstensi (baris 3) dan tema Batik (baris 16): LIVE (API AMO publik 200; homepage alihaksarajawa.id). rel tidak terlihat di HTML statis (render klien); tetap Nofollow sesuai rencana.
- PyPI Stats (baris 28): LIVE, tautan https://alihaksarajawa.id/ tanpa rel (Dofollow).
- UNPKG (25): URL hanya di package.json, tidak ada tautan klik: Pending Review. npmmirror (26): masih 0.0.0-stage. Yarn (27): tidak ada tautan. Tetap Pending Review.
- Edge (2): masih tertunda; Amazon (5-15): masih Pending Review.

## 16 Des 2026 (Rabu, Hari 5)
Dibangun: repo nbkdevs/aksara-jawa-nama (crate Rust di crates/, paket PHP di php/ + composer.json di root). Tes: cargo test 12 tes integrasi + 1 doctest lulus; tes PHP 41 lulus; keluaran Rust dan PHP identik pada 2.604 nama acak × 6 kombinasi opsi; cargo package + cargo publish --dry-run OK; composer validate --strict OK.

- crates.io `aksara-jawa-nama` 1.0.0 (baris 29): LIVE https://crates.io/crates/aksara-jawa-nama . Homepage field (URL polos) tanpa rel = Dofollow; tautan README "Aksara Jawa nama" rel="nofollow noopener noreferrer". Target /aksara-jawa-nama/ sesuai rencana.
- Packagist `alihaksarajawa/aksara-jawa-nama` (baris 30): LIVE https://packagist.org/packages/alihaksarajawa/aksara-jawa-nama (dikirim 16 Des via sesi peramban nbkdevs, v1.0.0 sudah dirayapi). "Homepage", penulis "Alih Aksara Jawa" dan README "nama dalam Aksara Jawa" → /aksara-jawa-nama/, semua rel="nofollow ... ugc" (Nofollow). Packagist menandai "Language: Rust" karena repo juga berisi crate Rust; tidak masalah. Edge Add-ons (baris 2): partner.microsoft.com masih tidak terjangkau dari box (curl 000), tetap belum dikirim.
- GitHub nbkdevs/aksara-jawa-nama (baris 31): LIVE https://github.com/nbkdevs/aksara-jawa-nama . README "Aksara Jawa nama" dan "nama dalam Aksara Jawa" + homepage repo, semua rel nofollow, target /aksara-jawa-nama/.
- Socket.dev (baris 32): LIVE https://socket.dev/npm/package/alih-aksara-jawa (README npm tampil, ada tautan "Aksara Jawa" ke beranda). rel tidak bisa dibaca dari box (tantangan Cloudflare); tetap Nofollow sesuai rencana/pengamatan proyek sebelumnya.
- deps.dev (baris 33): LIVE https://deps.dev/npm/alih-aksara-jawa . Homepage "https://alihaksarajawa.id/" rel="nofollow noopener noreferrer" (Nofollow).
- Ecosyste.ms Packages (baris 34): LIVE https://packages.ecosyste.ms/registries/npmjs.org/packages/alih-aksara-jawa . "Homepage" → beranda, rel="nofollow" → kolom Link Type diubah ke Nofollow (rencana Dofollow).
- Safety DB (baris 35): LIVE https://getsafety.com/packages/pypi/hanacaraka-latih (dari data.safetycli.com). "Package homepage" → beranda, rel="noopener noreferrer" (Dofollow).
- docs.rs (baris 36): LIVE https://docs.rs/crate/aksara-jawa-nama/latest . "Homepage" dan README "Aksara Jawa nama" → /aksara-jawa-nama/, tanpa rel (Dofollow).

Cek ulang sisa hari sebelumnya:
- UNPKG (baris 25): LIVE https://app.unpkg.com/alih-aksara-jawa@1.0.0 . Tautan situs "alihaksarajawa.id" → beranda, tanpa rel (Dofollow).
- Yarn (baris 27): LIVE https://yarnpkg.com/package?name=alih-aksara-jawa . "Website" (rel noopener noreferrer) dan README "Aksara Jawa" / "alihaksarajawa.id" / "panduan Aksara Jawa" tanpa rel → beranda (Dofollow).
- npmmirror (baris 26): masih 0.0.0-stage, tanpa tautan. Tetap Pending Review.
- Edge Add-ons (baris 2): pencarian Edge Add-ons "Keyboard Aksara Jawa" tidak menemukan ekstensi kita (belum dikirim). Masih tertunda.
- Amazon Appstore (baris 5–15): pencarian "Keyboard Aksara Jawa" di amazon.com, .it, .de, .es, .co.jp, .ca, .com.br, .com.mx, .com.au tidak menemukan aplikasi kita; .co.uk dan .fr memberi halaman galat/kosong. Tetap Pending Review.
- AMO baris 3 dan 16: tetap LIVE (API publik 200), tidak berubah.

## 17 Des 2026 (Kamis, Hari 6)
- NuGet `AlihAksaraJawa.Nama` 1.0.0 (baris 38): LIVE https://www.nuget.org/packages/AlihAksaraJawa.Nama . Sumber: `nuget/` (pustaka net8.0 + netstandard2.0, CLI di `nuget/cli`, tes di `nuget/tests`; 13 tes xunit lulus; keluaran identik dengan crate Rust pada 4.016 nama × 16 kombinasi opsi). "Project website" dan README URL polos → beranda, rel nofollow (Nofollow).
- lib.rs (baris 41): LIVE https://lib.rs/crates/aksara-jawa-nama . "Aksara Jawa nama" dan "Home (alihaksarajawa.id)" → /aksara-jawa-nama/, rel nofollow ugc (Nofollow).
