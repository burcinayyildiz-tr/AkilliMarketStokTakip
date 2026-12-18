using System.Drawing.Drawing2D;
using AkilliStokTakip.Models;
using AkilliStokTakip.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace AkilliStokTakip.Forms;

public class AnaForm : XtraForm
{
    private readonly StokServisi _stokServisi = new();
    private readonly StokYapayZekaServisi _yapayZekaServisi = new();

    private List<Sube> _subeler = [];
    private List<Kategori> _kategoriler = [];
    private List<Tedarikci> _tedarikciler = [];
    private List<Urun> _urunler = [];
    private List<StokOzetSatiri> _mevcutStoklar = [];
    private int? _seciliUrunId;

    // Turk Cini & Selcuklu Renk Paleti
    private static readonly Color RenkKobalt = Color.FromArgb(16, 42, 84);
    private static readonly Color RenkTurkuaz = Color.FromArgb(14, 116, 144);
    private static readonly Color RenkMercan = Color.FromArgb(200, 62, 55);
    private static readonly Color RenkZumrut = Color.FromArgb(21, 122, 92);
    private static readonly Color RenkYaldiz = Color.FromArgb(197, 155, 39);
    private static readonly Color RenkCiniKrem = Color.FromArgb(247, 243, 234);
    private static readonly Color RenkKartBeyaz = Color.FromArgb(253, 252, 249);

    // KPI Kart Degerleri
    private LabelControl _lblKpiSubeSayisi = null!;
    private LabelControl _lblKpiUrunSayisi = null!;
    private LabelControl _lblKpiToplamStok = null!;
    private LabelControl _lblKpiKritikStok = null!;

    // Ust filtre cubugu
    private ComboBoxEdit _cmbSubeFiltre = null!;
    private CheckEdit _chkSadeceKritik = null!;
    private SimpleButton _btnYenile = null!;

    // Sekme yapisi
    private XtraTabControl _tabControl = null!;

    // Sekme 1: Stok & Hareketler
    private GridControl _gridStoklar = null!;
    private GridView _viewStoklar = null!;
    private GridControl _gridHareketler = null!;
    private GridView _viewHareketler = null!;
    private ComboBoxEdit _cmbHareketSube = null!;
    private ComboBoxEdit _cmbHareketUrun = null!;
    private ComboBoxEdit _cmbHareketTipi = null!;
    private SpinEdit _spnHareketMiktar = null!;
    private SpinEdit _spnHareketKilo = null!;
    private SpinEdit _spnHareketMaliyet = null!;
    private TextEdit _txtHareketAciklama = null!;
    private SimpleButton _btnHareketKaydet = null!;

    // Sekme 2: Urun CRUD
    private GridControl _gridUrunler = null!;
    private GridView _viewUrunler = null!;
    private TextEdit _txtBarkod = null!;
    private TextEdit _txtUrunAdi = null!;
    private ComboBoxEdit _cmbKategori = null!;
    private ComboBoxEdit _cmbTedarikci = null!;
    private SpinEdit _spnBirimFiyat = null!;
    private SpinEdit _spnUrunKilo = null!;
    private SpinEdit _spnKritikEsik = null!;
    private SimpleButton _btnUrunEkle = null!;
    private SimpleButton _btnUrunGuncelle = null!;
    private SimpleButton _btnUrunSil = null!;
    private SimpleButton _btnFormTemizle = null!;

    // Sekme 3: Yapay Zeka Asistani
    private TextEdit _txtYapayZekaSoru = null!;
    private SimpleButton _btnYapayZekaAnaliz = null!;
    private MemoEdit _memoYapayZekaCikti = null!;

    public AnaForm()
    {
        ArayuzuOlustur();
        Load += AnaForm_Load;
    }

    private void ArayuzuOlustur()
    {
        Text = "Akıllı Market / Elazığ Zinciri Stok Yönetim Sistemi";
        Size = new Size(1360, 870);
        MinimumSize = new Size(1150, 740);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = RenkCiniKrem;

        // 1. Ust Banner (Kobalt + Selcuklu Yildizi + Yaldiz Serit)
        var pnlBanner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 74,
            BackColor = RenkKobalt,
            Padding = new Padding(18, 10, 18, 10)
        };
        pnlBanner.Paint += BannerMotifleriniCiz;

