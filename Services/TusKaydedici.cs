using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Klavye olaylarının kaydını tutar. Kayıt yalnızca Baslat() çağrıldıktan sonra
/// ve Durdur() çağrılana kadar yapılır. Hangi olay türlerinin kaydedileceği seçilebilir.
/// Bu sınıf Windows Forms'tan bağımsızdır: olayları dışarıdan alır, kendisi klavyeyi dinlemez.
/// </summary>
public class TusKaydedici
{
    private readonly List<TusKaydi> _kayitlar = new();
    private readonly HashSet<OlayTuru> _izlenenOlaylar = new() { OlayTuru.KeyDown };

    public bool KayitAcik { get; private set; }
    public DateTime? BaslamaZamani { get; private set; }
    public IReadOnlyList<TusKaydi> Kayitlar => _kayitlar;

    /// <summary>Yeni kayıt eklendiğinde arayüzün güncellenmesi için tetiklenir.</summary>
    public event EventHandler<TusKaydi>? KayitEklendi;

    /// <summary>Kayıt açılıp kapandığında tetiklenir.</summary>
    public event EventHandler? DurumDegisti;

    public void Baslat()
    {
        if (KayitAcik) return;
        KayitAcik = true;
        BaslamaZamani = DateTime.Now;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    public void Durdur()
    {
        if (!KayitAcik) return;
        KayitAcik = false;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    public void Temizle()
    {
        _kayitlar.Clear();
    }

    public void OlayIzlensin(OlayTuru tur, bool izlensin)
    {
        if (izlensin) _izlenenOlaylar.Add(tur);
        else _izlenenOlaylar.Remove(tur);
    }

    public bool Izleniyor(OlayTuru tur) => _izlenenOlaylar.Contains(tur);

    /// <summary>Basılan tuş sayısı (her basış bir KeyDown olayıdır).</summary>
    public int ToplamTusSayisi => _kayitlar.Count(k => k.Olay == OlayTuru.KeyDown);

    /// <summary>KeyDown kayıtlarına göre en sık basılan tuşlar, çoktan aza.</summary>
    public List<(string Tus, int Adet)> EnSikTuslar(int adet)
    {
        return _kayitlar
            .Where(k => k.Olay == OlayTuru.KeyDown)
            .GroupBy(k => k.TusAdi)
            .Select(g => (Tus: g.Key, Adet: g.Count()))
            .OrderByDescending(x => x.Adet)
            .ThenBy(x => x.Tus)
            .Take(adet)
            .ToList();
    }

    /// <summary>
    /// Kayıt açıksa ve olay türü izleniyorsa kaydı ekler.
    /// Eklendiyse true döner.
    /// </summary>
    public bool Ekle(TusKaydi kayit)
    {
        if (!KayitAcik || !_izlenenOlaylar.Contains(kayit.Olay))
            return false;

        _kayitlar.Add(kayit);
        KayitEklendi?.Invoke(this, kayit);
        return true;
    }
}
