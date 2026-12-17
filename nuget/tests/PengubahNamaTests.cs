using System.Linq;
using AlihAksaraJawa.Nama;
using Xunit;

public class PengubahNamaTests
{
    private static string A(string s) => PengubahNama.KeAksara(s);

    [Fact]
    public void NamaUmum()
    {
        Assert.Equal("ꦱꦫꦶ", A("Sari"));
        Assert.Equal("ꦧꦸꦢꦶ", A("Budi"));
        Assert.Equal("ꦱꦫꦶ ꦮꦸꦭꦤ꧀ꦢꦫꦶ", A("Sari Wulandari"));
        Assert.Equal("ꦗꦺꦴꦏꦺꦴ", A("Joko"));
        Assert.Equal("ꦢꦼꦮꦶ", A("Dewi")); // e tanpa tanda = pepet
    }

    [Fact]
    public void HanacarakaLengkap()
    {
        Assert.Equal("ꦲꦤꦕꦫꦏ ꦢꦠꦱꦮꦭ ꦥꦝꦗꦪꦚ ꦩꦒꦧꦛꦔ",
            A("hanacaraka datasawala padhajayanya magabathanga"));
    }

    [Fact]
    public void PenutupSukuKata()
    {
        Assert.Equal("ꦲꦒꦸꦁ", A("Agung"));
        Assert.Equal("ꦧꦩ꧀ꦧꦁ", A("Bambang"));
        Assert.Equal("ꦱꦶꦒꦶꦠ꧀ ꦥꦩꦸꦁꦏꦱ꧀", A("Sigit Pamungkas"));
        Assert.Equal("ꦱꦼꦏꦂ", A("Sekar"));
        Assert.Equal("ꦲꦼꦤ꧀ꦢꦃ", A("Endah"));
        Assert.Equal("ꦫꦃꦩꦠ꧀", A("Rahmat"));
    }

    [Fact]
    public void GugusKonsonan()
    {
        Assert.Equal("ꦥꦸꦠꦿ", A("Putra"));
        Assert.Equal("ꦲꦶꦤ꧀ꦢꦿ", A("Indra"));
        Assert.Equal("ꦏꦽꦱ꧀ꦤ", A("Kresna")); // kre dengan keret
        Assert.Equal("ꦮꦶꦢꦾ", A("Widya"));
        Assert.Equal("ꦱꦠꦿꦶꦲ", A("Satria"));
        Assert.Equal("ꦲꦁꦒꦿꦲꦼꦤꦶ", A("Anggraeni"));
    }

    [Fact]
    public void VokalE()
    {
        Assert.Equal("ꦱꦼꦤꦺꦴ", A("Seno"));
        Assert.Equal("ꦱꦺꦤꦺꦴ", A("Séno"));
        Assert.Equal("ꦱꦺꦤꦺꦴ", PengubahNama.KeAksara("Seno", new Opsi { ETaling = true }));
        Assert.Equal("ꦫꦼꦠ꧀ꦤ", A("Rêtna"));
    }

    [Fact]
    public void MurdaDanSwara()
    {
        var m = new Opsi { Murda = true };
        Assert.Equal('\uA9AF', PengubahNama.KeAksara("Surabaya", m)[0]);
        Assert.Equal('\uA9B1', A("Surabaya")[0]);
        Assert.Equal('\uA998', PengubahNama.KeAksara("Nyoman", m)[0]);
        var s = new Opsi { Swara = true };
        Assert.Equal("ꦆꦤ꧀ꦢꦃ", PengubahNama.KeAksara("Indah", s));
        Assert.Equal("ꦈꦩꦂ", PengubahNama.KeAksara("Umar", s));
        Assert.Equal("ꦲꦼꦏ", PengubahNama.KeAksara("Eka", s));
    }

    [Fact]
    public void RekanDanAngka()
    {
        Assert.Equal("ꦥ꦳ꦂꦲꦤ꧀", A("Farhan"));
        Assert.Equal("ꦗ꦳ꦏꦶ", A("Zaki"));
        Assert.Equal("꧒꧐꧒꧖", A("2026"));
        Assert.Equal("ꦧꦸꦢꦶ꧈ ꦱꦫꦶ꧉", A("Budi, Sari."));
    }

    [Fact]
    public void SukuKataDanCatatan()
    {
        Assert.Equal("ꦮꦸ-ꦭꦤ꧀-ꦢ-ꦫꦶ", PengubahNama.KeAksara("Wulandari", new Opsi { SukuKata = true }));
        var h = PengubahNama.UbahNama("Seno Aulia");
        Assert.Contains(h.Catatan, c => c.Contains("pepet"));
        Assert.Contains(h.Catatan, c => c.Contains("luncur"));
        Assert.Equal(2, h.Bagian.Count(b => b.Kata));
        Assert.Equal("ꦱꦼꦤꦺꦴ ꦲꦲꦸꦭꦶꦲ", h.Aksara);
    }

    [Fact]
    public void ApostrofDanKosong()
    {
        Assert.Equal("", A(""));
        Assert.Equal("ꦩꦫꦸꦥ꦳꧀", A("Ma'ruf"));
        Assert.Equal("ꦤꦸꦂꦲꦲꦶꦤꦶ", A("Nur'aini"));
        Assert.Equal("ꦤꦸꦂꦲꦲꦶꦤꦶ", A("Nur\u2019aini"));
        Assert.Equal("@#", A("@#"));
    }

    [Fact]
    public void PenutupSebelumSemivokal()
    {
        Assert.Equal("ꦮꦃꦪꦸ", A("Wahyu"));
        Assert.Equal("ꦕꦃꦪꦺꦴ", A("Cahyo"));
        Assert.Equal("ꦱꦸꦂꦪꦤꦶ", A("Suryani"));
        Assert.Equal("ꦢꦾꦃ", A("Dyah"));
    }

    [Fact]
    public void SemuaKeluaranDiBlokJawa()
    {
        foreach (char c in A("Raden Ajeng Kartini, Sri Sultan 2026"))
        {
            Assert.True(c == ' ' || (c >= '\uA980' && c <= '\uA9DF'), c.ToString());
        }
    }

    [Fact]
    public void UtilitasUnicode()
    {
        Assert.Equal(new[] { "U+A9B1" }, PengubahNama.KodeUnicode("ꦱ"));
        Assert.Equal(new[] { "U+A9B1", "U+A9AB", "U+A9B6" }, PengubahNama.KodeUnicode("ꦱꦫꦶ"));
        Assert.Equal("sa murda", PengubahNama.NamaAksara('\uA9AF'));
        Assert.Null(PengubahNama.NamaAksara('x'));
        Assert.Equal("1.0.0", PengubahNama.Versi);
    }

    [Fact]
    public void BagianMenyimpanSukuKata()
    {
        var h = PengubahNama.UbahNama("Wulandari");
        var b = Assert.Single(h.Bagian);
        Assert.Equal("Wulandari", b.Latin);
        Assert.Equal(new[] { "ꦮꦸ", "ꦭꦤ꧀", "ꦢ", "ꦫꦶ" }, b.Suku);
        Assert.True(b.Kata);
    }
}
