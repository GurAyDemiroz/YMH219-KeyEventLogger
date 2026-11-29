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

    public int TusBasmaSayisi()
    {
        int sayi = 0;
        foreach (TusKaydi kayit in Kayitlar)
        {
            if (kayit.OlayTuru == "KeyDown")
            {
                sayi++;
            }
        }
        return sayi;
    }

    public List<TusSayaci> EnSikKullanilanlar(int kacTane)
    {
        List<TusSayaci> sayaclar = new List<TusSayaci>();
        foreach (TusKaydi kayit in Kayitlar)
        {
            if (kayit.OlayTuru != "KeyDown")
            {
                continue;
            }

            int sira = -1;
            for (int i = 0; i < sayaclar.Count; i++)
            {
                if (sayaclar[i].Tus == kayit.Tus)
                {
                    sira = i;
                    break;
                }
            }

            if (sira == -1)
            {
                sayaclar.Add(new TusSayaci(kayit.Tus));
            }
            else
            {
                sayaclar[sira].Adet++;
            }
        }

        for (int i = 0; i < sayaclar.Count - 1; i++)
        {
            for (int j = 0; j < sayaclar.Count - 1 - i; j++)
            {
                if (sayaclar[j].Adet < sayaclar[j + 1].Adet)
                {
                    TusSayaci gecici = sayaclar[j];
                    sayaclar[j] = sayaclar[j + 1];
                    sayaclar[j + 1] = gecici;
                }
            }
        }

        if (sayaclar.Count > kacTane)
        {
            sayaclar.RemoveRange(kacTane, sayaclar.Count - kacTane);
        }
        return sayaclar;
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
