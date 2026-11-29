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

    public void TxtOlarakKaydet(string yol)
    {
        using (StreamWriter yazici = new StreamWriter(yol))
        {
            yazici.WriteLine("Key Event Logger - Tuş Kayıtları");
            yazici.WriteLine("Kaydedilme zamanı: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
            yazici.WriteLine("Toplam kayıt: " + Kayitlar.Count);
            yazici.WriteLine();
            yazici.WriteLine("Saat           Olay      Tuş           Ayrıntı");
            yazici.WriteLine("-------------------------------------------------------------");

            foreach (TusKaydi kayit in Kayitlar)
            {
                yazici.WriteLine(kayit.ToString());
            }
        }
    }
}
