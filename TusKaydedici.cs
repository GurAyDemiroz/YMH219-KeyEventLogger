namespace YMH219_KeyEventLogger;

public class TusKaydedici
{
    public List<TusKaydi> Kayitlar { get; private set; }

    public TusKaydedici()
    {
        this.Kayitlar = new List<TusKaydi>();
    }

    public TusKaydi Ekle(string olayTuru, string tus, string ayrinti)
    {
        TusKaydi kayit = new TusKaydi(olayTuru, tus, ayrinti);
        Kayitlar.Add(kayit);
        return kayit;
    }
}
