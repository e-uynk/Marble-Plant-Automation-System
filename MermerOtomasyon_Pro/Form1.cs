using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Globalization;
using Telegram.Bot; // NuGet'ten yüklenen kütüphane

namespace MermerOtomasyon_Pro
{
    public partial class Form1 : Form
    {
        public static string baglantiStr = @"Server=.\SQLEXPRESS;Database=MermerFabrikaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        Panel pnlLogin, pnlAnaEkran, pnlIcerik;
        public static List<string[]> AktifKesimler = new List<string[]>();
        public static double ToplamCiroDolar = 0;
        public static List<string[]> SatisGecmisi = new List<string[]>();
        public static List<string[]> SevkiyatBekleyenler = new List<string[]>();
        public static List<string> YoldakiSevkiyatlar = new List<string>();
        public static List<string[]> PersonelListesi = new List<string[]>();

        public static List<string[]> FabrikaFilosu = new List<string[]> {
            new[] { "Mercedes-Benz Actros", "03 AC 100", "Ahmet Yılmaz" },
            new[] { "Scania R500", "03 SC 500", "Mehmet Demir" },
            new[] { "Volvo FH16", "03 VL 750", "Mustafa Kaya" },
            new[] { "MAN TGX", "03 MN 440", "Hüseyin Çelik" },
            new[] { "Ford F-Max", "03 FR 500", "Osman Şahin" }
        };

        public static List<string[]> MakineDetaylari = new List<string[]> {
            new[] { "Katrak-01", "Çalışıyor", "950 RPM", "45°C", "01.03.2026", "01.06.2026" },
            new[] { "Katrak-02", "Bakımda", "0 RPM", "18°C", "15.02.2026", "15.05.2026" },
            new[] { "ST Kesim-A", "Çalışıyor", "2800 RPM", "32°C", "20.01.2026", "20.04.2026" },
            new[] { "Cila Hattı-01", "Çalışıyor", "1200 RPM", "52°C", "10.03.2026", "10.06.2026" },
            new[] { "Köprü Kesme P3", "Çalışıyor", "3200 RPM", "44°C", "02.03.2026", "02.06.2026" }
        };

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            this.Text = "EKREM DEMİREL MADEN SANAYİ - ENTERPRISE v13.2";
            PersonelVerileriniOlustur();
            GirisEkraniniKur();
        }

        void PersonelVerileriniOlustur()
        {
            string[] adlar = { "Ali", "Veli", "Murat", "Selim", "Hasan", "Mert", "Can", "Hüseyin", "Osman", "Yusuf" };
            string[] soyadlar = { "Yılmaz", "Kaya", "Demir", "Çelik", "Şahin", "Koç", "Aydın", "Öztürk", "Arslan", "Kurt" };
            string[] makineler = { "Katrak-01", "Katrak-02", "Cila Hattı", "ST Kesim", "Köprü Kesme", "Sevkiyat", "Kantar" };
            string[] vardiyalar = { "08:00 - 16:00", "16:00 - 00:00", "00:00 - 08:00" };
            Random rnd = new Random();
            PersonelListesi.Add(new[] { "Esad Bey", "Genel Müdür", "Yönetim Merkezi", "7/24", "Süresiz" });
            for (int i = 0; i < 49; i++)
                PersonelListesi.Add(new[] { adlar[rnd.Next(10)] + " " + soyadlar[rnd.Next(10)], "Operatör", makineler[rnd.Next(7)], vardiyalar[rnd.Next(3)], DateTime.Now.ToShortDateString() });
        }

