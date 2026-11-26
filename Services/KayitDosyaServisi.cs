using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>Kayıtları kullanıcının seçtiği yerel bir .txt dosyasına yazar.</summary>
public static class KayitDosyaServisi
{
    public static void TxtOlarakKaydet(IReadOnlyList<TusKaydi> kayitlar, string dosyaYolu)
    {
        // using bloğu bittiğinde StreamWriter kapatılır ve tampon dosyaya boşaltılır.
        using var yazici = new StreamWriter(dosyaYolu, append: false, Encoding.UTF8);

        yazici.WriteLine("Key Event Logger — Olay Kayıtları");
        yazici.WriteLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        yazici.WriteLine($"Toplam olay: {kayitlar.Count}");
        yazici.WriteLine(new string('-', 50));

        foreach (var kayit in kayitlar)
            yazici.WriteLine(kayit.ToString());
    }
}
