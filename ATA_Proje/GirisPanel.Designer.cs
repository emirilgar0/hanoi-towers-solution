namespace ATA_Proje
{
    partial class GirisPanel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Giriş ekranı kontrolleri
        private System.Windows.Forms.Panel pnlGiris;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnOyna;
        private System.Windows.Forms.Button btnCikis;

        
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        
        private void InitializeComponent()
        {
            pnlGiris = new Panel();
            btnCikis = new Button();
            btnOyna = new Button();
            lblTitle = new Label();
            pnlGiris.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGiris
            // 
            pnlGiris.BackColor = Color.FromArgb(20, 25, 40);
            pnlGiris.Controls.Add(btnCikis);
            pnlGiris.Controls.Add(btnOyna);
            pnlGiris.Controls.Add(lblTitle);
            pnlGiris.Dock = DockStyle.Fill;
            pnlGiris.Location = new Point(0, 0);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(1182, 653);
            pnlGiris.TabIndex = 0;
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
            btnCikis.Location = new Point(441, 406);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(200, 60);
            btnCikis.TabIndex = 3;
            btnCikis.Text = "ÇIKIŞ";
            btnCikis.UseVisualStyleBackColor = false;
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
            btnOyna.Location = new Point(441, 326);
            btnOyna.Name = "btnOyna";
            btnOyna.Size = new Size(200, 60);
            btnOyna.TabIndex = 2;
            btnOyna.Text = "OYNA";
            btnOyna.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 215, 0);
            lblTitle.Location = new Point(91, 156);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1000, 90);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HANOİ KULELERİ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GirisPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 653);
            Controls.Add(pnlGiris);
            Name = "GirisPanel";
            pnlGiris.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
    }
}
