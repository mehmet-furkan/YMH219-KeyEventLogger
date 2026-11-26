namespace KeyEventLogger.Models;

/// <summary>Kaydedilen klavye olayının türü.</summary>
public enum OlayTuru
{
    KeyDown,
    KeyUp,
    KeyPress
}

/// <summary>
/// Tek bir klavye olayını temsil eder: ne zaman, hangi olay, hangi tuş.
/// Değiştirilemez (immutable) bir kayıttır; oluşturulduktan sonra alanları değişmez.
/// </summary>
public class TusKaydi
{
    public DateTime Zaman { get; }
    public OlayTuru Olay { get; }

    /// <summary>Tuşun okunabilir adı (ör. "A", "Enter", "Space", "ş").</summary>
    public string TusAdi { get; }

    /// <summary>Basılı değiştirici tuşlar (ör. "Ctrl+Shift"); yoksa boş.</summary>
    public string Degistiriciler { get; }

    public TusKaydi(DateTime zaman, OlayTuru olay, string tusAdi, string degistiriciler = "")
    {
        Zaman = zaman;
        Olay = olay;
        TusAdi = tusAdi;
        Degistiriciler = degistiriciler;
    }

    /// <summary>KeyDown/KeyUp olayından kayıt oluşturur.</summary>
    public static TusKaydi TusOlayindan(OlayTuru olay, KeyEventArgs e)
    {
        string tusAdi = TusAdiniBul(e.KeyCode);
        // Basılan tuş zaten bir değiştiriciyse (Shift'e basmak gibi) "Shift (Shift)" yazmayalım.
        bool tusKendisiDegistirici = tusAdi is "Ctrl" or "Shift" or "Alt";
        string degistiriciler = tusKendisiDegistirici ? "" : DegistiriciMetni(e.Modifiers);
        return new TusKaydi(DateTime.Now, olay, tusAdi, degistiriciler);
    }

    /// <summary>KeyPress olayından (üretilen karakterden) kayıt oluşturur.</summary>
    public static TusKaydi KarakterOlayindan(KeyPressEventArgs e)
    {
        string ad = e.KeyChar switch
        {
            ' ' => "Space",
            '\r' => "Enter",
            '\b' => "Backspace",
            '\t' => "Tab",
            '\u001b' => "Esc",
            // Ctrl+A..Ctrl+Z, 1..26 kodlu kontrol karakterlerini üretir.
            >= '\u0001' and <= '\u001a' => $"Ctrl+{(char)('A' + e.KeyChar - 1)}",
            _ when char.IsControl(e.KeyChar) => $"Kontrol karakteri (0x{(int)e.KeyChar:X2})",
            _ => e.KeyChar.ToString()
        };
        return new TusKaydi(DateTime.Now, OlayTuru.KeyPress, ad);
    }

    private static string TusAdiniBul(Keys tus) => tus switch
    {
        >= Keys.D0 and <= Keys.D9 => ((int)tus - (int)Keys.D0).ToString(),
        >= Keys.NumPad0 and <= Keys.NumPad9 => "Num" + ((int)tus - (int)Keys.NumPad0),
        Keys.Return => "Enter",
        Keys.Back => "Backspace",
        Keys.Escape => "Esc",
        Keys.ControlKey or Keys.LControlKey or Keys.RControlKey => "Ctrl",
        Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => "Shift",
        Keys.Menu or Keys.LMenu or Keys.RMenu => "Alt",
        Keys.Capital => "CapsLock",
        _ => tus.ToString()
    };

    private static string DegistiriciMetni(Keys degistiriciler)
    {
        var parcalar = new List<string>();
        if (degistiriciler.HasFlag(Keys.Control)) parcalar.Add("Ctrl");
        if (degistiriciler.HasFlag(Keys.Shift)) parcalar.Add("Shift");
        if (degistiriciler.HasFlag(Keys.Alt)) parcalar.Add("Alt");
        return string.Join("+", parcalar);
    }

    /// <summary>Ekranda ve .txt dosyasında kullanılan tek satırlık biçim.</summary>
    public override string ToString()
    {
        string ek = string.IsNullOrEmpty(Degistiriciler) ? "" : $"  ({Degistiriciler})";
        return $"[{Zaman:HH:mm:ss.fff}]  {Olay,-8}  {TusAdi}{ek}";
    }
}
