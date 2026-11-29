namespace YMH219_KeyEventLogger;

public partial class Form1 : Form
{
    TusKaydedici kaydedici = new TusKaydedici();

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
        TusKaydi kayit = kaydedici.Ekle(olayTuru, tus, ayrinti);
        lstKayitlar.Items.Add(kayit);
        lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        lblDurum.Text = "Toplam kayıt: " + kaydedici.Kayitlar.Count;
    }
}