        var lblBaslik = new LabelControl
        {
            Text = "AKILLI MARKET ZİNCİRİ — ELAZIĞ ŞUBE & STOK YÖNETİM PANELİ",
            Location = new Point(22, 12),
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        lblBaslik.Appearance.Font = new Font("Georgia", 13.5f, FontStyle.Bold);
        lblBaslik.Appearance.ForeColor = RenkKartBeyaz;

        var lblAltBaslik = new LabelControl
        {
            Text = "5 İlçe Şubesi • 9 Reyon Kategorisi • Manav/Tartılı Ürün Kilo Desteği • Yapay Zeka Sipariş Asistanı",
            Location = new Point(23, 39),
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        lblAltBaslik.Appearance.Font = new Font("Segoe UI", 8.8f, FontStyle.Regular);
        lblAltBaslik.Appearance.ForeColor = Color.FromArgb(245, 224, 155);

        pnlBanner.Controls.AddRange([lblBaslik, lblAltBaslik]);

        // 2. KPI Kartlari (Cini Motifli Rozetler)
        var pnlKpi = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = RenkCiniKrem,
            Padding = new Padding(14, 10, 14, 6)
        };

        var tblKpi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = RenkCiniKrem
        };
        for (int i = 0; i < 4; i++)
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        tblKpi.Controls.Add(KpiKartiOlustur("ELAZIĞ ŞUBELERİ", "0", RenkTurkuaz, MotifTuru.Yildiz, out _lblKpiSubeSayisi), 0, 0);
        tblKpi.Controls.Add(KpiKartiOlustur("KAYITLI ÜRÜN", "0", RenkZumrut, MotifTuru.Lale, out _lblKpiUrunSayisi), 1, 0);
        tblKpi.Controls.Add(KpiKartiOlustur("TOPLAM STOK", "0", RenkKobalt, MotifTuru.Rumi, out _lblKpiToplamStok), 2, 0);
        tblKpi.Controls.Add(KpiKartiOlustur("KRİTİK STOK", "0", RenkMercan, MotifTuru.Karanfil, out _lblKpiKritikStok), 3, 0);
        pnlKpi.Controls.Add(tblKpi);

