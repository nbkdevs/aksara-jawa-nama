<?php

declare(strict_types=1);

// Tes sederhana tanpa dependensi: php php/tests/jalankan.php

require __DIR__ . '/../src/PengubahNama.php';

use AlihAksaraJawa\AksaraJawaNama\PengubahNama as P;

$lulus = 0;
$gagal = 0;

function cek(string $nama, $nyata, $harap): void
{
    global $lulus, $gagal;
    if ($nyata === $harap) {
        $lulus++;
        return;
    }
    $gagal++;
    echo "GAGAL: {$nama}\n  hasil : " . json_encode($nyata, JSON_UNESCAPED_UNICODE) . "\n  harap : " . json_encode($harap, JSON_UNESCAPED_UNICODE) . "\n";
}

$kasus = [
    ['Sari', 'ꦱꦫꦶ'],
    ['Budi', 'ꦧꦸꦢꦶ'],
    ['Sari Wulandari', 'ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ'],
    ['Joko', 'ꦗꦺꦴꦏꦺꦴ'],
    ['Dewi', 'ꦢꦼꦮꦶ'],
    ['hanacaraka datasawala padhajayanya magabathanga', 'ꦲꦤꦕꦫꦏ ꦢꦠꦱꦮꦭ ꦥꦝꦗꦪꦚ ꦩꦒꦧꦛꦔ'],
    ['Agung', 'ꦲꦒꦸꦁ'],
    ['Bambang', 'ꦧꦩ꧀ꦧꦁ'],
    ['Sigit Pamungkas', 'ꦱꦶꦒꦶꦠ꧀ ꦥꦩꦸꦁꦏꦱ꧀'],
    ['Sekar', 'ꦱꦼꦏꦂ'],
    ['Endah', 'ꦲꦼꦤ꧀ꦢꦃ'],
    ['Rahmat', 'ꦫꦃꦩꦠ꧀'],
    ['Putra', 'ꦥꦸꦠꦿ'],
    ['Indra', 'ꦲꦶꦤ꧀ꦢꦿ'],
    ['Kresna', 'ꦏꦽꦱ꧀ꦤ'],
    ['Widya', 'ꦮꦶꦢꦾ'],
    ['Satria', 'ꦱꦠꦿꦶꦲ'],
    ['Anggraeni', 'ꦲꦁꦒꦿꦲꦼꦤꦶ'],
    ['Wahyu', 'ꦮꦃꦪꦸ'],
    ['Suryani', 'ꦱꦸꦂꦪꦤꦶ'],
    ['Séno', 'ꦱꦺꦤꦺꦴ'],
    ['Farhan', 'ꦥ꦳ꦂꦲꦤ꧀'],
    ['Zaki', 'ꦗ꦳ꦏꦶ'],
    ['2026', '꧒꧐꧒꧖'],
    ['Budi, Sari.', 'ꦧꦸꦢꦶ꧈ ꦱꦫꦶ꧉'],
    ["Ma'ruf", 'ꦩꦫꦸꦥ꦳꧀'],
    ["Nur'aini", 'ꦤꦸꦂꦲꦲꦶꦤꦶ'],
    ['', ''],
    ['@#', '@#'],
];
foreach ($kasus as [$latin, $jawa]) {
    cek("keAksara({$latin})", P::keAksara($latin), $jawa);
}

cek('e-taling', P::keAksara('Seno', ['e_taling' => true]), 'ꦱꦺꦤꦺꦴ');
cek('murda', mb_substr(P::keAksara('Surabaya', ['murda' => true]), 0, 1, 'UTF-8'), "\u{A9AF}");
cek('tanpa murda', mb_substr(P::keAksara('Surabaya'), 0, 1, 'UTF-8'), "\u{A9B1}");
cek('swara', P::keAksara('Indah', ['swara' => true]), 'ꦆꦤ꧀ꦢꦃ');
cek('suku kata', P::keAksara('Wulandari', ['suku_kata' => true]), 'ꦮꦸ-ꦭꦤ꧀-ꦢ-ꦫꦶ');

$h = P::ubahNama('Seno Aulia');
cek('catatan pepet', (bool) preg_grep('/pepet/', $h['catatan']), true);
cek('catatan luncur', (bool) preg_grep('/luncur/', $h['catatan']), true);
cek('jumlah kata', count(array_filter($h['bagian'], fn ($b) => $b['kata'])), 2);

cek('kode unicode', P::kodeUnicode('ꦱ'), ['U+A9B1']);
cek('nama aksara', P::namaAksara("\u{A9AF}"), 'sa murda');
cek('nama aksara tak dikenal', P::namaAksara('x'), null);

$semua = P::keAksara('Raden Ajeng Kartini, Sri Sultan 2026');
$luar = array_filter(preg_split('//u', $semua, -1, PREG_SPLIT_NO_EMPTY), function ($c) {
    $cp = mb_ord($c, 'UTF-8');
    return $c !== ' ' && ($cp < 0xA980 || $cp > 0xA9DF);
});
cek('semua di blok Jawa', $luar, []);

echo "Tes PHP: {$lulus} lulus, {$gagal} gagal\n";
exit($gagal === 0 ? 0 : 1);
