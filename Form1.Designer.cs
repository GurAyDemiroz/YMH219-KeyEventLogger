namespace YMH219_KeyEventLogger;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlGosterge = new Panel();
        lblKayitDurumu = new Label();
        btnBaslat = new Button();
        btnDurdur = new Button();
        btnTemizle = new Button();
        btnKaydet = new Button();
        grpOlaylar = new GroupBox();
        chkKeyDown = new CheckBox();
        chkKeyUp = new CheckBox();
        chkKeyPress = new CheckBox();
        lblDeneme = new Label();
        txtDeneme = new TextBox();
        grpIstatistik = new GroupBox();
        lblToplamTus = new Label();
        lblEnSik = new Label();
        lblKayitlar = new Label();
        lstKayitlar = new ListBox();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        saveFileDialog1 = new SaveFileDialog();
        pnlGosterge.SuspendLayout();
        grpOlaylar.SuspendLayout();
        grpIstatistik.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // pnlGosterge
        //
        pnlGosterge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlGosterge.BackColor = Color.Gray;
        pnlGosterge.Controls.Add(lblKayitDurumu);
        pnlGosterge.Location = new Point(12, 12);
        pnlGosterge.Name = "pnlGosterge";
        pnlGosterge.Size = new Size(836, 46);
        pnlGosterge.TabIndex = 0;
        //
        // lblKayitDurumu
        //
        lblKayitDurumu.Dock = DockStyle.Fill;
        lblKayitDurumu.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblKayitDurumu.ForeColor = Color.White;
        lblKayitDurumu.Location = new Point(0, 0);
        lblKayitDurumu.Name = "lblKayitDurumu";
        lblKayitDurumu.Size = new Size(836, 46);
        lblKayitDurumu.TabIndex = 0;
        lblKayitDurumu.Text = "KAYIT KAPALI";
        lblKayitDurumu.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnBaslat
        //
        btnBaslat.Location = new Point(12, 68);
        btnBaslat.Name = "btnBaslat";
        btnBaslat.Size = new Size(110, 34);
        btnBaslat.TabIndex = 1;
        btnBaslat.Text = "Başlat";
        btnBaslat.UseVisualStyleBackColor = true;
        btnBaslat.Click += btnBaslat_Click;
        //
        // btnDurdur
        //
        btnDurdur.Enabled = false;
        btnDurdur.Location = new Point(128, 68);
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(110, 34);
        btnDurdur.TabIndex = 2;
        btnDurdur.Text = "Durdur";
        btnDurdur.UseVisualStyleBackColor = true;
        btnDurdur.Click += btnDurdur_Click;
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(244, 68);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(110, 34);
        btnTemizle.TabIndex = 3;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(360, 68);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(150, 34);
        btnKaydet.TabIndex = 4;
        btnKaydet.Text = "TXT Olarak Kaydet";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // grpOlaylar
        //
        grpOlaylar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        grpOlaylar.Controls.Add(chkKeyDown);
        grpOlaylar.Controls.Add(chkKeyUp);
        grpOlaylar.Controls.Add(chkKeyPress);
        grpOlaylar.Location = new Point(538, 60);
        grpOlaylar.Name = "grpOlaylar";
        grpOlaylar.Size = new Size(310, 46);
        grpOlaylar.TabIndex = 5;
        grpOlaylar.TabStop = false;
        grpOlaylar.Text = "Yakalanacak olaylar";
        //
        // chkKeyDown
        //
        chkKeyDown.AutoSize = true;
        chkKeyDown.Checked = true;
        chkKeyDown.CheckState = CheckState.Checked;
        chkKeyDown.Location = new Point(12, 19);
        chkKeyDown.Name = "chkKeyDown";
        chkKeyDown.Size = new Size(75, 19);
        chkKeyDown.TabIndex = 0;
        chkKeyDown.Text = "KeyDown";
        chkKeyDown.UseVisualStyleBackColor = true;
        //
        // chkKeyUp
        //
        chkKeyUp.AutoSize = true;
        chkKeyUp.Checked = true;
        chkKeyUp.CheckState = CheckState.Checked;
        chkKeyUp.Location = new Point(110, 19);
        chkKeyUp.Name = "chkKeyUp";
        chkKeyUp.Size = new Size(59, 19);
        chkKeyUp.TabIndex = 1;
        chkKeyUp.Text = "KeyUp";
        chkKeyUp.UseVisualStyleBackColor = true;
        //
        // chkKeyPress
        //
        chkKeyPress.AutoSize = true;
        chkKeyPress.Checked = true;
        chkKeyPress.CheckState = CheckState.Checked;
        chkKeyPress.Location = new Point(196, 19);
        chkKeyPress.Name = "chkKeyPress";
        chkKeyPress.Size = new Size(70, 19);
        chkKeyPress.TabIndex = 2;
        chkKeyPress.Text = "KeyPress";
        chkKeyPress.UseVisualStyleBackColor = true;
        //
        // lblDeneme
        //
        lblDeneme.AutoSize = true;
        lblDeneme.Location = new Point(12, 114);
        lblDeneme.Name = "lblDeneme";
        lblDeneme.Size = new Size(232, 15);
        lblDeneme.TabIndex = 6;
        lblDeneme.Text = "Deneme alanı (kayıt açıkken buraya yazın):";
        //
        // txtDeneme
        //
        txtDeneme.AcceptsTab = true;
        txtDeneme.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        txtDeneme.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
        txtDeneme.Location = new Point(12, 134);
        txtDeneme.Multiline = true;
        txtDeneme.Name = "txtDeneme";
        txtDeneme.ScrollBars = ScrollBars.Vertical;
        txtDeneme.Size = new Size(300, 212);
        txtDeneme.TabIndex = 7;
        //
        // grpIstatistik
        //
        grpIstatistik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        grpIstatistik.Controls.Add(lblToplamTus);
        grpIstatistik.Controls.Add(lblEnSik);
        grpIstatistik.Location = new Point(12, 352);
        grpIstatistik.Name = "grpIstatistik";
        grpIstatistik.Size = new Size(300, 136);
        grpIstatistik.TabIndex = 11;
        grpIstatistik.TabStop = false;
        grpIstatistik.Text = "İstatistik";
        //
        // lblToplamTus
        //
        lblToplamTus.AutoSize = true;
        lblToplamTus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblToplamTus.Location = new Point(10, 20);
        lblToplamTus.Name = "lblToplamTus";
        lblToplamTus.Size = new Size(178, 15);
        lblToplamTus.TabIndex = 0;
        lblToplamTus.Text = "Toplam tuş basma (KeyDown): 0";
        //
        // lblEnSik
        //
        lblEnSik.Location = new Point(10, 40);
        lblEnSik.Name = "lblEnSik";
        lblEnSik.Size = new Size(280, 90);
        lblEnSik.TabIndex = 1;
        lblEnSik.Text = "En sık kullanılan tuşlar: -";
        //
        // lblKayitlar
        //
        lblKayitlar.AutoSize = true;
        lblKayitlar.Location = new Point(324, 114);
        lblKayitlar.Name = "lblKayitlar";
        lblKayitlar.Size = new Size(50, 15);
        lblKayitlar.TabIndex = 8;
        lblKayitlar.Text = "Kayıtlar:";
        //
        // lstKayitlar
        //
        lstKayitlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstKayitlar.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
        lstKayitlar.FormattingEnabled = true;
        lstKayitlar.HorizontalScrollbar = true;
        lstKayitlar.IntegralHeight = false;
        lstKayitlar.Location = new Point(324, 134);
        lstKayitlar.Name = "lstKayitlar";
        lstKayitlar.Size = new Size(524, 354);
        lstKayitlar.TabIndex = 9;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.Location = new Point(0, 498);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(860, 22);
        statusStrip1.TabIndex = 10;
        statusStrip1.Text = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(36, 17);
        lblDurum.Text = "Hazır";
        //
        // saveFileDialog1
        //
        saveFileDialog1.DefaultExt = "txt";
        saveFileDialog1.Filter = "Metin dosyası (*.txt)|*.txt";
        saveFileDialog1.Title = "Kayıtları TXT Olarak Kaydet";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 520);
        Controls.Add(grpIstatistik);
        Controls.Add(statusStrip1);
        Controls.Add(lstKayitlar);
        Controls.Add(lblKayitlar);
        Controls.Add(txtDeneme);
        Controls.Add(lblDeneme);
        Controls.Add(grpOlaylar);
        Controls.Add(btnKaydet);
        Controls.Add(btnTemizle);
        Controls.Add(btnDurdur);
        Controls.Add(btnBaslat);
        Controls.Add(pnlGosterge);
        KeyPreview = true;
        MinimumSize = new Size(780, 480);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Key Event Logger";
        Activated += Form1_Activated;
        Deactivate += Form1_Deactivate;
        KeyDown += Form1_KeyDown;
        KeyPress += Form1_KeyPress;
        KeyUp += Form1_KeyUp;
        pnlGosterge.ResumeLayout(false);
        grpOlaylar.ResumeLayout(false);
        grpOlaylar.PerformLayout();
        grpIstatistik.ResumeLayout(false);
        grpIstatistik.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlGosterge;
    private Label lblKayitDurumu;
    private Button btnBaslat;
    private Button btnDurdur;
    private Button btnTemizle;
    private Button btnKaydet;
    private GroupBox grpOlaylar;
    private CheckBox chkKeyDown;
    private CheckBox chkKeyUp;
    private CheckBox chkKeyPress;
    private Label lblDeneme;
    private TextBox txtDeneme;
    private GroupBox grpIstatistik;
    private Label lblToplamTus;
    private Label lblEnSik;
    private Label lblKayitlar;
    private ListBox lstKayitlar;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private SaveFileDialog saveFileDialog1;
}
