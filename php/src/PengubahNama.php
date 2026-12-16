<?php

declare(strict_types=1);

namespace AlihAksaraJawa\AksaraJawaNama;

/**
 * Mengubah nama berhuruf Latin menjadi Aksara Jawa menurut bunyinya.
 *
 * Hasil berupa draf ejaan; periksa kembali sebelum dipakai.
 */
final class PengubahNama
{
    public const VERSI = '1.0.0';

    private const CECAK = "\u{A981}";
    private const LAYAR = "\u{A982}";
    private const WIGNYAN = "\u{A983}";
    private const REKAN = "\u{A9B3}";
    private const TARUNG = "\u{A9B4}";
    private const WULU = "\u{A9B6}";
    private const SUKU = "\u{A9B8}";
    private const TALING = "\u{A9BA}";
    private const PEPET = "\u{A9BC}";
    private const KERET = "\u{A9BD}";
    private const PENGKAL = "\u{A9BE}";
    private const CAKRA = "\u{A9BF}";
    private const PANGKON = "\u{A9C0}";
    private const HA = "\u{A9B2}";

    private const DASAR = [
        'h' => "\u{A9B2}", 'n' => "\u{A9A4}", 'c' => "\u{A995}", 'r' => "\u{A9AB}",
        'k' => "\u{A98F}", 'q' => "\u{A98F}", 'd' => "\u{A9A2}", 't' => "\u{A9A0}",
        's' => "\u{A9B1}", 'w' => "\u{A9AE}", 'l' => "\u{A9AD}", 'p' => "\u{A9A5}",
        'dh' => "\u{A99D}", 'j' => "\u{A997}", 'y' => "\u{A9AA}", 'ny' => "\u{A99A}",
        'm' => "\u{A9A9}", 'g' => "\u{A992}", 'b' => "\u{A9A7}", 'th' => "\u{A99B}",
        'ng' => "\u{A994}",
    ];

    private const MURDA = [
        'n' => "\u{A99F}", 'k' => "\u{A991}", 'q' => "\u{A991}", 'c' => "\u{A996}",
        't' => "\u{A9A1}", 's' => "\u{A9AF}", 'p' => "\u{A9A6}", 'ny' => "\u{A998}",
        'g' => "\u{A993}", 'b' => "\u{A9A8}",
    ];

    private const REKAN_PETA = [
        'f' => 'p', 'v' => 'p', 'z' => 'j', 'kh' => 'k', 'x' => 'k',
        'sy' => 's', 'sh' => 's', 'dz' => 'd', 'gh' => 'g',
    ];

    private const GABUNGAN = ['ng', 'ny', 'dh', 'th', 'kh', 'sy', 'sh', 'dz', 'gh'];

    private const SWARA = [
        'a' => "\u{A984}", 'i' => "\u{A986}", 'u' => "\u{A988}",
        'é' => "\u{A98C}", 'o' => "\u{A98E}",
    ];

    private const NAMA_AKSARA = [
        0xA981 => 'cecak', 0xA982 => 'layar', 0xA983 => 'wignyan',
        0xA984 => 'aksara swara a', 0xA986 => 'aksara swara i', 0xA988 => 'aksara swara u',
        0xA98C => 'aksara swara e', 0xA98E => 'aksara swara o',
        0xA98F => 'ka', 0xA991 => 'ka murda', 0xA992 => 'ga', 0xA993 => 'ga murda',
        0xA994 => 'nga', 0xA995 => 'ca', 0xA996 => 'ca murda', 0xA997 => 'ja',
        0xA998 => 'nya murda', 0xA99A => 'nya', 0xA99B => 'tha', 0xA99D => 'dha',
        0xA99F => 'na murda', 0xA9A0 => 'ta', 0xA9A1 => 'ta murda', 0xA9A2 => 'da',
        0xA9A4 => 'na', 0xA9A5 => 'pa', 0xA9A6 => 'pa murda', 0xA9A7 => 'ba',
        0xA9A8 => 'ba murda', 0xA9A9 => 'ma', 0xA9AA => 'ya', 0xA9AB => 'ra',
        0xA9AD => 'la', 0xA9AE => 'wa', 0xA9AF => 'sa murda', 0xA9B1 => 'sa',
        0xA9B2 => 'ha', 0xA9B3 => 'cecak telu', 0xA9B4 => 'tarung', 0xA9B6 => 'wulu',
        0xA9B8 => 'suku', 0xA9BA => 'taling', 0xA9BC => 'pepet', 0xA9BD => 'keret',
        0xA9BE => 'pengkal', 0xA9BF => 'cakra', 0xA9C0 => 'pangkon',
        0xA9C8 => 'pada lingsa', 0xA9C9 => 'pada lungsi',
    ];

