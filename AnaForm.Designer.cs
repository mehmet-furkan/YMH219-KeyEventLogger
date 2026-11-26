namespace KeyEventLogger;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlKontroller = new FlowLayoutPanel();
        btnBaslat = new Button();
        btnDurdur = new Button();
        btnTemizle = new Button();
        btnKaydet = new Button();
        lblOlaylar = new Label();
        chkKeyDown = new CheckBox();
        chkKeyUp = new CheckBox();
        chkKeyPress = new CheckBox();
        lblKayitDurumu = new Label();
        splitContainer = new SplitContainer();
        grpDeneme = new GroupBox();
        txtDeneme = new TextBox();
        grpIstatistik = new GroupBox();
        lstEnSik = new ListBox();
        lblToplam = new Label();
        grpKayitlar = new GroupBox();
        lstKayitlar = new ListBox();
        lblGuvenlik = new Label();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblOdak = new ToolStripStatusLabel();
        pnlKontroller.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        grpDeneme.SuspendLayout();
        grpIstatistik.SuspendLayout();
        grpKayitlar.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlKontroller
        //
        pnlKontroller.Controls.Add(btnBaslat);
        pnlKontroller.Controls.Add(btnDurdur);
        pnlKontroller.Controls.Add(btnTemizle);
        pnlKontroller.Controls.Add(btnKaydet);
        pnlKontroller.Controls.Add(lblOlaylar);
        pnlKontroller.Controls.Add(chkKeyDown);
        pnlKontroller.Controls.Add(chkKeyUp);
        pnlKontroller.Controls.Add(chkKeyPress);
        pnlKontroller.Dock = DockStyle.Top;
        pnlKontroller.Name = "pnlKontroller";
        pnlKontroller.Padding = new Padding(8, 8, 8, 0);
        pnlKontroller.Size = new Size(984, 48);
        pnlKontroller.TabIndex = 0;
        //
        // btnBaslat
        //
        btnBaslat.Name = "btnBaslat";
        btnBaslat.Size = new Size(100, 32);
        btnBaslat.TabIndex = 0;
        btnBaslat.Text = "▶ Başlat";
        btnBaslat.Click += btnBaslat_Click;
        //
        // btnDurdur
        //
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(100, 32);
        btnDurdur.TabIndex = 1;
        btnDurdur.Text = "■ Durdur";
        btnDurdur.Click += btnDurdur_Click;
        //
        // btnTemizle
        //
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(100, 32);
        btnTemizle.TabIndex = 2;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;
        //
        // btnKaydet
        //
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(130, 32);
        btnKaydet.TabIndex = 3;
        btnKaydet.Text = "Kaydet (.txt)...";
        btnKaydet.Click += btnKaydet_Click;
        //
        // lblOlaylar
        //
        lblOlaylar.AutoSize = true;
        lblOlaylar.Margin = new Padding(24, 10, 3, 0);
        lblOlaylar.Name = "lblOlaylar";
        lblOlaylar.Text = "Kaydedilecek olaylar:";
        //
        // chkKeyDown
        //
        chkKeyDown.AutoSize = true;
        chkKeyDown.Checked = true;
        chkKeyDown.Margin = new Padding(6, 8, 3, 0);
        chkKeyDown.Name = "chkKeyDown";
        chkKeyDown.TabIndex = 4;
        chkKeyDown.Text = "KeyDown";
        chkKeyDown.CheckedChanged += OlayFiltresi_CheckedChanged;
        //
        // chkKeyUp
        //
        chkKeyUp.AutoSize = true;
        chkKeyUp.Margin = new Padding(6, 8, 3, 0);
        chkKeyUp.Name = "chkKeyUp";
        chkKeyUp.TabIndex = 5;
        chkKeyUp.Text = "KeyUp";
        chkKeyUp.CheckedChanged += OlayFiltresi_CheckedChanged;
        //
        // chkKeyPress
        //
        chkKeyPress.AutoSize = true;
        chkKeyPress.Margin = new Padding(6, 8, 3, 0);
        chkKeyPress.Name = "chkKeyPress";
        chkKeyPress.TabIndex = 6;
        chkKeyPress.Text = "KeyPress";
        chkKeyPress.CheckedChanged += OlayFiltresi_CheckedChanged;
        //
        // lblKayitDurumu
        //
        lblKayitDurumu.Dock = DockStyle.Top;
        lblKayitDurumu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblKayitDurumu.ForeColor = Color.White;
        lblKayitDurumu.Name = "lblKayitDurumu";
        lblKayitDurumu.Padding = new Padding(12, 0, 0, 0);
        lblKayitDurumu.Size = new Size(984, 36);
        lblKayitDurumu.Text = "■  KAYIT KAPALI";
        lblKayitDurumu.TextAlign = ContentAlignment.MiddleLeft;
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Name = "splitContainer";
        splitContainer.Size = new Size(984, 455);
        splitContainer.SplitterDistance = 380;
        splitContainer.TabIndex = 1;
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(grpDeneme);
        splitContainer.Panel1.Controls.Add(grpIstatistik);
        splitContainer.Panel1.Padding = new Padding(8);
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(grpKayitlar);
        splitContainer.Panel2.Padding = new Padding(8);
        //
        // grpDeneme
        //
        grpDeneme.Controls.Add(txtDeneme);
        grpDeneme.Dock = DockStyle.Fill;
        grpDeneme.Name = "grpDeneme";
        grpDeneme.Padding = new Padding(8);
        grpDeneme.Text = "Deneme alanı — kayıt açıkken buraya yazın";
        //
        // txtDeneme
        //
        txtDeneme.AcceptsReturn = true;
        txtDeneme.AcceptsTab = true;
        txtDeneme.Dock = DockStyle.Fill;
        txtDeneme.Font = new Font("Segoe UI", 11F);
        txtDeneme.Multiline = true;
        txtDeneme.Name = "txtDeneme";
        txtDeneme.ScrollBars = ScrollBars.Vertical;
        txtDeneme.TabIndex = 7;
        //
        // grpIstatistik
        //
        grpIstatistik.Controls.Add(lstEnSik);
        grpIstatistik.Controls.Add(lblToplam);
        grpIstatistik.Dock = DockStyle.Bottom;
        grpIstatistik.Name = "grpIstatistik";
        grpIstatistik.Padding = new Padding(8);
        grpIstatistik.Size = new Size(364, 170);
        grpIstatistik.Text = "İstatistik (KeyDown)";
        //
        // lblToplam
        //
        lblToplam.Dock = DockStyle.Top;
        lblToplam.Name = "lblToplam";
        lblToplam.Size = new Size(348, 24);
        lblToplam.Text = "Toplam tuş: 0";
        //
        // lstEnSik
        //
        lstEnSik.Dock = DockStyle.Fill;
        lstEnSik.Font = new Font("Consolas", 10F);
        lstEnSik.IntegralHeight = false;
        lstEnSik.Name = "lstEnSik";
        lstEnSik.SelectionMode = SelectionMode.None;
        lstEnSik.TabStop = false;
        //
        // grpKayitlar
        //
        grpKayitlar.Controls.Add(lstKayitlar);
        grpKayitlar.Dock = DockStyle.Fill;
        grpKayitlar.Name = "grpKayitlar";
        grpKayitlar.Padding = new Padding(8);
        grpKayitlar.Text = "Olay kayıtları";
        //
        // lstKayitlar
        //
        lstKayitlar.Dock = DockStyle.Fill;
        lstKayitlar.Font = new Font("Consolas", 10F);
        lstKayitlar.HorizontalScrollbar = true;
        lstKayitlar.IntegralHeight = false;
        lstKayitlar.Name = "lstKayitlar";
        lstKayitlar.TabStop = false;
        //
        // lblGuvenlik
        //
        lblGuvenlik.Dock = DockStyle.Bottom;
        lblGuvenlik.ForeColor = SystemColors.GrayText;
        lblGuvenlik.Name = "lblGuvenlik";
        lblGuvenlik.Padding = new Padding(12, 0, 0, 0);
        lblGuvenlik.Size = new Size(984, 24);
        lblGuvenlik.Text = "Eğitsel uygulama: tuşlar yalnızca bu pencere aktifken yakalanır. Arka planda çalışmaz, başka uygulamaları dinlemez, ağ üzerinden veri göndermez.";
        lblGuvenlik.TextAlign = ContentAlignment.MiddleLeft;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, lblOdak });
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(984, 22);
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblOdak
        //
        lblOdak.Name = "lblOdak";
        lblOdak.Text = "Pencere odakta";
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 611);
        Controls.Add(splitContainer);
        Controls.Add(lblKayitDurumu);
        Controls.Add(pnlKontroller);
        Controls.Add(lblGuvenlik);
        Controls.Add(statusStrip);
        KeyPreview = true;
        MinimumSize = new Size(820, 420);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Key Event Logger (Eğitsel)";
        Activated += AnaForm_Activated;
        Deactivate += AnaForm_Deactivate;
        FormClosing += AnaForm_FormClosing;
        Load += AnaForm_Load;
        KeyDown += AnaForm_KeyDown;
        KeyPress += AnaForm_KeyPress;
        KeyUp += AnaForm_KeyUp;
        pnlKontroller.ResumeLayout(false);
        pnlKontroller.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        grpDeneme.ResumeLayout(false);
        grpDeneme.PerformLayout();
        grpIstatistik.ResumeLayout(false);
        grpKayitlar.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private FlowLayoutPanel pnlKontroller;
    private Button btnBaslat;
    private Button btnDurdur;
    private Button btnTemizle;
    private Button btnKaydet;
    private Label lblOlaylar;
    private CheckBox chkKeyDown;
    private CheckBox chkKeyUp;
    private CheckBox chkKeyPress;
    private Label lblKayitDurumu;
    private SplitContainer splitContainer;
    private GroupBox grpDeneme;
    private TextBox txtDeneme;
    private GroupBox grpIstatistik;
    private ListBox lstEnSik;
    private Label lblToplam;
    private GroupBox grpKayitlar;
    private ListBox lstKayitlar;
    private Label lblGuvenlik;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblOdak;
}
