namespace YMH219_KeyEventLogger;

public partial class Form1 : Form
{
    TusKaydedici kaydedici = new TusKaydedici();
    bool pencereAktif = true;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_KeyDown(object sender, KeyEventArgs e)
    {
        if (!chkKeyDown.Checked)
        {
            return;
        }
        KayitEkle("KeyDown", e.KeyCode.ToString(), TusAyrintisi(e));
    }

    private void Form1_KeyUp(object sender, KeyEventArgs e)
    {
        if (!chkKeyUp.Checked)
        {
            return;
        }
        KayitEkle("KeyUp", e.KeyCode.ToString(), TusAyrintisi(e));
    }

    private void Form1_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!chkKeyPress.Checked)
        {
            return;
        }
        KayitEkle("KeyPress", KarakterAdi(e.KeyChar), "karakter kodu: " + (int)e.KeyChar);
    }

    string TusAyrintisi(KeyEventArgs e)
    {
        string ayrinti = "kod: " + e.KeyValue;
        if (e.Control)
        {
            ayrinti += ", Ctrl";
        }
        if (e.Alt)
        {
            ayrinti += ", Alt";
        }
        if (e.Shift)
        {
            ayrinti += ", Shift";
        }
        return ayrinti;
    }

    string KarakterAdi(char karakter)
    {
        if (karakter == ' ')
        {
            return "[Boşluk]";
        }
        if (karakter == '\r')
        {
            return "[Enter]";
        }
        if (karakter == '\b')
        {
            return "[Backspace]";
        }
        if (karakter == '\t')
        {
            return "[Tab]";
        }
        if (karakter == (char)27)
        {
            return "[Esc]";
        }
        if (char.IsControl(karakter))
        {
            return "[Kontrol]";
        }
        return karakter.ToString();
    }

    void KayitEkle(string olayTuru, string tus, string ayrinti)
    {
        if (!kaydedici.KayitAcik)
        {
            return;
        }

        TusKaydi kayit = kaydedici.Ekle(olayTuru, tus, ayrinti);
        lstKayitlar.Items.Add(kayit);
        lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        lblDurum.Text = "Toplam kayıt: " + kaydedici.Kayitlar.Count;
        IstatistigiGuncelle();
    }

    void IstatistigiGuncelle()
    {
        lblToplamTus.Text = "Toplam tuş basma (KeyDown): " + kaydedici.TusBasmaSayisi();

        List<TusSayaci> enSiklar = kaydedici.EnSikKullanilanlar(5);
        string yazi = "En sık kullanılan tuşlar:";
        if (enSiklar.Count == 0)
        {
            yazi += " -";
        }
        for (int i = 0; i < enSiklar.Count; i++)
        {
            yazi += "\n" + (i + 1) + ". " + enSiklar[i].Tus + "  (" + enSiklar[i].Adet + " kez)";
        }
        lblEnSik.Text = yazi;
    }

    void GostergeyiGuncelle()
    {
        if (kaydedici.KayitAcik && pencereAktif)
        {
            pnlGosterge.BackColor = Color.Firebrick;
            lblKayitDurumu.Text = "● KAYIT AÇIK   (başlama: " + kaydedici.BaslamaZamani.ToString("HH:mm:ss") + ")";
            Text = "Key Event Logger - KAYIT AÇIK";
        }
        else if (kaydedici.KayitAcik)
        {
            pnlGosterge.BackColor = Color.DarkOrange;
            lblKayitDurumu.Text = "KAYIT AÇIK - pencere aktif değil, tuş yakalanmıyor";
            Text = "Key Event Logger - KAYIT AÇIK (pencere aktif değil)";
        }
        else
        {
            pnlGosterge.BackColor = Color.Gray;
            lblKayitDurumu.Text = "KAYIT KAPALI";
            Text = "Key Event Logger";
        }

        btnBaslat.Enabled = !kaydedici.KayitAcik;
        btnDurdur.Enabled = kaydedici.KayitAcik;
    }

    private void Form1_Activated(object sender, EventArgs e)
    {
        pencereAktif = true;
        GostergeyiGuncelle();
    }

    private void Form1_Deactivate(object sender, EventArgs e)
    {
        pencereAktif = false;
        GostergeyiGuncelle();
    }

    private void btnBaslat_Click(object sender, EventArgs e)
    {
        kaydedici.Baslat();
        GostergeyiGuncelle();
        txtDeneme.Focus();
        lblDurum.Text = "Kayıt başlatıldı, deneme alanına yazabilirsiniz";
    }

    private void btnDurdur_Click(object sender, EventArgs e)
    {
        kaydedici.Durdur();
        GostergeyiGuncelle();
        lblDurum.Text = "Kayıt durduruldu. Toplam kayıt: " + kaydedici.Kayitlar.Count;
    }

    private void btnTemizle_Click(object sender, EventArgs e)
    {
        if (kaydedici.Kayitlar.Count == 0)
        {
            lblDurum.Text = "Temizlenecek kayıt yok";
            return;
        }

        DialogResult cevap = MessageBox.Show(kaydedici.Kayitlar.Count + " kayıt silinsin mi?", "Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.No)
        {
            return;
        }

        kaydedici.Temizle();
        lstKayitlar.Items.Clear();
        txtDeneme.Clear();
        IstatistigiGuncelle();
        lblDurum.Text = "Kayıtlar temizlendi";
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        if (kaydedici.Kayitlar.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        saveFileDialog1.FileName = "tus-kayitlari-" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".txt";
        if (saveFileDialog1.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            kaydedici.TxtOlarakKaydet(saveFileDialog1.FileName);
            lblDurum.Text = kaydedici.Kayitlar.Count + " kayıt dosyaya yazıldı: " + saveFileDialog1.FileName;
        }
        catch (Exception hata)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