        void GirisEkraniniKur()
        {
            pnlLogin = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(230, 235, 240) };
            Panel card = new Panel { Size = new Size(420, 520), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            card.Location = new Point((Screen.PrimaryScreen.Bounds.Width - 420) / 2, (Screen.PrimaryScreen.Bounds.Height - 650) / 2);
            Label lblLogo = new Label { Text = "EKREM DEMİREL\nMADEN SANAYİ", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.FromArgb(0, 51, 153), TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 160 };
            AddLoginField(card, "KULLANICI", out TextBox u, 200);
            AddLoginField(card, "ŞİFRE", out TextBox p, 280, true);
            Button btn = new Button { Text = "SİSTEME GİRİŞ", Size = new Size(320, 55), Location = new Point(50, 390), BackColor = Color.FromArgb(0, 51, 153), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.Click += (s, e) => { if (u.Text == "admin" && p.Text == "1234") { pnlLogin.Visible = false; AnaPaneliKur(); } else MessageBox.Show("Hatalı Giriş!"); };
            card.Controls.AddRange(new Control[] { lblLogo, btn });
            pnlLogin.Controls.Add(card); this.Controls.Add(pnlLogin);
        }

        void AddLoginField(Panel p, string title, out TextBox t, int y, bool pass = false)
        {
            p.Controls.Add(new Label { Text = title, Location = new Point(50, y), ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true });
            t = new TextBox { Width = 320, Location = new Point(50, y + 20), Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = pass };
            p.Controls.Add(t);
        }

        void AnaPaneliKur()
        {
            pnlAnaEkran = new Panel { Dock = DockStyle.Fill };
            Panel side = new Panel { Dock = DockStyle.Left, Width = 300, BackColor = Color.FromArgb(0, 20, 60) };
            Panel sideHeader = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = Color.FromArgb(0, 10, 40) };
            Label lblPrestige = new Label { Text = "EKREM DEMİREL\n───────────\nMADEN SANAYİ", ForeColor = Color.Gold, Font = new Font("Times New Roman", 15, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            sideHeader.Controls.Add(lblPrestige); side.Controls.Add(sideHeader);

            int y = 150, ar = 48;
            side.Controls.Add(MenuBtn("🏠 Ana Sayfa / Dashboard", y)); side.Controls[side.Controls.Count - 1].Click += (s, e) => AnaSayfayaDon();
            side.Controls.Add(MenuBtn("👥 Personel & Vardiya", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new PersonelVardiyaPanel());
            side.Controls.Add(MenuBtn("📦 Yeni Blok Kayıt", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new BlokKayitFormu(baglantiStr, this));
            side.Controls.Add(MenuBtn("📊 Canlı Stok Takibi", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new StokTakipFormu(baglantiStr));
            side.Controls.Add(MenuBtn("🏭 Üretim Planlama & CRM", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new UretimFormu(baglantiStr));
            side.Controls.Add(MenuBtn("⚙️ Devam Eden Kesimler", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new DevamEdenKesimlerPanel(baglantiStr, this));
            side.Controls.Add(MenuBtn("🚛 Sevkiyat ve Lojistik", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new SevkiyatPanel());
            side.Controls.Add(MenuBtn("💰 Satış ve Finans", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new FinansPanel());
            side.Controls.Add(MenuBtn("🛠️ Makine Bakım Takibi", y += ar)); side.Controls[side.Controls.Count - 1].Click += (s, e) => IcerikDegistir(new MakineTakipPanel());

            Button bExit = new Button { Text = "⚠️ GÜVENLİ ÇIKIŞ", Size = new Size(300, 60), Dock = DockStyle.Bottom, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(255, 100, 100), Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            bExit.Click += (s, e) => Application.Exit(); side.Controls.Add(bExit);

            Panel head = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Label tit = new Label { Text = "EKREM DEMİREL MADEN SANAYİ | YÖNETİM MERKEZİ", ForeColor = Color.FromArgb(0, 51, 153), Font = new Font("Segoe UI Semibold", 13), Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(25, 0, 0, 0), AutoSize = true };
            Label lblStatus = new Label { Text = "VARDİYA: GÜNDÜZ | SİSTEM AKTİF ●", ForeColor = Color.ForestGreen, Font = new Font("Segoe UI", 9, FontStyle.Bold), Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 25, 0), AutoSize = false, Width = 300 };
            head.Controls.AddRange(new Control[] { tit, lblStatus });

            pnlIcerik = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(242, 245, 250), Padding = new Padding(30) };
            pnlAnaEkran.Controls.AddRange(new Control[] { pnlIcerik, side, head });
            this.Controls.Add(pnlAnaEkran); AnaSayfayaDon();
        }

        public void AnaSayfayaDon()
        {
            pnlIcerik.Controls.Clear();
            string mAdet = "0", tTonaj = "0";
            try { using (SqlConnection c = new SqlConnection(baglantiStr)) { c.Open(); mAdet = new SqlCommand("SELECT COUNT(*) FROM tblBloklar", c).ExecuteScalar().ToString(); object res = new SqlCommand("SELECT SUM(CAST(REPLACE(GirisTonaj, ',', '.') AS DECIMAL(18,2))) FROM tblBloklar", c).ExecuteScalar(); tTonaj = (res != DBNull.Value) ? Convert.ToDouble(res).ToString("N2") : "0,00"; } } catch { }
            FlowLayoutPanel flow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 220, BackColor = Color.Transparent };
            flow.Controls.Add(CreateStatCard("STOKTAKİ MERMER", mAdet, "Adet", Color.FromArgb(0, 51, 153)));
            flow.Controls.Add(CreateStatCard("TOPLAM REZERV", tTonaj, "Ton", Color.FromArgb(0, 150, 100)));
            flow.Controls.Add(CreateStatCard("TOPLAM CİRO", ToplamCiroDolar.ToString("N2") + " $", "USD", Color.DarkGoldenrod));
            pnlIcerik.Controls.Add(flow);
        }

        Panel CreateStatCard(string b, string d, string birim, Color r)
        {
            Panel p = new Panel { Size = new Size(330, 180), BackColor = Color.White, Margin = new Padding(0, 0, 30, 30), BorderStyle = BorderStyle.FixedSingle };
            Panel line = new Panel { Dock = DockStyle.Bottom, Height = 6, BackColor = r };
            p.Controls.Add(new Label { Text = b, Font = new Font("Segoe UI Bold", 9), ForeColor = Color.Gray, Location = new Point(25, 25), AutoSize = true });
            p.Controls.Add(new Label { Text = d, Font = new Font("Segoe UI Black", 22), ForeColor = r, Location = new Point(25, 60), AutoSize = true });
            p.Controls.Add(new Label { Text = birim, Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.Silver, Location = new Point(25, 120), AutoSize = true });
            p.Controls.Add(line); return p;
        }

        Button MenuBtn(string t, int y)
        {
            Button b = new Button { Text = "    " + t, Size = new Size(300, 45), Location = new Point(0, y), FlatStyle = FlatStyle.Flat, ForeColor = Color.Gainsboro, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI Semibold", 9), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }

        public void IcerikDegistir(UserControl uc) { pnlIcerik.Controls.Clear(); uc.Dock = DockStyle.Fill; pnlIcerik.Controls.Add(uc); }
    }

    public class MakineTakipPanel : UserControl
    {
        public MakineTakipPanel()
        {
            this.BackColor = Color.FromArgb(242, 245, 250);
            Label h = new Label { Text = "🛠️ AKILLI MAKİNE İZLEME MERKEZİ", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            DataGridView dgv = new DataGridView { Location = new Point(30, 80), Size = new Size(1150, 450), BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AllowUserToAddRows = false, RowTemplate = { Height = 45 } };
            dgv.Columns.Add("m", "MAKİNE"); dgv.Columns.Add("d", "DURUM"); dgv.Columns.Add("s", "HIZ"); dgv.Columns.Add("t", "ISI"); dgv.Columns.Add("sb", "SON BAKIM"); dgv.Columns.Add("gb", "GELECEK");
            foreach (var m in Form1.MakineDetaylari) dgv.Rows.Add(m);
            Button btnTamir = new Button { Text = "🚨 ACİL TAMİR TALEBİ GÖNDER", Location = new Point(30, 550), Size = new Size(320, 60), BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Bold", 12), Cursor = Cursors.Hand };
            btnTamir.Click += (s, e) => MessageBox.Show("Teknik ekip görevlendirildi!", "Acil Durum");
            this.Controls.AddRange(new Control[] { h, dgv, btnTamir });
        }
    }

    public class StokTakipFormu : UserControl
    {
        string _bag; DataGridView dgv;
        public StokTakipFormu(string b)
        {
            _bag = b; this.BackColor = Color.FromArgb(242, 245, 250);
            dgv = new DataGridView { Location = new Point(30, 80), Size = new Size(1000, 600), BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, RowTemplate = { Height = 40 }, AllowUserToAddRows = false };
            Button btnSil = new Button { Text = "🗑️ SİL", Location = new Point(1050, 80), Size = new Size(130, 50), BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Bold", 9) };
            btnSil.Click += (s, e) => { if (dgv.CurrentRow != null) { using (SqlConnection c = new SqlConnection(_bag)) { c.Open(); new SqlCommand("DELETE FROM tblBloklar WHERE BlokID=" + dgv.CurrentRow.Cells[0].Value, c).ExecuteNonQuery(); Yukle(); } } };
            Button btnY = new Button { Text = "🖨️ YAZDIR", Location = new Point(1050, 140), Size = new Size(130, 50), BackColor = Color.FromArgb(0, 51, 153), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Bold", 9) };
            this.Controls.AddRange(new Control[] { new Label { Text = "CANLI STOK YÖNETİMİ", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(30, 15), AutoSize = true }, dgv, btnSil, btnY }); Yukle();
        }
        void Yukle() { try { using (SqlConnection c = new SqlConnection(_bag)) { SqlDataAdapter da = new SqlDataAdapter("SELECT BlokID [ID], BlokNo [BLOK NO], MermerTuru [CİNS], GirisTonaj [TON], En [EN], Boy [BOY], Yukseklik [YÜK] FROM tblBloklar", c); DataTable dt = new DataTable(); da.Fill(dt); dgv.DataSource = dt; } } catch { } }
    }

    public class PersonelVardiyaPanel : UserControl
    {
        public PersonelVardiyaPanel()
        {
            this.BackColor = Color.FromArgb(242, 245, 250);
            Label h = new Label { Text = "👥 PERSONEL VE VARDİYA LİSTESİ", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            DataGridView dgv = new DataGridView { Location = new Point(30, 80), Size = new Size(1200, 650), BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, RowTemplate = { Height = 40 } };
            dgv.Columns.Add("n", "AD SOYAD"); dgv.Columns.Add("r", "POZİSYON"); dgv.Columns.Add("m", "MAKİNE"); dgv.Columns.Add("v", "VARDİYA"); dgv.Columns.Add("t", "TARİH");
            foreach (var p in Form1.PersonelListesi) dgv.Rows.Add(p);
            this.Controls.AddRange(new Control[] { h, dgv });
        }
    }

    public class UretimFormu : UserControl
    {
        string _bag; TextBox tAd, tTel, tAdr; ComboBox cBlok, cKesim;
        public UretimFormu(string b)
        {
            _bag = b; this.BackColor = Color.FromArgb(242, 245, 250);
            Panel p = new Panel { Width = 800, Height = 620, BackColor = Color.White, Location = new Point(40, 20), BorderStyle = BorderStyle.FixedSingle };
            int y = 65;
            p.Controls.Add(new Label { Text = "ÜRETİM PLANLAMA VE CRM", Font = new Font("Segoe UI", 22, FontStyle.Bold), Location = new Point(35, 10), AutoSize = true });
            AddL(p, "KESİLECEK BLOK SEÇİMİ (*)", ref y);
            cBlok = new ComboBox { Location = new Point(35, y), Width = 550, Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            p.Controls.Add(cBlok); y += 50;
            AddL(p, "KESİM TİPİ VE METODU (*)", ref y);
            cKesim = new ComboBox { Location = new Point(35, y), Width = 550, Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            cKesim.Items.AddRange(new[] { "2cm Plaka", "3cm Plaka", "Daire Testere", "Katrak", "ÖZEL PROJE" });
            cKesim.SelectedIndexChanged += (s, e) => { if (cKesim.Text == "ÖZEL PROJE") OzelPop(); };
            p.Controls.Add(cKesim); y += 50;
            AddL(p, "MÜŞTERİ ADI SOYADI (*)", ref y);
            tAd = new TextBox { Location = new Point(35, y), Width = 550, Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(tAd); y += 50;
            AddL(p, "TEL NO (*)", ref y);
            tTel = new TextBox { Location = new Point(35, y), Width = 550, Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(tTel); y += 50;
            AddL(p, "TESLİMAT ADRESİ", ref y);
            tAdr = new TextBox { Location = new Point(35, y), Width = 550, Height = 70, Multiline = true, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(tAdr); y += 85;
            Button btn = new Button { Text = "🚀 ÜRETİMİ BAŞLAT", Location = new Point(35, y), Size = new Size(280, 55), BackColor = Color.FromArgb(0, 51, 153), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Bold", 11), Cursor = Cursors.Hand };
            btn.Click += (s, e) => {
                if (cBlok.SelectedIndex == -1 || string.IsNullOrWhiteSpace(tAd.Text)) { MessageBox.Show("Eksikleri Doldur!"); return; }
                string ham = "0"; try { using (SqlConnection conn = new SqlConnection(_bag)) { conn.Open(); object hRes = new SqlCommand("SELECT GirisTonaj FROM tblBloklar WHERE BlokNo='" + cBlok.Text + "'", conn).ExecuteScalar(); ham = hRes != null ? hRes.ToString() : "0"; } } catch { }
                Form1.AktifKesimler.Add(new string[] { cBlok.Text, cKesim.Text, tAd.Text, ham }); MessageBox.Show("Üretim Başlatıldı!");
            };
            p.Controls.Add(btn); this.Controls.Add(p);
            try { using (SqlConnection c = new SqlConnection(_bag)) { c.Open(); SqlDataReader r = new SqlCommand("SELECT BlokNo FROM tblBloklar", c).ExecuteReader(); while (r.Read()) cBlok.Items.Add(r[0].ToString()); } } catch { }
        }
        void AddL(Panel p, string t, ref int y) { p.Controls.Add(new Label { Text = t, Location = new Point(35, y), Font = new Font("Segoe UI Bold", 9), AutoSize = true }); y += 22; }
        void OzelPop() { Form f = new Form { Text = "Özel Proje", Size = new Size(400, 300), StartPosition = FormStartPosition.CenterParent }; f.Controls.Add(new Label { Text = "Detaylar:", Location = new Point(20, 20) }); TextBox t = new TextBox { Multiline = true, Location = new Point(20, 50), Size = new Size(340, 120) }; Button b = new Button { Text = "Kaydet", Location = new Point(20, 190), Size = new Size(100, 40) }; b.Click += (s, e) => f.Close(); f.Controls.AddRange(new Control[] { t, b }); f.ShowDialog(); }
    }

    public class DevamEdenKesimlerPanel : UserControl
    {
        DataGridView dgv; string _bag; Form1 _fM;
        public DevamEdenKesimlerPanel(string b, Form1 fm)
        {
            _bag = b; _fM = fm; this.BackColor = Color.FromArgb(242, 245, 250);
            Panel fb = new Panel { Location = new Point(30, 70), Size = new Size(1100, 60), BackColor = Color.FromArgb(255, 255, 200), BorderStyle = BorderStyle.FixedSingle };
            fb.Controls.Add(new Label { Text = "📝 FİRE VE SATIŞ (USD): Kesim bittiğinde ilgili bloğu seçip yeşil butona basarak DOLAR tutarını giriniz.", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.DarkRed, Location = new Point(15, 20), AutoSize = true });
            dgv = new DataGridView { Location = new Point(30, 140), Size = new Size(950, 550), BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false, RowTemplate = { Height = 45 } };
            dgv.Columns.Add("b", "BLOK NO"); dgv.Columns.Add("k", "KESİM"); dgv.Columns.Add("m", "MÜŞTERİ"); dgv.Columns.Add("h", "HAM AĞIRLIK");
            foreach (var k in Form1.AktifKesimler) dgv.Rows.Add(k);
            Button btnB = new Button { Text = "✅ BİTİR", Location = new Point(995, 140), Size = new Size(160, 65), BackColor = Color.FromArgb(0, 100, 50), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Bold", 12), Cursor = Cursors.Hand };
            btnB.Click += (s, e) => { if (dgv.CurrentRow != null) FirePop(dgv.CurrentRow.Cells[0].Value.ToString(), dgv.CurrentRow.Cells[3].Value.ToString(), dgv.CurrentRow.Cells[2].Value.ToString(), dgv.CurrentRow.Index); };
            this.Controls.AddRange(new Control[] { new Label { Text = "TEZGAHTAKİ AKTİF İŞLER", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(30, 15), AutoSize = true }, fb, dgv, btnB });
        }
        void FirePop(string b, string h, string musteri, int idx)
        {
            Form f = new Form { Text = "Analiz", Size = new Size(450, 620), StartPosition = FormStartPosition.CenterParent, BackColor = Color.White };
            Panel pnlInfo = new Panel { Location = new Point(30, 50), Size = new Size(370, 80), BackColor = Color.FromArgb(240, 245, 255), BorderStyle = BorderStyle.FixedSingle };
            pnlInfo.Controls.Add(new Label { Text = "HAM BLOK AĞIRLIĞI:", Location = new Point(15, 10), Font = new Font("Segoe UI Bold", 9) });
            pnlInfo.Controls.Add(new Label { Text = h + " TON", Location = new Point(15, 35), Font = new Font("Segoe UI Black", 18), ForeColor = Color.FromArgb(0, 51, 153) });
            f.Controls.Add(new Label { Text = "ÇIKAN NET ÜRÜN (TON):", Location = new Point(30, 140), Font = new Font("Segoe UI Bold", 9) });
            TextBox tNet = new TextBox { Location = new Point(30, 165), Width = 370, Font = new Font("Segoe UI", 14), BorderStyle = BorderStyle.FixedSingle };
            f.Controls.Add(new Label { Text = "SATIŞ TUTARI ($):", Location = new Point(30, 225), Font = new Font("Segoe UI Bold", 12), ForeColor = Color.DarkGoldenrod });
            TextBox tPara = new TextBox { Location = new Point(30, 255), Width = 370, Font = new Font("Segoe UI", 18), BorderStyle = BorderStyle.FixedSingle, Text = "0" };
            Label res = new Label { Text = "FİRE: - \nORAN: -", Location = new Point(30, 325), Font = new Font("Segoe UI Black", 18), ForeColor = Color.DarkRed, Size = new Size(370, 80) };
            tNet.TextChanged += (s, e) => { try { double hv = double.Parse(h.Replace(",", "."), CultureInfo.InvariantCulture); double nv = double.Parse(tNet.Text.Replace(",", "."), CultureInfo.InvariantCulture); double fire = hv - nv; double o = (fire / hv) * 100; res.Text = "FİRE: " + fire.ToString("N2") + " T\nORAN: %" + o.ToString("N1"); } catch { } };
            Button bOn = new Button { Text = "SATIŞI ONAYLA ($)", Location = new Point(30, 480), Size = new Size(370, 75), BackColor = Color.FromArgb(0, 51, 153), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Bold", 11) };
            bOn.Click += (s, ev) => { try { double pVal = double.Parse(tPara.Text.Replace(",", "."), CultureInfo.InvariantCulture); Form1.ToplamCiroDolar += pVal; Form1.SatisGecmisi.Add(new string[] { DateTime.Now.ToShortDateString(), musteri, b, pVal.ToString("N2") + " $" }); Form1.SevkiyatBekleyenler.Add(new string[] { musteri, b, DateTime.Now.ToShortDateString() }); using (SqlConnection conn = new SqlConnection(_bag)) { conn.Open(); new SqlCommand("DELETE FROM tblBloklar WHERE BlokNo='" + b + "'", conn).ExecuteNonQuery(); } Form1.AktifKesimler.RemoveAt(idx); f.Close(); _fM.AnaSayfayaDon(); } catch { } };
            f.Controls.AddRange(new Control[] { pnlInfo, tNet, tPara, res, bOn }); f.ShowDialog();
        }
    }

    public class SevkiyatPanel : UserControl
    {
        ComboBox cb; TextBox tP, tS; DataGridView dgv; Timer timer; bool blink = true;
        public SevkiyatPanel()
        {
            this.BackColor = Color.FromArgb(242, 245, 250);
            Label h = new Label { Text = "🚛 SEVKİYAT YÖNETİMİ", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            Panel p = new Panel { Size = new Size(1150, 220), Location = new Point(30, 80), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            cb = new ComboBox { Location = new Point(20, 45), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var t in Form1.FabrikaFilosu) cb.Items.Add(t[0]);
            cb.SelectedIndexChanged += (s, e) => { var v = Form1.FabrikaFilosu[cb.SelectedIndex]; tP.Text = v[1]; tS.Text = v[2]; };
            tP = new TextBox { Location = new Point(300, 45), Width = 150, ReadOnly = true };
            tS = new TextBox { Location = new Point(480, 45), Width = 200, ReadOnly = true };

            Button btn = new Button { Text = "GÖNDER", Location = new Point(710, 40), Size = new Size(150, 40), BackColor = Color.ForestGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.Click += async (s, e) => {
                if (dgv.CurrentRow != null)
                {
                    string bNo = dgv.CurrentRow.Cells[1].Value.ToString();
                    string mStr = dgv.CurrentRow.Cells[0].Value.ToString();
                    Form1.YoldakiSevkiyatlar.Add(bNo);

                    try
                    {
                        // v22.10.0 Telegram Kütüphanesi İçin Güncellenmiş Mesaj Gönderme
                        var botClient = new TelegramBotClient("7686879361:AAE30hRNaYMzZ3kqP10P-cMXfe5QqA-APy4");
                        string icerik = $"🚛 *YENİ SEVKİYAT ÇIKTI!*\n\n" +
                                        $"👤 *Şoför:* {tS.Text}\n" +
                                        $"🔢 *Plaka:* {tP.Text}\n" +
                                        $"📦 *Blok:* {bNo}\n" +
                                        $"🏢 *Müşteri:* {mStr}\n" +
                                        $"✅ *Durum:* Sevkiyatta";

                        await botClient.SendMessage(chatId: "1313541566", text: icerik, parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown);
                        MessageBox.Show("Sevkiyat Çıktı ve Şoföre Mesaj Gönderildi!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Telegram Hatası: " + ex.Message);
                    }
                    dgv.Invalidate();
                }
            };

            p.Controls.AddRange(new Control[] { new Label { Text = "TIR SEÇ:", Location = new Point(20, 20) }, cb, new Label { Text = "PLAKA:", Location = new Point(300, 20) }, tP, new Label { Text = "ŞOFÖR:", Location = new Point(480, 20) }, tS, btn });
            dgv = new DataGridView { Location = new Point(30, 320), Size = new Size(1150, 350), BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AllowUserToAddRows = false };
            dgv.Columns.Add("m", "MÜŞTERİ"); dgv.Columns.Add("b", "BLOK"); dgv.Columns.Add("t", "TARİH"); dgv.Columns.Add("s", "DURUM");
            foreach (var s in Form1.SevkiyatBekleyenler) dgv.Rows.Add(s[0], s[1], s[2], "Beklemede");
            dgv.CellFormatting += (s, e) => { if (e.ColumnIndex == 3 && Form1.YoldakiSevkiyatlar.Contains(dgv.Rows[e.RowIndex].Cells[1].Value.ToString())) { e.Value = "● SEVKİYATTA"; e.CellStyle.ForeColor = blink ? Color.Green : Color.Transparent; } };
            timer = new Timer { Interval = 500 }; timer.Tick += (s, e) => { blink = !blink; dgv.Invalidate(); }; timer.Start();
            this.Controls.AddRange(new Control[] { h, p, dgv });
        }
    }

    public class BlokKayitFormu : UserControl
    {
        string _b; TextBox t1, t2, tE, tB, tY; ComboBox c1; Form1 _f;
        public BlokKayitFormu(string b, Form1 f)
        {
            _b = b; _f = f; this.BackColor = Color.FromArgb(242, 245, 250);
            Panel p = new Panel { Width = 750, Height = 600, BackColor = Color.White, Location = new Point(40, 20), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(new Label { Text = "YENİ BLOK KAYDI", Font = new Font("Segoe UI", 22, FontStyle.Bold), Location = new Point(40, 35), AutoSize = true });
            AddF(p, "BLOK NO", out t1, 100); AddC(p, "MERMER CİNSİ", out c1, 180, new[] { "Afyon Şekeri", "Afyon Menekşe", "Kaplan Postu" }); AddF(p, "TONAJ (Ton)", out t2, 260);
            tE = AddIB(p, 40, 365); tB = AddIB(p, 205, 365); tY = AddIB(p, 370, 365);
            p.Controls.Add(new Label { Text = "EN (cm)", Location = new Point(40, 345), Font = new Font("Segoe UI Bold", 8) });
            p.Controls.Add(new Label { Text = "BOY (cm)", Location = new Point(205, 345), Font = new Font("Segoe UI Bold", 8) });
            p.Controls.Add(new Label { Text = "YÜKSEKLİK (cm)", Location = new Point(370, 345), Font = new Font("Segoe UI Bold", 8) });
            Button btnS = new Button { Text = "🚀 SİSTEME KAYDET", Size = new Size(250, 60), Location = new Point(40, 450), BackColor = Color.FromArgb(0, 150, 100), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnS.Click += (s, e) => {
                try
                {
                    using (SqlConnection conn = new SqlConnection(_b))
                    {
                        conn.Open(); SqlCommand cmd = new SqlCommand("INSERT INTO tblBloklar (BlokNo, MermerTuru, GirisTonaj, En, Boy, Yukseklik) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)", conn);
                        cmd.Parameters.AddWithValue("@p1", t1.Text); cmd.Parameters.AddWithValue("@p2", c1.Text); cmd.Parameters.AddWithValue("@p3", decimal.Parse(t2.Text.Replace(",", "."), CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@p4", decimal.Parse(tE.Text.Replace(",", "."), CultureInfo.InvariantCulture)); cmd.Parameters.AddWithValue("@p5", decimal.Parse(tB.Text.Replace(",", "."), CultureInfo.InvariantCulture)); cmd.Parameters.AddWithValue("@p6", decimal.Parse(tY.Text.Replace(",", "."), CultureInfo.InvariantCulture));
                        cmd.ExecuteNonQuery(); MessageBox.Show("Kaydedildi!"); _f.AnaSayfayaDon();
                    }
                }
                catch { }
            };
            p.Controls.Add(btnS); this.Controls.Add(p);
        }
        void AddF(Panel p, string l, out TextBox t, int y) { p.Controls.Add(new Label { Text = l, Location = new Point(40, y), Font = new Font("Segoe UI Bold", 8), AutoSize = true }); t = new TextBox { Width = 670, Location = new Point(40, y + 20), Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle }; p.Controls.Add(t); }
        void AddC(Panel p, string l, out ComboBox cb, int y, string[] i) { p.Controls.Add(new Label { Text = l, Location = new Point(40, y), Font = new Font("Segoe UI Bold", 8), AutoSize = true }); cb = new ComboBox { Width = 670, Location = new Point(40, y + 20), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList }; cb.Items.AddRange(i); cb.SelectedIndex = 0; p.Controls.Add(cb); }
        TextBox AddIB(Panel p, int x, int y) { TextBox t = new TextBox { Width = 150, Location = new Point(x, y), Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle }; p.Controls.Add(t); return t; }
    }

    public class FinansPanel : UserControl
    {
        public FinansPanel()
        {
            this.BackColor = Color.FromArgb(242, 245, 250);
            Label h = new Label { Text = "💰 SATIŞLAR ($)", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            DataGridView dgv = new DataGridView { Location = new Point(30, 80), Size = new Size(1100, 600), BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AllowUserToAddRows = false };
            dgv.Columns.Add("t", "TARİH"); dgv.Columns.Add("m", "MÜŞTERİ"); dgv.Columns.Add("b", "BLOK"); dgv.Columns.Add("f", "TUTAR ($)");
            foreach (var s in Form1.SatisGecmisi) dgv.Rows.Add(s);
            this.Controls.AddRange(new Control[] { h, dgv });
        }
    }
}