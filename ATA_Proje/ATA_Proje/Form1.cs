using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ATA_Proje
{
    public partial class Form1 : Form
    {
        // Çizim sabitleri
        private const int TabanGenislik = 140;
        private const int TabanYukseklik = 25;
        private const int KuleGenislik = 12;
        private const int KuleYukseklik = 200;
        private const int DiskYukseklik = 25;
        private const int MinDiskGenislik = 80;
        private const int MaxDiskGenislik = 140;

        // Üç kule için yýðýnlar
        private List<Stack<int>> kuleler = new List<Stack<int>>()
        {
            new Stack<int>(), new Stack<int>(), new Stack<int>()
        };

        // Disk renkleri - seçili durumda mavi olacak
        private Color[] diskRenkleri = new Color[]
        {
            Color.FromArgb(255, 107, 107), // Coral Red
            Color.FromArgb(72, 219, 251),  // Sky Blue
            Color.FromArgb(255, 195, 0),   // Golden Yellow
            Color.FromArgb(129, 236, 236), // Turquoise
            Color.FromArgb(255, 159, 243), // Pink
            Color.FromArgb(154, 236, 219), // Mint
            Color.FromArgb(255, 107, 129), // Rose
            Color.FromArgb(162, 155, 254)  // Purple
        };

        // Seçili disk için mavi renk
        private Color seciliDiskRengi = Color.FromArgb(30, 144, 255); 

        private int toplamDiskSayisi = 3;
        private bool oyunBasladi = false;
        private int hamleSayisi = 0;
        private int enIyiSkor = int.MaxValue;
        private List<int> skorGecmisi = new List<int>();

        // Sürükleme (drag & drop) ile ilgili alanlar
        private bool surukleniyor = false;
        private int suruklemeBaslangicKulesi = -1;
        private int suruklenenDisk = -1;
        private Rectangle suruklenenDiskDikdortgen;
        private Rectangle oncekiSuruklenenDiskDikdortgen;
        private Point fareOfseti;

        // Seçili disk takibi
        private int seciliKule = -1;
        private int seciliDisk = -1;

        // Performans optimizasyonu için zamanlayýcý
        private System.Windows.Forms.Timer yenilemeZamanlayici;
        private bool yenilemeIhtiyaci = false;

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(20, 25, 40);

            // Double buffering etkinleþtir
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer |
                         ControlStyles.ResizeRedraw, true);

            // Panel için de double buffering
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, pnlOyun, new object[] { true });

            // Zamanlayýcý kurulumu
            yenilemeZamanlayici = new System.Windows.Forms.Timer();
            yenilemeZamanlayici.Interval = 16; // ~60 FPS
            yenilemeZamanlayici.Tick += (s, e) =>
            {
                if (yenilemeIhtiyaci)
                {
                    pnlOyun.Invalidate();
                    yenilemeIhtiyaci = false;
                }
            };

            // Baþlangýçta giriþ panelini göster
            AnaMenuyuGoster();
        }

        #region Panel Yönetimi
        private void AnaMenuyuGoster()
        {
            pnlGiris.Visible = true;
            pnlAyar.Visible = false;
            pnlOyun.Visible = false;
            oyunBasladi = false;
            yenilemeZamanlayici.Stop();
            PaneliOrtala(pnlGiris);
        }

        private void AyarMenuyuGoster()
        {
            pnlGiris.Visible = false;
            pnlAyar.Visible = true;
            pnlOyun.Visible = false;
            PaneliOrtala(pnlAyar);
        }

        private void OyunEkraniniGoster()
        {
            pnlGiris.Visible = false;
            pnlAyar.Visible = false;
            pnlOyun.Visible = true;
            oyunBasladi = true;
        }
        #endregion

        #region Ana Menü & Ayar Buton Olaylarý
        private void btnOyna_Click(object sender, EventArgs e)
        {
            AyarMenuyuGoster();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            toplamDiskSayisi = (int)numBlockCount.Value;
            OyunEkraniniGoster();
            BaslangicAyarlari();
            pnlOyun.Invalidate();
        }

        private void btnYenidenBaslat_Click(object sender, EventArgs e)
        {
            BaslangicAyarlari();
            pnlOyun.Invalidate();
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            AnaMenuyuGoster();
        }
        #endregion

        #region Oyun Baþlangýç Ayarlarý
        private void BaslangicAyarlari()
        {
            foreach (var kule in kuleler)
                kule.Clear();

            for (int i = toplamDiskSayisi; i >= 1; i--)
            {
                kuleler[0].Push(i);
            }
            hamleSayisi = 0;
            surukleniyor = false;
            suruklemeBaslangicKulesi = -1;
            suruklenenDisk = -1;
            seciliKule = -1;
            seciliDisk = -1;
            OyunDurumunuGuncelle();
        }

        private void OyunDurumunuGuncelle()
        {
            lblHamle.Text = hamleSayisi.ToString();
            lblBestScore.Text = enIyiSkor == int.MaxValue ? "---" : enIyiSkor.ToString();
        }

        private void PaneliOrtala(Panel panel)
        {
            panel.Left = (this.ClientSize.Width - panel.Width) / 2;
            panel.Top = (this.ClientSize.Height - panel.Height) / 2;
        }
        #endregion

        #region Oyun Alaný (Çizim & Drag & Drop)
        private void pnlOyun_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;

            // Arka plan gradyaný
            using (LinearGradientBrush firca = new LinearGradientBrush(
                pnlOyun.ClientRectangle,
                Color.FromArgb(30, 40, 60),
                Color.FromArgb(50, 70, 100),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(firca, pnlOyun.ClientRectangle);
            }

            if (!oyunBasladi)
            {
                string mesaj = "Oyun henüz baþlamadý.";
                using (Font font = new Font("Segoe UI", 16, FontStyle.Bold))
                {
                    SizeF boyut = g.MeasureString(mesaj, font);
                    g.DrawString(mesaj, font, Brushes.White,
                        pnlOyun.Width / 2 - boyut.Width / 2,
                        pnlOyun.Height / 2 - boyut.Height / 2);
                }
                return;
            }

            KuleleriCiz(g);
            DiskleriCiz(g);

            if (surukleniyor)
            {
                SuruklenenDiskiCiz(g);
            }
        }

        private void SuruklenenDiskiCiz(Graphics g)
        {
            // Gölge efekti
            Rectangle golgeDikdortgen = new Rectangle(
                suruklenenDiskDikdortgen.X + 3,
                suruklenenDiskDikdortgen.Y + 3,
                suruklenenDiskDikdortgen.Width,
                suruklenenDiskDikdortgen.Height);

            using (SolidBrush golgeFirca = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
            {
                g.YuvarlatilmisDikdortgenDoldur(golgeFirca, golgeDikdortgen, 8);
            }

            // Seçili disk mavi renkte gösterilir
            Color diskRengi = seciliDiskRengi;
            Color acikRenk = ControlPaint.Light(diskRengi);

            using (LinearGradientBrush firca = new LinearGradientBrush(
                suruklenenDiskDikdortgen, acikRenk, diskRengi, LinearGradientMode.Vertical))
            {
                g.YuvarlatilmisDikdortgenDoldur(firca, suruklenenDiskDikdortgen, 8);
            }

            // Parlak kenarlýk
            using (Pen parlakKalem = new Pen(Color.FromArgb(200, Color.White), 2))
            {
                g.YuvarlatilmisDikdortgenCiz(parlakKalem, suruklenenDiskDikdortgen, 8);
            }

            // Disk numarasý
            using (Font font = new Font("Segoe UI", 12, FontStyle.Bold))
            {
                string text = suruklenenDisk.ToString();
                SizeF textBoyutu = g.MeasureString(text, font);
                using (SolidBrush textFirca = new SolidBrush(Color.White))
                {
                    g.DrawString(text, font, textFirca,
                        suruklenenDiskDikdortgen.X + (suruklenenDiskDikdortgen.Width - textBoyutu.Width) / 2,
                        suruklenenDiskDikdortgen.Y + (suruklenenDiskDikdortgen.Height - textBoyutu.Height) / 2);
                }
            }
        }

        private void KuleleriCiz(Graphics g)
        {
            int oyunAlanGenislik = pnlOyun.Width - pnlSag.Width - 40;
            int oyunAlanYukseklik = pnlOyun.Height - 120;
            int oyunAlanX = 20;
            int oyunAlanY = 60;

            int kuleArasi = oyunAlanGenislik / 3;

            for (int t = 0; t < 3; t++)
            {
                int merkezX = oyunAlanX + (kuleArasi / 2) + (t * kuleArasi);

                // Taban
                Rectangle tabanDikdortgen = new Rectangle(
                    merkezX - TabanGenislik / 2,
                    oyunAlanY + oyunAlanYukseklik - TabanYukseklik,
                    TabanGenislik,
                    TabanYukseklik);

                using (LinearGradientBrush tabanFirca = new LinearGradientBrush(
                    tabanDikdortgen, Color.FromArgb(80, 80, 80), Color.FromArgb(40, 40, 40), LinearGradientMode.Vertical))
                {
                    g.YuvarlatilmisDikdortgenDoldur(tabanFirca, tabanDikdortgen, 5);
                }

                // Kule
                Rectangle kuleDikdortgen = new Rectangle(
                    merkezX - KuleGenislik / 2,
                    oyunAlanY + oyunAlanYukseklik - TabanYukseklik - KuleYukseklik,
                    KuleGenislik,
                    KuleYukseklik);

                using (LinearGradientBrush kuleFirca = new LinearGradientBrush(
                    kuleDikdortgen, Color.FromArgb(100, 100, 100), Color.FromArgb(60, 60, 60), LinearGradientMode.Horizontal))
                {
                    g.YuvarlatilmisDikdortgenDoldur(kuleFirca, kuleDikdortgen, 6);
                }
            }
        }

        private void DiskleriCiz(Graphics g)
        {
            int oyunAlanGenislik = pnlOyun.Width - pnlSag.Width - 40;
            int oyunAlanYukseklik = pnlOyun.Height - 120;
            int oyunAlanX = 20;
            int oyunAlanY = 60;

            int kuleArasi = oyunAlanGenislik / 3;

            for (int t = 0; t < 3; t++)
            {
                int merkezX = oyunAlanX + (kuleArasi / 2) + (t * kuleArasi);
                Stack<int> kule = kuleler[t];
                int[] diskler = kule.ToArray();
                Array.Reverse(diskler);

                for (int i = 0; i < diskler.Length; i++)
                {
                    int diskNumarasý = diskler[i];
                    int diskY = oyunAlanY + oyunAlanYukseklik - TabanYukseklik - (i + 1) * DiskYukseklik;

                    if (surukleniyor && t == suruklemeBaslangicKulesi && i == diskler.Length - 1 && diskNumarasý == suruklenenDisk)
                        continue;

                    // Seçili disk kontrolü
                    bool seciliMi = (seciliKule == t && seciliDisk == diskNumarasý && i == diskler.Length - 1);
                    DiskiCiz(g, diskNumarasý, merkezX, diskY, seciliMi);
                }
            }
        }

        private void DiskiCiz(Graphics g, int diskNumarasý, int merkezX, int y, bool seciliMi)
        {
            int diskGenislik = MinDiskGenislik + (diskNumarasý - 1) * (MaxDiskGenislik - MinDiskGenislik) / Math.Max(1, toplamDiskSayisi - 1);
            Rectangle diskDikdortgen = new Rectangle(
                merkezX - diskGenislik / 2,
                y,
                diskGenislik,
                DiskYukseklik - 3);

            // Seçili disk mavi, diðerleri normal renklerde
            Color diskRengi = seciliMi ? seciliDiskRengi : diskRenkleri[(diskNumarasý - 1) % diskRenkleri.Length];
            Color acikRenk = ControlPaint.Light(diskRengi);

            using (LinearGradientBrush firca = new LinearGradientBrush(
                diskDikdortgen, acikRenk, diskRengi, LinearGradientMode.Vertical))
            {
                g.YuvarlatilmisDikdortgenDoldur(firca, diskDikdortgen, 8);
            }

            // Seçili disk için özel kenarlýk
            if (seciliMi)
            {
                using (Pen seciliKalem = new Pen(Color.FromArgb(255, 255, 255), 3))
                {
                    g.YuvarlatilmisDikdortgenCiz(seciliKalem, diskDikdortgen, 8);
                }
            }
            else
            {
                using (Pen normalKalem = new Pen(Color.FromArgb(100, Color.Black), 2))
                {
                    g.YuvarlatilmisDikdortgenCiz(normalKalem, diskDikdortgen, 8);
                }
            }

            // Disk numarasý
            using (Font font = new Font("Segoe UI", 11, FontStyle.Bold))
            {
                string text = diskNumarasý.ToString();
                SizeF textBoyut = g.MeasureString(text, font);
                using (SolidBrush textFirca = new SolidBrush(Color.White))
                {
                    g.DrawString(text, font, textFirca,
                        diskDikdortgen.X + (diskDikdortgen.Width - textBoyut.Width) / 2,
                        diskDikdortgen.Y + (diskDikdortgen.Height - textBoyut.Height) / 2);
                }
            }
        }

        private void pnlOyun_MouseDown(object sender, MouseEventArgs e)
        {
            if (!oyunBasladi)
                return;

            int oyunAlanGenislik = pnlOyun.Width - pnlSag.Width - 40;
            int oyunAlanX = 20;
            int kuleGenislik = oyunAlanGenislik / 3;
            int tiklananKule = Math.Max(0, Math.Min(2, (e.X - oyunAlanX) / kuleGenislik));

            if (kuleler[tiklananKule].Count > 0)
            {
                int ustDisk = kuleler[tiklananKule].Peek();

                // Seçili disk kontrolü
                if (seciliKule == tiklananKule && seciliDisk == ustDisk)
                {
                    // Seçimi kaldýr
                    seciliKule = -1;
                    seciliDisk = -1;
                    pnlOyun.Invalidate();
                    return;
                }

                // Yeni disk seç
                seciliKule = tiklananKule;
                seciliDisk = ustDisk;

                // Drag iþlemini baþlat
                suruklemeBaslangicKulesi = tiklananKule;
                suruklenenDisk = ustDisk;
                surukleniyor = true;

                int merkezX = oyunAlanX + (kuleGenislik / 2) + (tiklananKule * kuleGenislik);
                int diskGenislik = MinDiskGenislik + (suruklenenDisk - 1) * (MaxDiskGenislik - MinDiskGenislik) / Math.Max(1, toplamDiskSayisi - 1);

                suruklenenDiskDikdortgen = new Rectangle(
                    merkezX - diskGenislik / 2,
                    e.Y - DiskYukseklik / 2,
                    diskGenislik,
                    DiskYukseklik - 3);

                oncekiSuruklenenDiskDikdortgen = suruklenenDiskDikdortgen;
                fareOfseti = new Point(e.X - suruklenenDiskDikdortgen.X, e.Y - suruklenenDiskDikdortgen.Y);

                yenilemeZamanlayici.Start();
                yenilemeIhtiyaci = true;
            }
            else
            {
                // Boþ kuleye týklandý, seçimi kaldýr
                seciliKule = -1;
                seciliDisk = -1;
                pnlOyun.Invalidate();
            }
        }

        private void pnlOyun_MouseMove(object sender, MouseEventArgs e)
        {
            if (surukleniyor)
            {
                Rectangle yeniDikdortgen = new Rectangle(
                    e.X - fareOfseti.X,
                    e.Y - fareOfseti.Y,
                    suruklenenDiskDikdortgen.Width,
                    suruklenenDiskDikdortgen.Height);

                if (yeniDikdortgen != suruklenenDiskDikdortgen)
                {
                    oncekiSuruklenenDiskDikdortgen = suruklenenDiskDikdortgen;
                    suruklenenDiskDikdortgen = yeniDikdortgen;
                    yenilemeIhtiyaci = true;
                }
            }
        }

        private void pnlOyun_MouseUp(object sender, MouseEventArgs e)
        {
            if (!surukleniyor)
                return;

            yenilemeZamanlayici.Stop();

            int oyunAlanGenislik = pnlOyun.Width - pnlSag.Width - 40;
            int oyunAlanX = 20;
            int kuleGenislik = oyunAlanGenislik / 3;
            int birakilanKule = Math.Max(0, Math.Min(2, (e.X - oyunAlanX) / kuleGenislik));

            bool gecerliHamle = false;
            if (birakilanKule != suruklemeBaslangicKulesi)
            {
                if (kuleler[birakilanKule].Count == 0)
                    gecerliHamle = true;
                else
                {
                    int hedefDisk = kuleler[birakilanKule].Peek();
                    if (hedefDisk > suruklenenDisk)
                        gecerliHamle = true;
                }
            }

            if (gecerliHamle)
            {
                int hareketEdilenDisk = kuleler[suruklemeBaslangicKulesi].Pop();
                kuleler[birakilanKule].Push(hareketEdilenDisk);
                hamleSayisi++;
                OyunDurumunuGuncelle();

                // Seçimi kaldýr
                seciliKule = -1;
                seciliDisk = -1;

                if (kuleler[2].Count == toplamDiskSayisi)
                {
                    if (hamleSayisi < enIyiSkor)
                        enIyiSkor = hamleSayisi;
                    skorGecmisi.Add(hamleSayisi);
                    OyunDurumunuGuncelle();

                    MessageBox.Show($"Tebrikler! Oyun tamamlandý.\nToplam hamle sayýsý: {hamleSayisi}\nEn iyi skor: {enIyiSkor}",
                                    "Oyun Tamamlandý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (birakilanKule != suruklemeBaslangicKulesi)
            {
                MessageBox.Show("Geçersiz hamle! Büyük disk, küçük diskin üzerine konulamaz.",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Seçimi kaldýr
                seciliKule = -1;
                seciliDisk = -1;
            }
            else
            {
                // Ayný kuleye býrakýldý, seçili durumda býrak
            }

            surukleniyor = false;
            suruklemeBaslangicKulesi = -1;
            suruklenenDisk = -1;
            pnlOyun.Invalidate();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (pnlGiris.Visible)
                PaneliOrtala(pnlGiris);
            if (pnlAyar.Visible)
                PaneliOrtala(pnlAyar);
            if (pnlOyun.Visible)
                pnlOyun.Invalidate();
        }
        #endregion
    }

    // Yuvarlatýlmýþ dikdörtgenler için geniþletme metotlarý
    public static class GraphicsExtensions
    {
        public static void YuvarlatilmisDikdortgenDoldur(this Graphics grafik, Brush firca, Rectangle dikdortgen, int yaricap)
        {
            using (GraphicsPath yol = YuvarlatilmisDikdortgenYoluOlustur(dikdortgen, yaricap))
            {
                grafik.FillPath(firca, yol);
            }
        }

        public static void YuvarlatilmisDikdortgenCiz(this Graphics grafik, Pen kalem, Rectangle dikdortgen, int yaricap)
        {
            using (GraphicsPath yol = YuvarlatilmisDikdortgenYoluOlustur(dikdortgen, yaricap))
            {
                grafik.DrawPath(kalem, yol);
            }
        }

        private static GraphicsPath YuvarlatilmisDikdortgenYoluOlustur(Rectangle dikdortgen, int yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            yaricap = Math.Min(yaricap, Math.Min(dikdortgen.Width / 2, dikdortgen.Height / 2));

            yol.AddArc(dikdortgen.X, dikdortgen.Y, yaricap * 2, yaricap * 2, 180, 90);
            yol.AddArc(dikdortgen.Right - yaricap * 2, dikdortgen.Y, yaricap * 2, yaricap * 2, 270, 90);
            yol.AddArc(dikdortgen.Right - yaricap * 2, dikdortgen.Bottom - yaricap * 2, yaricap * 2, yaricap * 2, 0, 90);
            yol.AddArc(dikdortgen.X, dikdortgen.Bottom - yaricap * 2, yaricap * 2, yaricap * 2, 90, 90);
            yol.CloseAllFigures();

            return yol;
        }
    }
}
