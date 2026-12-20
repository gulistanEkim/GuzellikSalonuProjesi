using System.Drawing;
using System.Windows.Forms;

namespace GuzellikSalonuOtomasyonu
{
    partial class FrmRapor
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
            grpArac = new GroupBox();
            lblRaporSec = new Label();
            cmbRapor = new ComboBox();
            btnYenile = new Button();
            rozetKayit = new Label();
            grpTablo = new GroupBox();
            dgvRapor = new DataGridView();
            grpGrafik = new GroupBox();
            lblGrafikBaslik = new Label();
            lblGrafikAlt = new Label();
            pnlGrafik = new Panel();
            lblBaslik = new Label();
            lblAciklamaUst = new Label();
            btnGeri = new Button();
            grpArac.SuspendLayout();
            grpTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            grpGrafik.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(58, 47, 53);
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Location = new Point(24, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(188, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Salon Raporları";
            // 
            // lblAciklamaUst
            // 
            lblAciklamaUst.AutoSize = true;
            lblAciklamaUst.Font = new Font("Segoe UI", 9.5F);
            lblAciklamaUst.ForeColor = Color.FromArgb(128, 112, 119);
            lblAciklamaUst.BackColor = Color.Transparent;
            lblAciklamaUst.Location = new Point(26, 56);
            lblAciklamaUst.Name = "lblAciklamaUst";
            lblAciklamaUst.Size = new Size(392, 17);
            lblAciklamaUst.TabIndex = 1;
            lblAciklamaUst.Text = "Gelir, randevu ve hizmet bilgilerini raporlar halinde inceleyin.";
            // 
            // btnGeri
            // 
            btnGeri.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGeri.BackColor = Color.White;
            btnGeri.Cursor = Cursors.Hand;
            btnGeri.FlatAppearance.BorderColor = Color.FromArgb(191, 112, 136);
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.ForeColor = Color.FromArgb(146, 74, 97);
            btnGeri.Location = new Point(944, 24);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(128, 36);
            btnGeri.TabIndex = 2;
            btnGeri.Text = "Geri Dön";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // grpArac
            // 
            grpArac.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpArac.BackColor = Color.White;
            grpArac.Controls.Add(lblRaporSec);
            grpArac.Controls.Add(cmbRapor);
            grpArac.Controls.Add(btnYenile);
            grpArac.Controls.Add(rozetKayit);
            grpArac.Font = new Font("Segoe UI", 9.5F);
            grpArac.ForeColor = Color.FromArgb(58, 47, 53);
            grpArac.Location = new Point(24, 90);
            grpArac.Name = "grpArac";
            grpArac.Size = new Size(1052, 62);
            grpArac.TabIndex = 3;
            grpArac.TabStop = false;
            grpArac.Text = "Rapor Seçimi";
            // 
            // lblRaporSec
            // 
            lblRaporSec.AutoSize = true;
            lblRaporSec.Location = new Point(16, 26);
            lblRaporSec.Name = "lblRaporSec";
            lblRaporSec.Size = new Size(51, 17);
            lblRaporSec.TabIndex = 0;
            lblRaporSec.Text = "Rapor:";
            // 
            // cmbRapor
            // 
            cmbRapor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRapor.FormattingEnabled = true;
            cmbRapor.Items.AddRange(new object[] { "En Pahalı Hizmetler", "En Ucuz Hizmetler", "En Çok Randevu Alan Müşteriler", "En Çok Tercih Edilen Hizmetler", "Personel Randevu Özeti", "Aylık Gelir Raporu", "Genel Ödeme Özeti" });
            cmbRapor.Location = new Point(74, 22);
            cmbRapor.Name = "cmbRapor";
            cmbRapor.Size = new Size(380, 25);
            cmbRapor.TabIndex = 1;
            cmbRapor.SelectedIndexChanged += cmbRapor_SelectedIndexChanged;
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.FromArgb(191, 112, 136);
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(470, 16);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(100, 32);
            btnYenile.TabIndex = 2;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // rozetKayit
            // 
            rozetKayit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rozetKayit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rozetKayit.ForeColor = Color.FromArgb(146, 74, 97);
            rozetKayit.Location = new Point(936, 22);
            rozetKayit.Name = "rozetKayit";
            rozetKayit.Size = new Size(100, 20);
            rozetKayit.TabIndex = 3;
            rozetKayit.Text = "0 kayıt";
            rozetKayit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grpTablo
            // 
            grpTablo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpTablo.BackColor = Color.White;
            grpTablo.Controls.Add(dgvRapor);
            grpTablo.Font = new Font("Segoe UI", 9.5F);
            grpTablo.ForeColor = Color.FromArgb(58, 47, 53);
            grpTablo.Location = new Point(24, 164);
            grpTablo.Name = "grpTablo";
            grpTablo.Size = new Size(440, 512);
            grpTablo.TabIndex = 4;
            grpTablo.TabStop = false;
            grpTablo.Text = "Rapor Sonuçları";
            // 
            // dgvRapor
            // 
            dgvRapor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRapor.Location = new Point(14, 24);
            dgvRapor.Name = "dgvRapor";
            dgvRapor.Size = new Size(412, 474);
            dgvRapor.TabIndex = 0;
            // 
            // grpGrafik
            // 
            grpGrafik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpGrafik.BackColor = Color.White;
            grpGrafik.Controls.Add(lblGrafikBaslik);
            grpGrafik.Controls.Add(lblGrafikAlt);
            grpGrafik.Controls.Add(pnlGrafik);
            grpGrafik.Font = new Font("Segoe UI", 9.5F);
            grpGrafik.ForeColor = Color.FromArgb(58, 47, 53);
            grpGrafik.Location = new Point(476, 164);
            grpGrafik.Name = "grpGrafik";
            grpGrafik.Size = new Size(600, 512);
            grpGrafik.TabIndex = 5;
            grpGrafik.TabStop = false;
            grpGrafik.Text = "Grafik ve Özet";
            // 
            // lblGrafikBaslik
            // 
            lblGrafikBaslik.AutoSize = true;
            lblGrafikBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGrafikBaslik.ForeColor = Color.FromArgb(58, 47, 53);
            lblGrafikBaslik.Location = new Point(16, 24);
            lblGrafikBaslik.Name = "lblGrafikBaslik";
            lblGrafikBaslik.Size = new Size(64, 23);
            lblGrafikBaslik.TabIndex = 0;
            lblGrafikBaslik.Text = "Grafik";
            // 
            // lblGrafikAlt
            // 
            lblGrafikAlt.AutoSize = true;
            lblGrafikAlt.Font = new Font("Segoe UI", 9F);
            lblGrafikAlt.ForeColor = Color.FromArgb(128, 112, 119);
            lblGrafikAlt.Location = new Point(18, 50);
            lblGrafikAlt.Name = "lblGrafikAlt";
            lblGrafikAlt.Size = new Size(190, 15);
            lblGrafikAlt.TabIndex = 1;
            lblGrafikAlt.Text = "İlk 10 kayıt - büyükten küçüğe";
            // 
            // pnlGrafik
            // 
            pnlGrafik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrafik.BackColor = Color.White;
            pnlGrafik.BorderStyle = BorderStyle.FixedSingle;
            pnlGrafik.Location = new Point(14, 78);
            pnlGrafik.Name = "pnlGrafik";
            pnlGrafik.Size = new Size(572, 420);
            pnlGrafik.TabIndex = 2;
            pnlGrafik.Paint += pnlGrafik_Paint;
            // 
            // FrmRapor
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 243, 246);
            ClientSize = new Size(1100, 700);
            Controls.Add(grpGrafik);
            Controls.Add(grpTablo);
            Controls.Add(grpArac);
            Controls.Add(btnGeri);
            Controls.Add(lblAciklamaUst);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(980, 640);
            Name = "FrmRapor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Güzellik Salonu - Raporlar";
            Load += FrmRapor_Load;
            grpArac.ResumeLayout(false);
            grpArac.PerformLayout();
            grpTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            grpGrafik.ResumeLayout(false);
            grpGrafik.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpArac;
        private Label lblRaporSec;
        private ComboBox cmbRapor;
        private Button btnYenile;
        private Label rozetKayit;
        private GroupBox grpTablo;
        private DataGridView dgvRapor;
        private GroupBox grpGrafik;
        private Label lblGrafikBaslik;
        private Label lblGrafikAlt;
        private Panel pnlGrafik;
        private Label lblBaslik;
        private Label lblAciklamaUst;
        private Button btnGeri;
    }
}
