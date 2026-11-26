using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger;

/// <summary>
/// Ana pencere. Form'un KeyPreview özelliği açık olduğu için, pencere içindeki hangi
/// kontrol odakta olursa olsun KeyDown/KeyUp/KeyPress olayları önce form'a gelir.
/// Global hook kullanılmaz: pencere odakta değilse Windows bu olayları hiç göndermez.
/// </summary>
public partial class AnaForm : Form
{
    private static readonly Color KayitAcikRengi = Color.FromArgb(198, 40, 40);
    private static readonly Color KayitKapaliRengi = Color.FromArgb(97, 97, 97);

    private readonly TusKaydedici _kaydedici = new();

    // Dosyaya en son kaydedildiğinde kaç kayıt vardı; çıkışta uyarı için.
    private int _dosyayaYazilanSayi;

    public AnaForm()
    {
        InitializeComponent();
        _kaydedici.KayitEklendi += Kaydedici_KayitEklendi;
        _kaydedici.DurumDegisti += (_, _) => DurumuGoster();
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        DurumuGoster();
    }

    // ---------- Başlat / Durdur ----------

    private void btnBaslat_Click(object? sender, EventArgs e)
    {
        if (!chkKeyDown.Checked && !chkKeyUp.Checked && !chkKeyPress.Checked)
        {
            MessageBox.Show("Kayda başlamak için en az bir olay türü seçin.", "Olay türü seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _kaydedici.Baslat();
        DurumMesaji("Kayıt başladı. Deneme alanına yazabilirsiniz.");
        // Odak butonda kalırsa Space/Enter butona basar; yazma alanına taşı.
        txtDeneme.Focus();
    }

    private void btnDurdur_Click(object? sender, EventArgs e)
    {
        _kaydedici.Durdur();
        DurumMesaji($"Kayıt durduruldu. Toplam {_kaydedici.Kayitlar.Count} olay.");
    }

    private void DurumuGoster()
    {
        bool acik = _kaydedici.KayitAcik;
        lblKayitDurumu.BackColor = acik ? KayitAcikRengi : KayitKapaliRengi;
        lblKayitDurumu.Text = acik
            ? $"●  KAYIT AÇIK  —  {_kaydedici.BaslamaZamani:HH:mm:ss} itibarıyla tuşlar kaydediliyor"
            : "■  KAYIT KAPALI";
        Text = acik ? "● Key Event Logger (Eğitsel) — kayıt açık" : "Key Event Logger (Eğitsel)";

        btnBaslat.Enabled = !acik;
        btnDurdur.Enabled = acik;
    }

    // ---------- Klavye olayları ----------

    private void AnaForm_KeyDown(object? sender, KeyEventArgs e)
    {
        _kaydedici.Ekle(TusKaydi.TusOlayindan(OlayTuru.KeyDown, e));
    }

    private void AnaForm_KeyUp(object? sender, KeyEventArgs e)
    {
        _kaydedici.Ekle(TusKaydi.TusOlayindan(OlayTuru.KeyUp, e));
    }

    private void AnaForm_KeyPress(object? sender, KeyPressEventArgs e)
    {
        _kaydedici.Ekle(TusKaydi.KarakterOlayindan(e));
    }

    private void Kaydedici_KayitEklendi(object? sender, TusKaydi kayit)
    {
        lstKayitlar.Items.Add(kayit);
        lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1; // en son kayda kaydır
        grpKayitlar.Text = $"Olay kayıtları ({_kaydedici.Kayitlar.Count})";
        if (kayit.Olay == OlayTuru.KeyDown) IstatistigiGuncelle();
    }

    private void OlayFiltresi_CheckedChanged(object? sender, EventArgs e)
    {
        _kaydedici.OlayIzlensin(OlayTuru.KeyDown, chkKeyDown.Checked);
        _kaydedici.OlayIzlensin(OlayTuru.KeyUp, chkKeyUp.Checked);
        _kaydedici.OlayIzlensin(OlayTuru.KeyPress, chkKeyPress.Checked);
    }

    // ---------- Odak bilgisi ----------

    private void AnaForm_Activated(object? sender, EventArgs e)
    {
        lblOdak.Text = "Pencere odakta";
        lblOdak.ForeColor = SystemColors.ControlText;
    }

    private void AnaForm_Deactivate(object? sender, EventArgs e)
    {
        // Pencere arka plana geçince Windows olay göndermez; kullanıcıya bunu göster.
        lblOdak.Text = "Pencere odakta değil — tuşlar yakalanmıyor";
        lblOdak.ForeColor = KayitAcikRengi;
    }

    // ---------- İstatistik ----------

    private void IstatistigiGuncelle()
    {
        lblToplam.Text = $"Toplam tuş: {_kaydedici.ToplamTusSayisi}";

        lstEnSik.BeginUpdate();
        lstEnSik.Items.Clear();
        int sira = 1;
        foreach (var (tus, adet) in _kaydedici.EnSikTuslar(8))
            lstEnSik.Items.Add($"{sira++,2}. {tus,-12} {adet,4} kez");
        lstEnSik.EndUpdate();
    }

    private void DurumMesaji(string mesaj)
    {
        lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
    }

    // ---------- Temizle / Kaydet ----------

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        int adet = _kaydedici.Kayitlar.Count;
        _kaydedici.Temizle();
        _dosyayaYazilanSayi = 0;
        lstKayitlar.Items.Clear();
        txtDeneme.Clear();
        grpKayitlar.Text = "Olay kayıtları";
        IstatistigiGuncelle();
        DurumMesaji($"{adet} kayıt temizlendi.");
        if (_kaydedici.KayitAcik) txtDeneme.Focus();
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_kaydedici.Kayitlar.Count == 0)
        {
            MessageBox.Show("Kaydedilecek olay yok. Önce kaydı başlatıp birkaç tuşa basın.", "Kayıt yok",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Kayıtları metin dosyasına kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"tus-kayitlari-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            KayitDosyaServisi.TxtOlarakKaydet(_kaydedici.Kayitlar, dialog.FileName);
            _dosyayaYazilanSayi = _kaydedici.Kayitlar.Count;
            DurumMesaji($"{_kaydedici.Kayitlar.Count} kayıt dosyaya yazıldı: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Kayıt hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_kaydedici.Kayitlar.Count == _dosyayaYazilanSayi) return;

        var cevap = MessageBox.Show(
            $"{_kaydedici.Kayitlar.Count - _dosyayaYazilanSayi} kayıt henüz dosyaya kaydedilmedi. Yine de çıkılsın mı?",
            "Key Event Logger", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes) e.Cancel = true;
    }
}
