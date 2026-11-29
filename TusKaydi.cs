namespace YMH219_KeyEventLogger;

public class TusKaydi
{
    public DateTime Zaman { get; set; }
    public string OlayTuru { get; set; }
    public string Tus { get; set; }
    public string Ayrinti { get; set; }

    public TusKaydi(string olayTuru, string tus, string ayrinti)
    {
        this.Zaman = DateTime.Now;
        this.OlayTuru = olayTuru;
        this.Tus = tus;
        this.Ayrinti = ayrinti;
    }

    public override string ToString()
    {
        return Zaman.ToString("HH:mm:ss.fff") + "   " + OlayTuru.PadRight(10) + Tus.PadRight(14) + Ayrinti;
    }
}
