namespace ATA_Proje
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Giriş ekranı kontrolleri
        private System.Windows.Forms.Panel pnlGiris;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnOyna;
        private System.Windows.Forms.Button btnCikis;

        // Ayar ekranı kontrolleri
        private System.Windows.Forms.Panel pnlAyar;
        private System.Windows.Forms.Label lblAyar;
        private System.Windows.Forms.Label lblDiskSecim;
        private System.Windows.Forms.NumericUpDown numBlockCount;
        private System.Windows.Forms.Button btnBasla;

        // Oyun ekranı kontrolleri
        private System.Windows.Forms.Panel pnlOyun;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblHamleText;
        private System.Windows.Forms.Label lblHamle;
        private System.Windows.Forms.Label lblBestScoreText;
        private System.Windows.Forms.Label lblBestScore;
        private System.Windows.Forms.Button btnYenidenBaslat;
        private System.Windows.Forms.Button btnAnaMenu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlGiris = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnOyna = new Button();
            btnCikis = new Button();
            pnlAyar = new Panel();
            lblAyar = new Label();
            lblDiskSecim = new Label();
            numBlockCount = new NumericUpDown();
            btnBasla = new Button();
            pnlOyun = new Panel();
            pnlSag = new Panel();
            lblHamleText = new Label();
            lblHamle = new Label();
            lblBestScoreText = new Label();
            lblBestScore = new Label();
            btnYenidenBaslat = new Button();
            btnAnaMenu = new Button();
            pnlGiris.SuspendLayout();
            pnlAyar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBlockCount).BeginInit();
            pnlOyun.SuspendLayout();
            pnlSag.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGiris
            // 
            pnlGiris.BackColor = Color.FromArgb(20, 25, 40);
            pnlGiris.Controls.Add(btnCikis);
            pnlGiris.Controls.Add(btnOyna);
            pnlGiris.Controls.Add(lblSubtitle);
            pnlGiris.Controls.Add(lblTitle);
            pnlGiris.Dock = DockStyle.Fill;
            pnlGiris.Location = new Point(0, 0);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(1200, 700);
            pnlGiris.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 215, 0);
            lblTitle.Location = new Point(100, 180);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1000, 90);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HANOİ KULELERİ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Anchor = AnchorStyles.None;
            lblSubtitle.Font = new Font("Segoe UI", 16F, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.FromArgb(200, 200, 200);
            lblSubtitle.Location = new Point(100, 270);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1000, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOyna
            // 
            btnOyna.Anchor = AnchorStyles.None;
            btnOyna.BackColor = Color.FromArgb(52, 152, 219);
            btnOyna.FlatAppearance.BorderSize = 0;
            btnOyna.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            btnOyna.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 139, 202);
            btnOyna.FlatStyle = FlatStyle.Flat;
            btnOyna.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnOyna.ForeColor = Color.White;
            btnOyna.Location = new Point(450, 350);
            btnOyna.Name = "btnOyna";
            btnOyna.Size = new Size(200, 60);
            btnOyna.TabIndex = 2;
            btnOyna.Text = "OYNA";
            btnOyna.UseVisualStyleBackColor = false;
            btnOyna.Click += btnOyna_Click;
            // 
            // btnCikis
            // 
            btnCikis.Anchor = AnchorStyles.None;
            btnCikis.BackColor = Color.FromArgb(231, 76, 60);
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 57, 43);
            btnCikis.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 66, 51);
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(450, 430);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(200, 60);
            btnCikis.TabIndex = 3;
            btnCikis.Text = "ÇIKIŞ";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // pnlAyar
            // 
            pnlAyar.BackColor = Color.FromArgb(44, 62, 80);
            pnlAyar.BorderStyle = BorderStyle.FixedSingle;
            pnlAyar.Controls.Add(btnBasla);
            pnlAyar.Controls.Add(numBlockCount);
            pnlAyar.Controls.Add(lblDiskSecim);
            pnlAyar.Controls.Add(lblAyar);
            pnlAyar.Location = new Point(400, 250);
            pnlAyar.Name = "pnlAyar";
            pnlAyar.Size = new Size(400, 250);
            pnlAyar.TabIndex = 1;
            pnlAyar.Visible = false;
            // 
            // lblAyar
            // 
            lblAyar.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblAyar.ForeColor = Color.FromArgb(255, 215, 0);
            lblAyar.Location = new Point(20, 20);
            lblAyar.Name = "lblAyar";
            lblAyar.Size = new Size(360, 50);
            lblAyar.TabIndex = 0;
            lblAyar.Text = "OYUN AYARLARI";
            lblAyar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDiskSecim
            // 
            lblDiskSecim.AutoSize = true;
            lblDiskSecim.Font = new Font("Segoe UI", 16F, FontStyle.Regular);
            lblDiskSecim.ForeColor = Color.White;
            lblDiskSecim.Location = new Point(80, 100);
            lblDiskSecim.Name = "lblDiskSecim";
            lblDiskSecim.Size = new Size(240, 30);
            lblDiskSecim.TabIndex = 1;
            lblDiskSecim.Text = "Disk sayısını seçin (3-8):";
            // 
            // numBlockCount
            // 
            numBlockCount.BackColor = Color.FromArgb(20, 25, 40);
            numBlockCount.BorderStyle = BorderStyle.FixedSingle;
            numBlockCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            numBlockCount.ForeColor = Color.White;
            numBlockCount.Location = new Point(150, 140);
            numBlockCount.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numBlockCount.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numBlockCount.Name = "numBlockCount";
            numBlockCount.Size = new Size(100, 39);
            numBlockCount.TabIndex = 2;
            numBlockCount.TextAlign = HorizontalAlignment.Center;
            numBlockCount.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // btnBasla
            // 
            btnBasla.BackColor = Color.FromArgb(46, 204, 113);
            btnBasla.FlatAppearance.BorderSize = 0;
            btnBasla.FlatAppearance.MouseDownBackColor = Color.FromArgb(39, 174, 96);
            btnBasla.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 189, 104);
            btnBasla.FlatStyle = FlatStyle.Flat;
            btnBasla.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnBasla.ForeColor = Color.White;
            btnBasla.Location = new Point(125, 190);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(150, 45);
            btnBasla.TabIndex = 3;
            btnBasla.Text = "BAŞLA";
            btnBasla.UseVisualStyleBackColor = false;
            btnBasla.Click += btnBasla_Click;
            // 
            // pnlOyun
            // 
            pnlOyun.BackColor = Color.FromArgb(30, 40, 60);
            pnlOyun.Controls.Add(pnlSag);
            pnlOyun.Dock = DockStyle.Fill;
            pnlOyun.Location = new Point(0, 0);
            pnlOyun.Name = "pnlOyun";
            pnlOyun.Size = new Size(1200, 700);
            pnlOyun.TabIndex = 2;
            pnlOyun.Visible = false;
            pnlOyun.Paint += pnlOyun_Paint;
            pnlOyun.MouseDown += pnlOyun_MouseDown;
            pnlOyun.MouseMove += pnlOyun_MouseMove;
            pnlOyun.MouseUp += pnlOyun_MouseUp;
            // 
            // pnlSag
            // 
            pnlSag.BackColor = Color.FromArgb(44, 62, 80);
            pnlSag.Controls.Add(btnAnaMenu);
            pnlSag.Controls.Add(btnYenidenBaslat);
            pnlSag.Controls.Add(lblBestScore);
            pnlSag.Controls.Add(lblBestScoreText);
            pnlSag.Controls.Add(lblHamle);
            pnlSag.Controls.Add(lblHamleText);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(1000, 0);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(20);
            pnlSag.Size = new Size(200, 700);
            pnlSag.TabIndex = 0;
            // 
            // lblHamleText
            // 
            lblHamleText.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHamleText.ForeColor = Color.FromArgb(255, 215, 0);
            lblHamleText.Location = new Point(23, 50);
            lblHamleText.Name = "lblHamleText";
            lblHamleText.Size = new Size(154, 30);
            lblHamleText.TabIndex = 0;
            lblHamleText.Text = "HAMLE SAYISI";
            lblHamleText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHamle
            // 
            lblHamle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblHamle.ForeColor = Color.White;
            lblHamle.Location = new Point(23, 80);
            lblHamle.Name = "lblHamle";
            lblHamle.Size = new Size(154, 60);
            lblHamle.TabIndex = 1;
            lblHamle.Text = "0";
            lblHamle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBestScoreText
            // 
            lblBestScoreText.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBestScoreText.ForeColor = Color.FromArgb(46, 204, 113);
            lblBestScoreText.Location = new Point(23, 170);
            lblBestScoreText.Name = "lblBestScoreText";
            lblBestScoreText.Size = new Size(154, 30);
            lblBestScoreText.TabIndex = 2;
            lblBestScoreText.Text = "EN İYİ SKOR";
            lblBestScoreText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBestScore
            // 
            lblBestScore.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblBestScore.ForeColor = Color.FromArgb(46, 204, 113);
            lblBestScore.Location = new Point(23, 200);
            lblBestScore.Name = "lblBestScore";
            lblBestScore.Size = new Size(154, 60);
            lblBestScore.TabIndex = 3;
            lblBestScore.Text = "---";
            lblBestScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnYenidenBaslat
            // 
            btnYenidenBaslat.BackColor = Color.FromArgb(230, 126, 34);
            btnYenidenBaslat.FlatAppearance.BorderSize = 0;
            btnYenidenBaslat.FlatAppearance.MouseDownBackColor = Color.FromArgb(211, 114, 26);
            btnYenidenBaslat.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 120, 30);
            btnYenidenBaslat.FlatStyle = FlatStyle.Flat;
            btnYenidenBaslat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnYenidenBaslat.ForeColor = Color.White;
            btnYenidenBaslat.Location = new Point(23, 320);
            btnYenidenBaslat.Name = "btnYenidenBaslat";
            btnYenidenBaslat.Size = new Size(154, 45);
            btnYenidenBaslat.TabIndex = 4;
            btnYenidenBaslat.Text = "YENİDEN BAŞLAT";
            btnYenidenBaslat.UseVisualStyleBackColor = false;
            btnYenidenBaslat.Click += btnYenidenBaslat_Click;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.BackColor = Color.FromArgb(155, 89, 182);
            btnAnaMenu.FlatAppearance.BorderSize = 0;
            btnAnaMenu.FlatAppearance.MouseDownBackColor = Color.FromArgb(142, 68, 173);
            btnAnaMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(148, 78, 177);
            btnAnaMenu.FlatStyle = FlatStyle.Flat;
            btnAnaMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAnaMenu.ForeColor = Color.White;
            btnAnaMenu.Location = new Point(23, 380);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(154, 45);
            btnAnaMenu.TabIndex = 5;
            btnAnaMenu.Text = "ANA MENÜ";
            btnAnaMenu.UseVisualStyleBackColor = false;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlOyun);
            Controls.Add(pnlAyar);
            Controls.Add(pnlGiris);
            Name = "Form1";
            Text = "Hanoi Kuleleri";
            Resize += Form1_Resize;
            pnlGiris.ResumeLayout(false);
            pnlAyar.ResumeLayout(false);
            pnlAyar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBlockCount).EndInit();
            pnlOyun.ResumeLayout(false);
            pnlSag.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}