        // 3. Filtre Cubugu
        var pnlFiltre = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = RenkKartBeyaz,
            Padding = new Padding(14, 10, 14, 10)
        };
        pnlFiltre.Paint += (_, e) =>
        {
            using var kalem = new Pen(RenkYaldiz, 1.5f);
            e.Graphics.DrawLine(kalem, 0, pnlFiltre.Height - 1, pnlFiltre.Width, pnlFiltre.Height - 1);
        };

        var lblSube = new LabelControl { Text = "Şube Filtresi:", Location = new Point(20, 19) };
        lblSube.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblSube.Appearance.ForeColor = RenkKobalt;

        _cmbSubeFiltre = new ComboBoxEdit
        {
            Location = new Point(112, 14),
            Size = new Size(275, 28),
            Properties = { TextEditStyle = TextEditStyles.DisableTextEditor }
        };

        _chkSadeceKritik = new CheckEdit
        {
            Text = "Yalnızca Kritik Stoktakiler",
            Location = new Point(405, 16),
            Size = new Size(220, 24)
        };
        _chkSadeceKritik.Properties.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _chkSadeceKritik.Properties.Appearance.ForeColor = RenkMercan;

        _btnYenile = ButonStille(new SimpleButton
        {
            Text = "Verileri Yenile",
            Location = new Point(640, 12),
            Size = new Size(145, 30)
        }, RenkTurkuaz);
        _btnYenile.Click += async (_, _) => await VerileriYukleAsync();

        _cmbSubeFiltre.SelectedIndexChanged += async (_, _) => await StokVeHareketleriYenileAsync();
        _chkSadeceKritik.CheckedChanged += async (_, _) => await StokVeHareketleriYenileAsync();

        pnlFiltre.Controls.AddRange([lblSube, _cmbSubeFiltre, _chkSadeceKritik, _btnYenile]);

        // 4. Ana Sekme Alani
        var pnlIcerik = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 10, 14, 14),
            BackColor = RenkCiniKrem
        };

        _tabControl = new XtraTabControl { Dock = DockStyle.Fill };
        _tabControl.AppearancePage.Header.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        _tabControl.AppearancePage.Header.ForeColor = RenkKobalt;
        _tabControl.AppearancePage.HeaderActive.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        _tabControl.AppearancePage.HeaderActive.ForeColor = RenkMercan;

        var tabStok = new XtraTabPage { Text = "   Stok Durumu & Hareketler   " };
        SekmeStokVeHareketleriKur(tabStok);

        var tabUrun = new XtraTabPage { Text = "   Ürün & Kategori Yönetimi   " };
        SekmeUrunYonetimiKur(tabUrun);

        var tabAi = new XtraTabPage { Text = "   Yapay Zeka Asistanı   " };
        SekmeYapayZekaKur(tabAi);

        _tabControl.TabPages.AddRange([tabStok, tabUrun, tabAi]);
        pnlIcerik.Controls.Add(_tabControl);

        Controls.Add(pnlIcerik);
        Controls.Add(pnlFiltre);
        Controls.Add(pnlKpi);
        Controls.Add(pnlBanner);
    }

    private enum MotifTuru { Yildiz, Lale, Rumi, Karanfil }

    private static void BannerMotifleriniCiz(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel pnl) return;
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Alt sade yaldiz serit
        int seritYukseklik = 5;
        using (var seritBrush = new SolidBrush(RenkYaldiz))
            g.FillRectangle(seritBrush, 0, pnl.Height - seritYukseklik, pnl.Width, seritYukseklik);

        // Sag tarafta 8 koseli Selcuklu Yildizi
        float cx = pnl.Width - 52f;
        float cy = (pnl.Height - seritYukseklik) / 2f;
        CizSelcukluYildizi(g, cx, cy, 24f, Color.FromArgb(235, 198, 92), RenkTurkuaz);
    }

    private static void CizSelcukluYildizi(Graphics g, float cx, float cy, float r, Color dolgu, Color kenar)
    {
        using var kare1 = new GraphicsPath();
        using var kare2 = new GraphicsPath();
        RectangleF rect = new(cx - r, cy - r, r * 2, r * 2);
        kare1.AddRectangle(rect);

        using var matris = new Matrix();
        matris.RotateAt(45f, new PointF(cx, cy));
        kare2.AddRectangle(rect);
        kare2.Transform(matris);

        using var dolguBrush = new SolidBrush(dolgu);
        using var kenarPen = new Pen(kenar, 1.6f);
        g.FillPath(dolguBrush, kare1);
        g.FillPath(dolguBrush, kare2);
        g.DrawPath(kenarPen, kare1);
        g.DrawPath(kenarPen, kare2);

        using var icBrush = new SolidBrush(RenkKobalt);
        g.FillEllipse(icBrush, cx - 5, cy - 5, 10, 10);
    }

    private static Panel KpiKartiOlustur(string baslik, string ilkDeger, Color vurguRengi, MotifTuru motif, out LabelControl degerLabel)
    {
        var kart = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(5, 0, 5, 0),
            BackColor = RenkKartBeyaz
        };

        var ustSerit = new Panel
        {
            Dock = DockStyle.Top,
            Height = 5,
            BackColor = vurguRengi
        };

        var pnlMotif = new Panel
        {
            Location = new Point(14, 15),
            Size = new Size(44, 52),
            BackColor = Color.Transparent
        };
        pnlMotif.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            switch (motif)
            {
                case MotifTuru.Yildiz:
                    CizSelcukluYildizi(g, 22, 26, 13, Color.FromArgb(207, 250, 254), vurguRengi);
                    break;
                case MotifTuru.Lale:
                    using (var firca = new SolidBrush(vurguRengi))
                    {
                        var lale = new GraphicsPath();
                        lale.AddBezier(22, 44, 8, 30, 12, 14, 22, 8);
                        lale.AddBezier(22, 8, 32, 14, 36, 30, 22, 44);
                        g.FillPath(firca, lale);
                    }
                    break;
                case MotifTuru.Rumi:
                    using (var kalem = new Pen(vurguRengi, 2.2f))
                    {
                        g.DrawEllipse(kalem, 8, 12, 28, 28);
                        g.DrawArc(kalem, 14, 18, 16, 16, 0, 270);
                    }
                    break;
                case MotifTuru.Karanfil:
                    using (var firca = new SolidBrush(vurguRengi))
                    {
                        g.FillEllipse(firca, 10, 12, 12, 12);
                        g.FillEllipse(firca, 22, 12, 12, 12);
                        g.FillEllipse(firca, 16, 20, 12, 12);
                    }
                    break;
            }
        };

        var lblBaslik = new LabelControl
        {
            Text = baslik,
            Location = new Point(66, 15),
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
        lblBaslik.Appearance.ForeColor = RenkKobalt;

        degerLabel = new LabelControl
        {
            Text = ilkDeger,
            Location = new Point(66, 35),
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        degerLabel.Appearance.Font = new Font("Georgia", 16.5f, FontStyle.Bold);
        degerLabel.Appearance.ForeColor = vurguRengi;

        kart.Paint += (_, e) =>
        {
            using var p = new Pen(Color.FromArgb(215, 202, 166), 1.2f);
            e.Graphics.DrawRectangle(p, 0, 0, kart.Width - 1, kart.Height - 1);
        };

        kart.Controls.AddRange([degerLabel, lblBaslik, pnlMotif, ustSerit]);
        return kart;
    }

    private static SimpleButton ButonStille(SimpleButton btn, Color arkaPlan)
    {
        btn.LookAndFeel.UseDefaultLookAndFeel = false;
        btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        btn.Appearance.BackColor = arkaPlan;
        btn.Appearance.ForeColor = RenkKartBeyaz;
        btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btn.Appearance.Options.UseBackColor = true;
        btn.Appearance.Options.UseForeColor = true;
        btn.Appearance.Options.UseFont = true;
        return btn;
    }

    private static void GridStille(GridView view)
    {
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsBehavior.Editable = false;
        view.RowHeight = 30;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        view.Appearance.HeaderPanel.BackColor = RenkKobalt;
        view.Appearance.HeaderPanel.ForeColor = RenkKartBeyaz;
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.EvenRow.BackColor = Color.FromArgb(245, 241, 232);
        view.Appearance.Row.BackColor = RenkKartBeyaz;
        view.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
    }

    private void SekmeStokVeHareketleriKur(XtraTabPage page)
    {
        var splitAna = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = false,
            SplitterPosition = 320
        };

        _gridStoklar = new GridControl { Dock = DockStyle.Fill };
        _viewStoklar = new GridView(_gridStoklar);
        _gridStoklar.MainView = _viewStoklar;
        GridStille(_viewStoklar);

        _viewStoklar.RowStyle += (_, e) =>
        {
            if (e.RowHandle < 0) return;
            object? durum = _viewStoklar.GetRowCellValue(e.RowHandle, "StokDurumu");
            if (durum?.ToString() == "KRİTİK")
            {
                e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                e.Appearance.ForeColor = RenkMercan;
                e.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                e.HighPriority = true;
            }
        };
        splitAna.Panel1.Controls.Add(_gridStoklar);

        var splitAlt = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 450
        };

        var grpHareket = new GroupControl
        {
            Text = "Yeni Stok Hareketi",
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            BackColor = RenkKartBeyaz
        };
        grpHareket.AppearanceCaption.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        grpHareket.AppearanceCaption.ForeColor = RenkKobalt;

        int y = 36;
        grpHareket.Controls.Add(new LabelControl { Text = "Şube:", Location = new Point(16, y + 4) });
        _cmbHareketSube = new ComboBoxEdit
        {
            Location = new Point(116, y),
            Size = new Size(305, 28),
            Properties = { TextEditStyle = TextEditStyles.DisableTextEditor }
        };
        grpHareket.Controls.Add(_cmbHareketSube);

        y += 38;
        grpHareket.Controls.Add(new LabelControl { Text = "Ürün:", Location = new Point(16, y + 4) });
        _cmbHareketUrun = new ComboBoxEdit
        {
            Location = new Point(116, y),
            Size = new Size(305, 28),
            Properties = { TextEditStyle = TextEditStyles.DisableTextEditor }
        };
        _cmbHareketUrun.SelectedIndexChanged += (_, _) => HareketKiloAlaniniGuncelle();
        grpHareket.Controls.Add(_cmbHareketUrun);

        y += 38;
        grpHareket.Controls.Add(new LabelControl { Text = "Hareket Tipi:", Location = new Point(16, y + 4) });
        _cmbHareketTipi = new ComboBoxEdit
        {
            Location = new Point(116, y),
            Size = new Size(305, 28),
            Properties = { TextEditStyle = TextEditStyles.DisableTextEditor }
        };
        _cmbHareketTipi.Properties.Items.AddRange(["Giris", "Satis", "Iade", "Fire"]);
        _cmbHareketTipi.SelectedIndex = 0;
        grpHareket.Controls.Add(_cmbHareketTipi);

        y += 38;
        grpHareket.Controls.Add(new LabelControl { Text = "Adet / Miktar:", Location = new Point(16, y + 4) });
        _spnHareketMiktar = new SpinEdit { Location = new Point(116, y), Size = new Size(125, 28) };
        _spnHareketMiktar.Properties.MinValue = 1;
        _spnHareketMiktar.Properties.MaxValue = 100000;
        _spnHareketMiktar.Properties.IsFloatValue = false;
        _spnHareketMiktar.Value = 1;
        grpHareket.Controls.Add(_spnHareketMiktar);

        grpHareket.Controls.Add(new LabelControl { Text = "Kilo (kg):", Location = new Point(252, y + 4) });
        _spnHareketKilo = new SpinEdit { Location = new Point(314, y), Size = new Size(107, 28) };
        _spnHareketKilo.Properties.MinValue = 0;
        _spnHareketKilo.Properties.MaxValue = 10000;
        _spnHareketKilo.Properties.Increment = 0.25m;
        _spnHareketKilo.Value = 0m;
        _spnHareketKilo.Enabled = false;
        grpHareket.Controls.Add(_spnHareketKilo);

        y += 38;
        grpHareket.Controls.Add(new LabelControl { Text = "Birim Maliyet:", Location = new Point(16, y + 4) });
        _spnHareketMaliyet = new SpinEdit { Location = new Point(116, y), Size = new Size(305, 28) };
        _spnHareketMaliyet.Properties.MinValue = 0;
        _spnHareketMaliyet.Properties.MaxValue = 1000000;
        _spnHareketMaliyet.Properties.Increment = 0.5m;
        _spnHareketMaliyet.Value = 10m;
        grpHareket.Controls.Add(_spnHareketMaliyet);

        y += 38;
        grpHareket.Controls.Add(new LabelControl { Text = "Açıklama:", Location = new Point(16, y + 4) });
        _txtHareketAciklama = new TextEdit { Location = new Point(116, y), Size = new Size(305, 28) };
        grpHareket.Controls.Add(_txtHareketAciklama);

        y += 42;
        _btnHareketKaydet = ButonStille(new SimpleButton
        {
            Text = "Hareketi Kaydet ve Stoğu Güncelle",
            Location = new Point(116, y),
            Size = new Size(305, 36)
        }, RenkZumrut);
        _btnHareketKaydet.Click += BtnHareketKaydet_Click;
        grpHareket.Controls.Add(_btnHareketKaydet);

        splitAlt.Panel1.Controls.Add(grpHareket);

        _gridHareketler = new GridControl { Dock = DockStyle.Fill };
        _viewHareketler = new GridView(_gridHareketler);
        _gridHareketler.MainView = _viewHareketler;
        GridStille(_viewHareketler);
        _viewHareketler.RowStyle += (_, e) =>
        {
            if (e.RowHandle < 0) return;
            string? tip = _viewHareketler.GetRowCellValue(e.RowHandle, "HareketTipi")?.ToString();
            if (tip is "Satis" or "Fire")
            {
                e.Appearance.ForeColor = RenkMercan;
                e.HighPriority = true;
            }
            else if (tip is "Giris" or "Iade")
            {
                e.Appearance.ForeColor = RenkZumrut;
                e.HighPriority = true;
            }
        };
        splitAlt.Panel2.Controls.Add(_gridHareketler);

        splitAna.Panel2.Controls.Add(splitAlt);
        page.Controls.Add(splitAna);
    }

    private void SekmeUrunYonetimiKur(XtraTabPage page)
    {
        var splitUrun = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 455
        };

        var grpForm = new GroupControl
        {
            Text = "Ürün Kartı & Kategori / Tedarikçi Seçimi",
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            BackColor = RenkKartBeyaz
        };
        grpForm.AppearanceCaption.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        grpForm.AppearanceCaption.ForeColor = RenkKobalt;

        int y = 36;
        grpForm.Controls.Add(new LabelControl { Text = "Barkod:", Location = new Point(16, y + 4) });
        _txtBarkod = new TextEdit { Location = new Point(125, y), Size = new Size(295, 28) };
        grpForm.Controls.Add(_txtBarkod);

        y += 38;
        grpForm.Controls.Add(new LabelControl { Text = "Ürün Adı:", Location = new Point(16, y + 4) });
        _txtUrunAdi = new TextEdit { Location = new Point(125, y), Size = new Size(295, 28) };
        grpForm.Controls.Add(_txtUrunAdi);

        y += 38;
        grpForm.Controls.Add(new LabelControl { Text = "Kategori:", Location = new Point(16, y + 4) });
        _cmbKategori = new ComboBoxEdit
        {
            Location = new Point(125, y),
            Size = new Size(295, 28),
            Properties = { TextEditStyle = TextEditStyles.DisableTextEditor }
        };
        _cmbKategori.SelectedIndexChanged += (_, _) => UrunKategoriKuraliniUygula();
        grpForm.Controls.Add(_cmbKategori);

        y += 38;
        grpForm.Controls.Add(new LabelControl { Text = "Tedarikçi:", Location = new Point(16, y + 4) });
        _cmbTedarikci = new ComboBoxEdit
        {
            Location = new Point(125, y),
            Size = new Size(295, 28),
            Properties = { TextEditStyle = TextEditStyles.DisableTextEditor }
        };
        grpForm.Controls.Add(_cmbTedarikci);

        y += 38;
        grpForm.Controls.Add(new LabelControl { Text = "Birim Fiyat:", Location = new Point(16, y + 4) });
        _spnBirimFiyat = new SpinEdit { Location = new Point(125, y), Size = new Size(135, 28) };
        _spnBirimFiyat.Properties.MinValue = 0;
        _spnBirimFiyat.Properties.MaxValue = 1000000;
        _spnBirimFiyat.Properties.Increment = 1m;
        grpForm.Controls.Add(_spnBirimFiyat);

        grpForm.Controls.Add(new LabelControl { Text = "Kilo (kg):", Location = new Point(268, y + 4) });
        _spnUrunKilo = new SpinEdit { Location = new Point(328, y), Size = new Size(92, 28) };
        _spnUrunKilo.Properties.MinValue = 0;
        _spnUrunKilo.Properties.MaxValue = 10000;
        _spnUrunKilo.Properties.Increment = 0.5m;
        _spnUrunKilo.Value = 0m;
        _spnUrunKilo.Enabled = false;
        grpForm.Controls.Add(_spnUrunKilo);

        y += 38;
        grpForm.Controls.Add(new LabelControl { Text = "Kritik Eşik:", Location = new Point(16, y + 4) });
        _spnKritikEsik = new SpinEdit { Location = new Point(125, y), Size = new Size(295, 28) };
        _spnKritikEsik.Properties.MinValue = 0;
        _spnKritikEsik.Properties.MaxValue = 100000;
        _spnKritikEsik.Properties.IsFloatValue = false;
        _spnKritikEsik.Value = 15;
        grpForm.Controls.Add(_spnKritikEsik);

        y += 44;
        _btnUrunEkle = ButonStille(new SimpleButton { Text = "Ekle", Location = new Point(125, y), Size = new Size(94, 34) }, RenkZumrut);
        _btnUrunEkle.Click += BtnUrunEkle_Click;

        _btnUrunGuncelle = ButonStille(new SimpleButton { Text = "Güncelle", Location = new Point(226, y), Size = new Size(94, 34) }, RenkTurkuaz);
        _btnUrunGuncelle.Click += BtnUrunGuncelle_Click;

        _btnUrunSil = ButonStille(new SimpleButton { Text = "Sil", Location = new Point(327, y), Size = new Size(93, 34) }, RenkMercan);
        _btnUrunSil.Click += BtnUrunSil_Click;

        y += 42;
        _btnFormTemizle = ButonStille(new SimpleButton { Text = "Formu Temizle", Location = new Point(125, y), Size = new Size(295, 32) }, RenkKobalt);
        _btnFormTemizle.Click += (_, _) => UrunFormunuTemizle();

        grpForm.Controls.AddRange([_btnUrunEkle, _btnUrunGuncelle, _btnUrunSil, _btnFormTemizle]);
        splitUrun.Panel1.Controls.Add(grpForm);

        _gridUrunler = new GridControl { Dock = DockStyle.Fill };
        _viewUrunler = new GridView(_gridUrunler);
        _gridUrunler.MainView = _viewUrunler;
        GridStille(_viewUrunler);
        _viewUrunler.FocusedRowChanged += ViewUrunler_FocusedRowChanged;
        splitUrun.Panel2.Controls.Add(_gridUrunler);

        page.Controls.Add(splitUrun);
    }

    private void SekmeYapayZekaKur(XtraTabPage page)
    {
        var pnlAiUst = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = RenkKartBeyaz,
            Padding = new Padding(14, 12, 14, 10)
        };

        var lblOdak = new LabelControl { Text = "Analiz Odağı:", Location = new Point(16, 20) };
        lblOdak.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblOdak.Appearance.ForeColor = RenkKobalt;

        _txtYapayZekaSoru = new TextEdit
        {
            Location = new Point(112, 15),
            Size = new Size(790, 30),
            Properties = { NullValuePrompt = "Örn: Manav ve kritik stoktaki ürünler için Elazığ şubelerine sipariş önerisi ver." }
        };

        _btnYapayZekaAnaliz = ButonStille(new SimpleButton
        {
            Text = "Yapay Zeka Önerisi Üret",
            Location = new Point(918, 14),
            Size = new Size(210, 32)
        }, RenkYaldiz);
        _btnYapayZekaAnaliz.Click += BtnYapayZekaAnaliz_Click;

        pnlAiUst.Controls.AddRange([lblOdak, _txtYapayZekaSoru, _btnYapayZekaAnaliz]);

        _memoYapayZekaCikti = new MemoEdit
        {
            Dock = DockStyle.Fill,
            Properties = { ReadOnly = true }
        };
        _memoYapayZekaCikti.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        _memoYapayZekaCikti.Properties.Appearance.BackColor = RenkKartBeyaz;

        page.Controls.Add(_memoYapayZekaCikti);
        page.Controls.Add(pnlAiUst);
    }

    private void UrunKategoriKuraliniUygula()
    {
        if (_cmbKategori.SelectedIndex < 0 || _cmbKategori.SelectedIndex >= _kategoriler.Count)
        {
            _spnUrunKilo.Enabled = false;
            _spnUrunKilo.Value = 0m;
            return;
        }

        string kategoriAdi = _kategoriler[_cmbKategori.SelectedIndex].KategoriAdi;
        bool kiloAktif = StokServisi.KategoriKiloGerektirirMi(kategoriAdi);

        _spnUrunKilo.Enabled = kiloAktif;
        if (!kiloAktif)
            _spnUrunKilo.Value = 0m;
    }

    private void HareketKiloAlaniniGuncelle()
    {
        if (_cmbHareketUrun.SelectedIndex < 0 || _cmbHareketUrun.SelectedIndex >= _urunler.Count)
        {
            _spnHareketKilo.Enabled = false;
            _spnHareketKilo.Value = 0m;
            return;
        }

        Urun seciliUrun = _urunler[_cmbHareketUrun.SelectedIndex];
        string? kategoriAdi = seciliUrun.Kategori?.KategoriAdi;
        bool kiloAktif = StokServisi.KategoriKiloGerektirirMi(kategoriAdi);

        _spnHareketKilo.Enabled = kiloAktif;
        if (!kiloAktif)
            _spnHareketKilo.Value = 0m;
    }

    private async void AnaForm_Load(object? sender, EventArgs e)
    {
        await VerileriYukleAsync();
    }

    private async Task VerileriYukleAsync()
    {
        try
        {
            _stokServisi.BaslangicVerileriniHazirla();

            _subeler = _stokServisi.SubeleriGetir();
            _kategoriler = _stokServisi.KategorileriGetir();
            _tedarikciler = _stokServisi.TedarikcileriGetir();
            _urunler = _stokServisi.UrunleriGetir();

            int? oncekiFiltreSubeId = SeciliFiltreSubeId();
            _cmbSubeFiltre.Properties.Items.Clear();
            _cmbSubeFiltre.Properties.Items.Add("Tüm Elazığ Şubeleri");
            foreach (Sube s in _subeler)
                _cmbSubeFiltre.Properties.Items.Add(s.OzetBilgi());

            _cmbSubeFiltre.SelectedIndex = 0;
            if (oncekiFiltreSubeId.HasValue)
            {
                int idx = _subeler.FindIndex(s => s.SubeId == oncekiFiltreSubeId.Value);
                if (idx >= 0) _cmbSubeFiltre.SelectedIndex = idx + 1;
            }

            _cmbHareketSube.Properties.Items.Clear();
            foreach (Sube s in _subeler)
                _cmbHareketSube.Properties.Items.Add(s.OzetBilgi());
            if (_cmbHareketSube.Properties.Items.Count > 0 && _cmbHareketSube.SelectedIndex < 0)
                _cmbHareketSube.SelectedIndex = 0;

            _cmbHareketUrun.Properties.Items.Clear();
            foreach (Urun u in _urunler)
                _cmbHareketUrun.Properties.Items.Add(u.OzetBilgi());
            if (_cmbHareketUrun.Properties.Items.Count > 0 && _cmbHareketUrun.SelectedIndex < 0)
                _cmbHareketUrun.SelectedIndex = 0;

            _cmbKategori.Properties.Items.Clear();
            foreach (Kategori k in _kategoriler)
                _cmbKategori.Properties.Items.Add(k.KategoriAdi);
            if (_cmbKategori.Properties.Items.Count > 0 && _cmbKategori.SelectedIndex < 0)
                _cmbKategori.SelectedIndex = 0;

            _cmbTedarikci.Properties.Items.Clear();
            foreach (Tedarikci t in _tedarikciler)
                _cmbTedarikci.Properties.Items.Add(t.FirmaAdi);
            if (_cmbTedarikci.Properties.Items.Count > 0 && _cmbTedarikci.SelectedIndex < 0)
                _cmbTedarikci.SelectedIndex = 0;

            UrunKategoriKuraliniUygula();
            HareketKiloAlaniniGuncelle();

            var urunGridListe = _urunler.Select(u => new
            {
                u.UrunId,
                u.Barkod,
                u.UrunAdi,
                Kategori = u.Kategori?.KategoriAdi ?? "-",
                Tedarikci = u.Tedarikci?.FirmaAdi ?? "-",
                u.BirimFiyat,
                u.KritikStokEsigi
            }).ToList();
            _gridUrunler.DataSource = urunGridListe;

            await StokVeHareketleriYenileAsync();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                $"Veritabanına bağlanırken veya veriler yüklenirken hata oluştu:\n\n{ex.InnerException?.Message ?? ex.Message}",
                "Veritabanı Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private Task StokVeHareketleriYenileAsync()
    {
        try
        {
            int? subeId = SeciliFiltreSubeId();
            bool sadeceKritik = _chkSadeceKritik.Checked;

            _mevcutStoklar = _stokServisi.StokListesiniGetir(subeId, sadeceKritik);
            _gridStoklar.DataSource = _mevcutStoklar;

            _lblKpiSubeSayisi.Text = _subeler.Count.ToString();
            _lblKpiUrunSayisi.Text = _urunler.Count.ToString();
            _lblKpiToplamStok.Text = _mevcutStoklar.Sum(x => x.MevcutMiktar).ToString("N0");
            _lblKpiKritikStok.Text = _mevcutStoklar.Count(x => x.KritikMi).ToString();

            var hareketler = _stokServisi.HareketleriGetir(subeId).Select(h => new
            {
                h.HareketId,
                Sube = h.Sube?.SubeAdi ?? "-",
                Urun = h.Urun?.UrunAdi ?? "-",
                h.HareketTipi,
                h.Miktar,
                KiloKg = h.KilogramMiktar.HasValue ? $"{h.KilogramMiktar.Value:0.###} kg" : "-",
                h.BirimMaliyet,
                h.IslemTarihi,
                h.Aciklama
            }).ToList();
            _gridHareketler.DataSource = hareketler;
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                $"Stok ve hareket kayıtları listelenemedi:\n\n{ex.InnerException?.Message ?? ex.Message}",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        return Task.CompletedTask;
    }

    private int? SeciliFiltreSubeId()
    {
        if (_cmbSubeFiltre.SelectedIndex <= 0)
            return null;

        int subeIndex = _cmbSubeFiltre.SelectedIndex - 1;
        if (subeIndex >= 0 && subeIndex < _subeler.Count)
            return _subeler[subeIndex].SubeId;

        return null;
    }

    private void BtnHareketKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_cmbHareketSube.SelectedIndex < 0 || _cmbHareketSube.SelectedIndex >= _subeler.Count)
                throw new ArgumentException("Lütfen bir şube seçin.");
            if (_cmbHareketUrun.SelectedIndex < 0 || _cmbHareketUrun.SelectedIndex >= _urunler.Count)
                throw new ArgumentException("Lütfen bir ürün seçin.");

            int subeId = _subeler[_cmbHareketSube.SelectedIndex].SubeId;
            int urunId = _urunler[_cmbHareketUrun.SelectedIndex].UrunId;
            string hareketTipi = _cmbHareketTipi.Text;
            int miktar = Convert.ToInt32(_spnHareketMiktar.Value);
            decimal maliyet = Convert.ToDecimal(_spnHareketMaliyet.Value);
            decimal? kilo = _spnHareketKilo.Enabled ? Convert.ToDecimal(_spnHareketKilo.Value) : null;
            string? aciklama = _txtHareketAciklama.Text;

            _stokServisi.StokHareketiKaydet(subeId, urunId, hareketTipi, miktar, maliyet, kilo, aciklama);
            _txtHareketAciklama.Text = string.Empty;
            if (_spnHareketKilo.Enabled)
                _spnHareketKilo.Value = 0m;

            _ = StokVeHareketleriYenileAsync();
            XtraMessageBox.Show("Stok hareketi kaydedildi ve şube stoğu güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "İşlem Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ViewUrunler_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        if (e.FocusedRowHandle < 0)
            return;

        object? idVal = _viewUrunler.GetRowCellValue(e.FocusedRowHandle, "UrunId");
        if (idVal is not int urunId)
            return;

        Urun? secili = _urunler.FirstOrDefault(u => u.UrunId == urunId);
        if (secili == null)
            return;

        _seciliUrunId = secili.UrunId;
        _txtBarkod.Text = secili.Barkod;
        _txtUrunAdi.Text = secili.UrunAdi;
        _spnBirimFiyat.Value = secili.BirimFiyat;
        _spnKritikEsik.Value = secili.KritikStokEsigi;

        int katIdx = _kategoriler.FindIndex(k => k.KategoriId == secili.KategoriId);
        if (katIdx >= 0) _cmbKategori.SelectedIndex = katIdx;

        int tedIdx = _tedarikciler.FindIndex(t => t.TedarikciId == secili.TedarikciId);
        if (tedIdx >= 0) _cmbTedarikci.SelectedIndex = tedIdx;

        UrunKategoriKuraliniUygula();
    }

    private async void BtnUrunEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_cmbKategori.SelectedIndex < 0 || _cmbKategori.SelectedIndex >= _kategoriler.Count)
                throw new ArgumentException("Lütfen bir kategori seçin.");
            if (_cmbTedarikci.SelectedIndex < 0 || _cmbTedarikci.SelectedIndex >= _tedarikciler.Count)
                throw new ArgumentException("Lütfen bir tedarikçi seçin.");

            var yeniUrun = new Urun
            {
                Barkod = _txtBarkod.Text,
                UrunAdi = _txtUrunAdi.Text,
                KategoriId = _kategoriler[_cmbKategori.SelectedIndex].KategoriId,
                TedarikciId = _tedarikciler[_cmbTedarikci.SelectedIndex].TedarikciId,
                BirimFiyat = Convert.ToDecimal(_spnBirimFiyat.Value),
                KritikStokEsigi = Convert.ToInt32(_spnKritikEsik.Value)
            };

            _stokServisi.UrunEkle(yeniUrun);
            UrunFormunuTemizle();
            await VerileriYukleAsync();
            XtraMessageBox.Show("Yeni ürün başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Doğrulama / Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void BtnUrunGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliUrunId.HasValue)
                throw new ArgumentException("Lütfen listeden güncellenecek bir ürün seçin.");
            if (_cmbKategori.SelectedIndex < 0 || _cmbKategori.SelectedIndex >= _kategoriler.Count)
                throw new ArgumentException("Lütfen bir kategori seçin.");
            if (_cmbTedarikci.SelectedIndex < 0 || _cmbTedarikci.SelectedIndex >= _tedarikciler.Count)
                throw new ArgumentException("Lütfen bir tedarikçi seçin.");

            var guncelUrun = new Urun
            {
                UrunId = _seciliUrunId.Value,
                Barkod = _txtBarkod.Text,
                UrunAdi = _txtUrunAdi.Text,
                KategoriId = _kategoriler[_cmbKategori.SelectedIndex].KategoriId,
                TedarikciId = _tedarikciler[_cmbTedarikci.SelectedIndex].TedarikciId,
                BirimFiyat = Convert.ToDecimal(_spnBirimFiyat.Value),
                KritikStokEsigi = Convert.ToInt32(_spnKritikEsik.Value)
            };

            _stokServisi.UrunGuncelle(guncelUrun);
            await VerileriYukleAsync();
            XtraMessageBox.Show("Ürün bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Doğrulama / Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void BtnUrunSil_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliUrunId.HasValue)
                throw new ArgumentException("Lütfen listeden silinecek bir ürün seçin.");

            DialogResult onay = XtraMessageBox.Show(
                "Seçili ürünü silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            _stokServisi.UrunSil(_seciliUrunId.Value);
            UrunFormunuTemizle();
            await VerileriYukleAsync();
            XtraMessageBox.Show("Ürün silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Silme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UrunFormunuTemizle()
    {
        _seciliUrunId = null;
        _txtBarkod.Text = string.Empty;
        _txtUrunAdi.Text = string.Empty;
        _spnBirimFiyat.Value = 0;
        _spnUrunKilo.Value = 0m;
        _spnKritikEsik.Value = 15;
    }

    private async void BtnYapayZekaAnaliz_Click(object? sender, EventArgs e)
    {
        try
        {
            _btnYapayZekaAnaliz.Enabled = false;
            _memoYapayZekaCikti.Text = "Stok verileri analiz ediliyor...";

            string sonuc = await _yapayZekaServisi.StokOneriUretAsync(_mevcutStoklar, _txtYapayZekaSoru.Text);
            _memoYapayZekaCikti.Text = sonuc;
        }
        catch (Exception ex)
        {
            _memoYapayZekaCikti.Text = $"Analiz sırasında hata oluştu: {ex.Message}";
        }
        finally
        {
            _btnYapayZekaAnaliz.Enabled = true;
        }
    }
}