    /**
     * Ubah nama dan kembalikan hanya teks Aksara Jawa.
     *
     * @param array{murda?:bool,swara?:bool,e_taling?:bool,suku_kata?:bool} $opsi
     */
    public static function keAksara(string $nama, array $opsi = []): string
    {
        return self::ubahNama($nama, $opsi)['aksara'];
    }

    /**
     * Ubah nama dan kembalikan hasil lengkap.
     *
     * @param array{murda?:bool,swara?:bool,e_taling?:bool,suku_kata?:bool} $opsi
     * @return array{aksara:string,bagian:list<array{latin:string,aksara:string,suku:list<string>,kata:bool}>,catatan:list<string>}
     */
    public static function ubahNama(string $nama, array $opsi = []): array
    {
        $o = [
            'murda' => (bool) ($opsi['murda'] ?? false),
            'swara' => (bool) ($opsi['swara'] ?? false),
            'e_taling' => (bool) ($opsi['e_taling'] ?? false),
            'suku_kata' => (bool) ($opsi['suku_kata'] ?? false),
        ];
        $teks = str_replace("\u{2019}", "'", $nama);
        $chars = self::huruf($teks);
        $bagian = [];
        $catatan = [];
        $n = count($chars);
        $i = 0;
        while ($i < $n) {
            $mulai = $i;
            $kata = self::hurufKata($chars[$i]);
            while ($i < $n && self::hurufKata($chars[$i]) === $kata) {
                $i++;
            }
            $potong = implode('', array_slice($chars, $mulai, $i - $mulai));
            if ($kata) {
                if (str_contains($potong, "'")) {
                    $suku = [];
                    foreach (explode("'", $potong) as $k => $p) {
                        if ($p === '') {
                            continue;
                        }
                        $sub = self::ubahKata($p, $o, $catatan);
                        if ($k > 0 && !$o['swara']) {
                            $tok = self::tokenisasi($p, $o);
                            if ($tok !== [] && $tok[0][0] === 'v') {
                                $sub[0] = self::HA . self::tandaVokal($tok[0][1]);
                            }
                        }
                        $suku = array_merge($suku, $sub);
                    }
                } else {
                    $suku = self::ubahKata($potong, $o, $catatan);
                }
                $aksara = $o['suku_kata'] ? implode('-', $suku) : implode('', $suku);
                $bagian[] = ['latin' => $potong, 'aksara' => $aksara, 'suku' => $suku, 'kata' => true];
            } else {
                $aksara = implode('', array_map([self::class, 'lainKeJawa'], self::huruf($potong)));
                $bagian[] = ['latin' => $potong, 'aksara' => $aksara, 'suku' => [$aksara], 'kata' => false];
            }
        }
        if ($o['murda']) {
            $catatan[] = 'Murda hanya bantuan untuk huruf kapital; pemakaian murda mengikuti kaidah, bukan kapitalisasi otomatis.';
        }
        return [
            'aksara' => implode('', array_column($bagian, 'aksara')),
            'bagian' => $bagian,
            'catatan' => $catatan,
        ];
    }

    /** @return list<string> kode titik Unicode, mis. "U+A9B1" */
    public static function kodeUnicode(string $teks): array
    {
        return array_map(
            static fn (string $c): string => sprintf('U+%04X', mb_ord($c, 'UTF-8')),
            self::huruf($teks)
        );
    }

