use aksara_jawa_nama::{ke_aksara, kode_unicode, nama_aksara, ubah_nama, Opsi};

fn a(s: &str) -> String {
    ke_aksara(s, &Opsi::default())
}

#[test]
fn nama_umum() {
    assert_eq!(a("Sari"), "ꦱꦫꦶ");
    assert_eq!(a("Budi"), "ꦧꦸꦢꦶ");
    assert_eq!(a("Sari Wulandari"), "ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ");
    assert_eq!(a("Joko"), "ꦗꦺꦴꦏꦺꦴ");
    assert_eq!(a("Dewi"), "ꦢꦼꦮꦶ"); // e tanpa tanda = pepet
}

#[test]
fn hanacaraka_lengkap() {
    assert_eq!(a("hanacaraka datasawala padhajayanya magabathanga"),
               "ꦲꦤꦕꦫꦏ ꦢꦠꦱꦮꦭ ꦥꦝꦗꦪꦚ ꦩꦒꦧꦛꦔ");
}

#[test]
fn penutup_suku_kata() {
    assert_eq!(a("Agung"), "ꦲꦒꦸꦁ");
    assert_eq!(a("Bambang"), "ꦧꦩ꧀ꦧꦁ");
    assert_eq!(a("Sigit Pamungkas"), "ꦱꦶꦒꦶꦠ꧀ ꦥꦩꦸꦁꦏꦱ꧀");
    assert_eq!(a("Sekar"), "ꦱꦼꦏꦂ");
    assert_eq!(a("Endah"), "ꦲꦼꦤ꧀ꦢꦃ");
    assert_eq!(a("Rahmat"), "ꦫꦃꦩꦠ꧀");
}

#[test]
fn gugus_konsonan() {
    assert_eq!(a("Putra"), "ꦥꦸꦠꦿ");
    assert_eq!(a("Indra"), "ꦲꦶꦤ꧀ꦢꦿ");
    assert_eq!(a("Kresna"), "ꦏꦽꦱ꧀ꦤ"); // kre dengan keret
    assert_eq!(a("Widya"), "ꦮꦶꦢꦾ");
    assert_eq!(a("Satria"), "ꦱꦠꦿꦶꦲ");
    assert_eq!(a("Anggraeni"), "ꦲꦁꦒꦿꦲꦼꦤꦶ");
}

#[test]
fn vokal_e() {
    assert_eq!(a("Seno"), "ꦱꦼꦤꦺꦴ");
    assert_eq!(a("Séno"), "ꦱꦺꦤꦺꦴ");
    assert_eq!(ke_aksara("Seno", &Opsi { e_taling: true, ..Default::default() }), "ꦱꦺꦤꦺꦴ");
    assert_eq!(a("Rêtna"), "ꦫꦼꦠ꧀ꦤ");
}

#[test]
fn murda_dan_swara() {
    let m = Opsi { murda: true, ..Default::default() };
    assert_eq!(ke_aksara("Surabaya", &m).chars().next(), Some('\u{A9AF}'));
    assert_eq!(ke_aksara("Surabaya", &Opsi::default()).chars().next(), Some('\u{A9B1}'));
    assert_eq!(ke_aksara("Nyoman", &m).chars().next(), Some('\u{A998}'));
    let s = Opsi { swara: true, ..Default::default() };
    assert_eq!(ke_aksara("Indah", &s), "ꦆꦤ꧀ꦢꦃ");
    assert_eq!(ke_aksara("Umar", &s), "ꦈꦩꦂ");
    assert_eq!(ke_aksara("Eka", &s), "ꦲꦼꦏ");
}

#[test]
fn rekan_dan_angka() {
    assert_eq!(a("Farhan"), "ꦥ꦳ꦂꦲꦤ꧀");
    assert_eq!(a("Zaki"), "ꦗ꦳ꦏꦶ");
    assert_eq!(a("2026"), "꧒꧐꧒꧖");
    assert_eq!(a("Budi, Sari."), "ꦧꦸꦢꦶ꧈ ꦱꦫꦶ꧉");
}

#[test]
fn suku_kata_dan_catatan() {
    let o = Opsi { suku_kata: true, ..Default::default() };
    assert_eq!(ke_aksara("Wulandari", &o), "ꦮꦸ-ꦭꦤ꧀-ꦢ-ꦫꦶ");
    let h = ubah_nama("Seno Aulia", &Opsi::default());
    assert!(h.catatan.iter().any(|c| c.contains("pepet")));
    assert!(h.catatan.iter().any(|c| c.contains("luncur")));
    assert_eq!(h.bagian.iter().filter(|b| b.kata).count(), 2);
}

#[test]
fn apostrof_dan_kosong() {
    assert_eq!(a(""), "");
    assert_eq!(a("Ma'ruf"), "ꦩꦫꦸꦥ꦳꧀");
    assert_eq!(a("Nur'aini"), "ꦤꦸꦂꦲꦲꦶꦤꦶ");
    assert_eq!(a("@#"), "@#");
}

#[test]
fn penutup_sebelum_semivokal() {
    assert_eq!(a("Wahyu"), "ꦮꦃꦪꦸ");
    assert_eq!(a("Cahyo"), "ꦕꦃꦪꦺꦴ");
    assert_eq!(a("Suryani"), "ꦱꦸꦂꦪꦤꦶ");
    assert_eq!(a("Dyah"), "ꦢꦾꦃ");
}

#[test]
fn semua_keluaran_di_blok_jawa() {
    let j = a("Raden Ajeng Kartini, Sri Sultan 2026");
    for c in j.chars() {
        let cp = c as u32;
        assert!(c == ' ' || (0xA980..=0xA9DF).contains(&cp), "{c}");
    }
}

#[test]
fn utilitas_unicode() {
    assert_eq!(kode_unicode("ꦱ"), vec!["U+A9B1"]);
    assert_eq!(nama_aksara('\u{A9AF}'), Some("sa murda"));
    assert_eq!(nama_aksara('x'), None);
}
