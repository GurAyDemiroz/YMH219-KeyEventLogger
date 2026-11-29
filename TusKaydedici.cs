namespace YMH219_KeyEventLogger;

public class TusKaydedici
{
    public List<TusKaydi> Kayitlar { get; private set; }
    public bool KayitAcik { get; private set; }
    public DateTime BaslamaZamani { get; private set; }

    public TusKaydedici()
    {
        this.Kayitlar = new List<TusKaydi>();
        this.KayitAcik = false;
    }

    public void Baslat()
    {
        KayitAcik = true;
        BaslamaZamani = DateTime.Now;
    }

    public void Durdur()
    {
        KayitAcik = false;
    }

    public TusKaydi Ekle(string olayTuru, string tus, string ayrinti)
    {
        TusKaydi kayit = new TusKaydi(olayTuru, tus, ayrinti);
        Kayitlar.Add(kayit);
        return kayit;
    }

    public void Temizle()
    {
        Kayitlar.Clear();
    }
}