    /** Nama aksara dalam bahasa Indonesia untuk satu karakter Jawa, atau null. */
    public static function namaAksara(string $c): ?string
    {
        if ($c === ' ') {
            return 'spasi';
        }
        return self::NAMA_AKSARA[mb_ord($c, 'UTF-8')] ?? null;
    }

    /** @return list<string> */
    private static function huruf(string $s): array
    {
        if ($s === '') {
            return [];
        }
        return preg_split('//u', $s, -1, PREG_SPLIT_NO_EMPTY) ?: [];
    }

    private static function hurufKata(string $c): bool
    {
        return $c === "'" || preg_match('/^[\p{L}\p{N}]$/u', $c) === 1;
    }

    private static function kecil(string $c): string
    {
        return mb_strtolower($c, 'UTF-8');
    }

    private static function kapital(string $c): bool
    {
        return mb_strtoupper($c, 'UTF-8') === $c && mb_strtolower($c, 'UTF-8') !== $c;
    }

    private static function tandaVokal(string $v): string
    {
        switch ($v) {
            case 'i': return self::WULU;
            case 'u': return self::SUKU;
            case 'é': return self::TALING;
            case 'o': return self::TALING . self::TARUNG;
            case 'e': return self::PEPET;
            default: return '';
        }
    }

    private static function bentukKonsonan(string $k, bool $kapital, array $o): string
    {
        if (isset(self::REKAN_PETA[$k])) {
            return self::DASAR[self::REKAN_PETA[$k]] . self::REKAN;
        }
        if ($o['murda'] && $kapital && isset(self::MURDA[$k])) {
            return self::MURDA[$k];
        }
        return self::DASAR[$k] ?? '';
    }

    private static function lainKeJawa(string $c): string
    {
        if (strlen($c) === 1 && $c >= '0' && $c <= '9') {
            return mb_chr(0xA9D0 + (int) $c, 'UTF-8');
        }
        if ($c === ',') {
            return "\u{A9C8}";
        }
        if ($c === '.') {
            return "\u{A9C9}";
        }
        return $c;
    }

    /**
     * @return list<array{0:string,1:string,2:bool}> token [jenis k|v|l, nilai, kapital]
     */
    private static function tokenisasi(string $kata, array $o): array
    {
        $h = self::huruf($kata);
        $out = [];
        $n = count($h);
        for ($i = 0; $i < $n; $i++) {
            $c = $h[$i];
            $kecil = self::kecil($c);
            if ($i + 1 < $n) {
                $dua = $kecil . self::kecil($h[$i + 1]);
                if (in_array($dua, self::GABUNGAN, true)) {
                    $out[] = ['k', $dua, self::kapital($c)];
                    $i++;
                    continue;
                }
            }
            $vokal = null;
            switch ($kecil) {
                case 'a': case 'i': case 'u': case 'o':
                    $vokal = $kecil;
                    break;
                case 'é': case 'è':
                    $vokal = 'é';
                    break;
                case 'e':
                    $vokal = $o['e_taling'] ? 'é' : 'e';
                    break;
                case 'ê': case 'ë':
                    $vokal = 'e';
                    break;
            }
            if ($vokal !== null) {
                $out[] = ['v', $vokal, false];
                continue;
            }
            if (isset(self::DASAR[$kecil]) || isset(self::REKAN_PETA[$kecil])) {
                $out[] = ['k', $kecil, self::kapital($c)];
                continue;
            }
            $out[] = ['l', $c, false];
        }
        return $out;
    }

    private static function catat(array &$catatan, string $s): void
    {
        if (!in_array($s, $catatan, true)) {
            $catatan[] = $s;
        }
    }

    private static function catatE(string $kata, array $o, array &$catatan): void
    {
        if (preg_match('/[eE]/', $kata) !== 1) {
            return;
        }
        self::catat($catatan, $o['e_taling']
            ? "Huruf e pada \"{$kata}\" dibaca taling (é) karena opsi e-taling; tanpa opsi dibaca pepet."
            : "Huruf e pada \"{$kata}\" dibaca pepet; jika dilafalkan é/è, tulis é atau pakai opsi e-taling.");
    }

