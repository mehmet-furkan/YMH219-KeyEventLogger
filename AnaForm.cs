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

    private void DurumMesaji(string mesaj)
    {
        lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
    }

    // ---------- Temizle / Kaydet (sonraki adımda) ----------

    private void btnTemizle_Click(object? sender, EventArgs e) { }
    private void btnKaydet_Click(object? sender, EventArgs e) { }
    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e) { }
}