    /** @return list<string> suku kata */
    private static function ubahKata(string $kata, array $o, array &$catatan): array
    {
        $tok = self::tokenisasi($kata, $o);
        $suku = [];
        $terbuka = false;
        $n = count($tok);
        for ($i = 0; $i < $n;) {
            [$jenis, $nilai, $kapital] = $tok[$i];
            if ($jenis === 'l') {
                $suku[] = self::lainKeJawa($nilai);
                $terbuka = false;
                $i++;
                continue;
            }
            if ($jenis === 'v') {
                $v = $nilai;
                if ($i > 0 && $tok[$i - 1][0] === 'v' && ($v === 'i' || $v === 'u')) {
                    self::catat($catatan, "Vokal berurutan dengan '{$v}' pada \"{$kata}\": bisa dibaca sebagai bunyi luncur (y/w); periksa pelafalannya.");
                }
                if ($o['swara'] && $i === 0 && isset(self::SWARA[$v])) {
                    $suku[] = self::SWARA[$v];
                } else {
                    if ($v === 'e' && $o['swara'] && $i === 0) {
                        self::catat($catatan, 'Aksara swara untuk pepet (e) jarang dipakai; vokal awal ditulis dengan ha.');
                    }
                    $suku[] = self::HA . self::tandaVokal($v);
                }
                if ($v === 'e' || $v === 'é') {
                    self::catatE($kata, $o, $catatan);
                }
                $terbuka = true;
                $i++;
                continue;
            }

            // konsonan
            $k = $nilai;
            $b1 = $tok[$i + 1] ?? null;
            $b2 = $tok[$i + 2] ?? null;

            if ($b1 !== null && $b1[0] === 'v') {
                if ($b1[1] === 'e' || $b1[1] === 'é') {
                    self::catatE($kata, $o, $catatan);
                }
                $suku[] = self::bentukKonsonan($k, $kapital, $o) . self::tandaVokal($b1[1]);
                $terbuka = true;
                $i += 2;
                continue;
            }

            if ($b1 !== null && $b1[0] === 'k' && $b2 !== null && $b2[0] === 'v') {
                $m = $b1[1];
                $v = $b2[1];
                $penutupDulu = $terbuka && in_array($k, ['h', 'r', 'ng'], true);
                if (!$penutupDulu && !in_array($k, ['r', 'y', 'ng'], true) && ($m === 'y' || $m === 'r')) {
                    $dasar = self::bentukKonsonan($k, $kapital, $o);
                    if ($m === 'y') {
                        $suku[] = $dasar . self::PENGKAL . self::tandaVokal($v);
                    } elseif ($v === 'e') {
                        $suku[] = $dasar . self::KERET;
                    } else {
                        if ($v === 'é') {
                            self::catatE($kata, $o, $catatan);
                        }
                        $suku[] = $dasar . self::CAKRA . self::tandaVokal($v);
                    }
                    $terbuka = true;
                    $i += 3;
                    continue;
                }
            }

            if (isset(self::REKAN_PETA[$k])) {
                self::catat($catatan, "Huruf rekan pada \"{$kata}\" ditulis dengan cecak telu.");
            }
            if ($terbuka) {
                switch ($k) {
                    case 'ng': $tutup = self::CECAK; break;
                    case 'r': $tutup = self::LAYAR; break;
                    case 'h': $tutup = self::WIGNYAN; break;
                    default: $tutup = self::bentukKonsonan($k, $kapital, $o) . self::PANGKON;
                }
                if ($suku === []) {
                    $suku[] = $tutup;
                } else {
                    $suku[count($suku) - 1] .= $tutup;
                }
            } else {
                if ($i === 0 && $b1 !== null && $b1[0] !== 'l') {
                    self::catat($catatan, "\"{$kata}\" diawali gugus konsonan; konsonan pertama dimatikan dengan pangkon.");
                }
                $suku[] = self::bentukKonsonan($k, $kapital, $o) . self::PANGKON;
            }
            $terbuka = false;
            $i++;
        }
        return $suku;
    }
}
