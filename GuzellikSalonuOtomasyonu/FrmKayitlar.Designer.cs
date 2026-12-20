using System.Drawing;
using System.Windows.Forms;

namespace GuzellikSalonuOtomasyonu
{
    partial class FrmKayitlar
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
            tabControl = new TabControl();
            tabMusteriler = new TabPage();
            dgvMusteriler = new DataGridView();
            lblMusteriler = new Label();
            tabPersoneller = new TabPage();
            dgvPersoneller = new DataGridView();
            lblPersoneller = new Label();
            tabHizmetler = new TabPage();
            dgvHizmetler = new DataGridView();
            lblHizmetler = new Label();
            tabRandevular = new TabPage();
            dgvRandevular = new DataGridView();
            lblRandevular = new Label();
            tabRandevuHizmetleri = new TabPage();
            dgvRandevuHizmetleri = new DataGridView();
            lblRandevuHizmetleri = new Label();
            tabOdemeler = new TabPage();
            dgvOdemeler = new DataGridView();
            lblOdemeler = new Label();
            tabPersonelIzinleri = new TabPage();
            dgvPersonelIzinleri = new DataGridView();
            lblPersonelIzinleri = new Label();
            btnYenile = new Button();
            lblAltBilgi = new Label();
            lblBaslik = new Label();
            lblAciklamaUst = new Label();
            btnGeriDon = new Button();
            tabControl.SuspendLayout();
            tabMusteriler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            tabPersoneller.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersoneller).BeginInit();
            tabHizmetler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHizmetler).BeginInit();
            tabRandevular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).BeginInit();
            tabRandevuHizmetleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRandevuHizmetleri).BeginInit();
            tabOdemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).BeginInit();
            tabPersonelIzinleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonelIzinleri).BeginInit();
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
            lblBaslik.Size = new Size(97, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Kayıtlar";
            // 
            // lblAciklamaUst
            // 
            lblAciklamaUst.AutoSize = true;
            lblAciklamaUst.Font = new Font("Segoe UI", 9.5F);
            lblAciklamaUst.ForeColor = Color.FromArgb(128, 112, 119);
            lblAciklamaUst.BackColor = Color.Transparent;
            lblAciklamaUst.Location = new Point(26, 56);
            lblAciklamaUst.Name = "lblAciklamaUst";
            lblAciklamaUst.Size = new Size(432, 17);
            lblAciklamaUst.TabIndex = 1;
            lblAciklamaUst.Text = "Müşteri, personel, hizmet, randevu ve ödeme kayıtlarını görüntüleyin.";
            // 
            // btnGeriDon
            // 
            btnGeriDon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGeriDon.BackColor = Color.White;
            btnGeriDon.Cursor = Cursors.Hand;
            btnGeriDon.FlatAppearance.BorderColor = Color.FromArgb(191, 112, 136);
            btnGeriDon.FlatStyle = FlatStyle.Flat;
            btnGeriDon.ForeColor = Color.FromArgb(146, 74, 97);
            btnGeriDon.Location = new Point(948, 24);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(128, 36);
            btnGeriDon.TabIndex = 2;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tabMusteriler);
            tabControl.Controls.Add(tabPersoneller);
            tabControl.Controls.Add(tabHizmetler);
            tabControl.Controls.Add(tabRandevular);
            tabControl.Controls.Add(tabRandevuHizmetleri);
            tabControl.Controls.Add(tabOdemeler);
            tabControl.Controls.Add(tabPersonelIzinleri);
            tabControl.Font = new Font("Segoe UI", 10F);
            tabControl.Location = new Point(24, 92);
            tabControl.Name = "tabControl";
            tabControl.Padding = new Point(16, 6);
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1052, 524);
            tabControl.TabIndex = 3;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // tabMusteriler
            // 
            tabMusteriler.BackColor = Color.White;
            tabMusteriler.Controls.Add(dgvMusteriler);
            tabMusteriler.Controls.Add(lblMusteriler);
            tabMusteriler.Location = new Point(4, 30);
            tabMusteriler.Name = "tabMusteriler";
            tabMusteriler.Padding = new Padding(16, 12, 16, 16);
            tabMusteriler.Size = new Size(1044, 490);
            tabMusteriler.TabIndex = 0;
            tabMusteriler.Text = "Müşteriler";
            // 
            // lblMusteriler
            // 
            lblMusteriler.Dock = DockStyle.Top;
            lblMusteriler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMusteriler.ForeColor = Color.FromArgb(146, 74, 97);
            lblMusteriler.Location = new Point(16, 12);
            lblMusteriler.Name = "lblMusteriler";
            lblMusteriler.Size = new Size(1012, 34);
            lblMusteriler.TabIndex = 0;
            lblMusteriler.Text = "Müşteriler";
            lblMusteriler.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Dock = DockStyle.Fill;
            dgvMusteriler.Location = new Point(16, 46);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(1012, 428);
            dgvMusteriler.TabIndex = 1;
            // 
            // tabPersoneller
            // 
            tabPersoneller.BackColor = Color.White;
            tabPersoneller.Controls.Add(dgvPersoneller);
            tabPersoneller.Controls.Add(lblPersoneller);
            tabPersoneller.Location = new Point(4, 30);
            tabPersoneller.Name = "tabPersoneller";
            tabPersoneller.Padding = new Padding(16, 12, 16, 16);
            tabPersoneller.Size = new Size(1044, 490);
            tabPersoneller.TabIndex = 1;
            tabPersoneller.Text = "Personeller";
            // 
            // lblPersoneller
            // 
            lblPersoneller.Dock = DockStyle.Top;
            lblPersoneller.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPersoneller.ForeColor = Color.FromArgb(146, 74, 97);
            lblPersoneller.Location = new Point(16, 12);
            lblPersoneller.Name = "lblPersoneller";
            lblPersoneller.Size = new Size(1012, 34);
            lblPersoneller.TabIndex = 0;
            lblPersoneller.Text = "Personeller";
            lblPersoneller.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvPersoneller
            // 
            dgvPersoneller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersoneller.Dock = DockStyle.Fill;
            dgvPersoneller.Location = new Point(16, 46);
            dgvPersoneller.Name = "dgvPersoneller";
            dgvPersoneller.Size = new Size(1012, 428);
            dgvPersoneller.TabIndex = 1;
            // 
            // tabHizmetler
            // 
            tabHizmetler.BackColor = Color.White;
            tabHizmetler.Controls.Add(dgvHizmetler);
            tabHizmetler.Controls.Add(lblHizmetler);
            tabHizmetler.Location = new Point(4, 30);
            tabHizmetler.Name = "tabHizmetler";
            tabHizmetler.Padding = new Padding(16, 12, 16, 16);
            tabHizmetler.Size = new Size(1044, 490);
            tabHizmetler.TabIndex = 2;
            tabHizmetler.Text = "Hizmetler";
            // 
            // lblHizmetler
            // 
            lblHizmetler.Dock = DockStyle.Top;
            lblHizmetler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHizmetler.ForeColor = Color.FromArgb(146, 74, 97);
            lblHizmetler.Location = new Point(16, 12);
            lblHizmetler.Name = "lblHizmetler";
            lblHizmetler.Size = new Size(1012, 34);
            lblHizmetler.TabIndex = 0;
            lblHizmetler.Text = "Hizmetler";
            lblHizmetler.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvHizmetler
            // 
            dgvHizmetler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHizmetler.Dock = DockStyle.Fill;
            dgvHizmetler.Location = new Point(16, 46);
            dgvHizmetler.Name = "dgvHizmetler";
            dgvHizmetler.Size = new Size(1012, 428);
            dgvHizmetler.TabIndex = 1;
            // 
            // tabRandevular
            // 
            tabRandevular.BackColor = Color.White;
            tabRandevular.Controls.Add(dgvRandevular);
            tabRandevular.Controls.Add(lblRandevular);
            tabRandevular.Location = new Point(4, 30);
            tabRandevular.Name = "tabRandevular";
            tabRandevular.Padding = new Padding(16, 12, 16, 16);
            tabRandevular.Size = new Size(1044, 490);
            tabRandevular.TabIndex = 3;
            tabRandevular.Text = "Randevular";
            // 
            // lblRandevular
            // 
            lblRandevular.Dock = DockStyle.Top;
            lblRandevular.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRandevular.ForeColor = Color.FromArgb(146, 74, 97);
            lblRandevular.Location = new Point(16, 12);
            lblRandevular.Name = "lblRandevular";
            lblRandevular.Size = new Size(1012, 34);
            lblRandevular.TabIndex = 0;
            lblRandevular.Text = "Randevular";
            lblRandevular.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvRandevular
            // 
            dgvRandevular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRandevular.Dock = DockStyle.Fill;
            dgvRandevular.Location = new Point(16, 46);
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.Size = new Size(1012, 428);
            dgvRandevular.TabIndex = 1;
            // 
            // tabRandevuHizmetleri
            // 
            tabRandevuHizmetleri.BackColor = Color.White;
            tabRandevuHizmetleri.Controls.Add(dgvRandevuHizmetleri);
            tabRandevuHizmetleri.Controls.Add(lblRandevuHizmetleri);
            tabRandevuHizmetleri.Location = new Point(4, 30);
            tabRandevuHizmetleri.Name = "tabRandevuHizmetleri";
            tabRandevuHizmetleri.Padding = new Padding(16, 12, 16, 16);
            tabRandevuHizmetleri.Size = new Size(1044, 490);
            tabRandevuHizmetleri.TabIndex = 4;
            tabRandevuHizmetleri.Text = "Randevu Hizmetleri";
            // 
            // lblRandevuHizmetleri
            // 
            lblRandevuHizmetleri.Dock = DockStyle.Top;
            lblRandevuHizmetleri.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRandevuHizmetleri.ForeColor = Color.FromArgb(146, 74, 97);
            lblRandevuHizmetleri.Location = new Point(16, 12);
            lblRandevuHizmetleri.Name = "lblRandevuHizmetleri";
            lblRandevuHizmetleri.Size = new Size(1012, 34);
            lblRandevuHizmetleri.TabIndex = 0;
            lblRandevuHizmetleri.Text = "Randevu Hizmetleri";
            lblRandevuHizmetleri.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvRandevuHizmetleri
            // 
            dgvRandevuHizmetleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRandevuHizmetleri.Dock = DockStyle.Fill;
            dgvRandevuHizmetleri.Location = new Point(16, 46);
            dgvRandevuHizmetleri.Name = "dgvRandevuHizmetleri";
            dgvRandevuHizmetleri.Size = new Size(1012, 428);
            dgvRandevuHizmetleri.TabIndex = 1;
            // 
            // tabOdemeler
            // 
            tabOdemeler.BackColor = Color.White;
            tabOdemeler.Controls.Add(dgvOdemeler);
            tabOdemeler.Controls.Add(lblOdemeler);
            tabOdemeler.Location = new Point(4, 30);
            tabOdemeler.Name = "tabOdemeler";
            tabOdemeler.Padding = new Padding(16, 12, 16, 16);
            tabOdemeler.Size = new Size(1044, 490);
            tabOdemeler.TabIndex = 5;
            tabOdemeler.Text = "Ödemeler";
            // 
            // lblOdemeler
            // 
            lblOdemeler.Dock = DockStyle.Top;
            lblOdemeler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOdemeler.ForeColor = Color.FromArgb(146, 74, 97);
            lblOdemeler.Location = new Point(16, 12);
            lblOdemeler.Name = "lblOdemeler";
            lblOdemeler.Size = new Size(1012, 34);
            lblOdemeler.TabIndex = 0;
            lblOdemeler.Text = "Ödemeler";
            lblOdemeler.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvOdemeler
            // 
            dgvOdemeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOdemeler.Dock = DockStyle.Fill;
            dgvOdemeler.Location = new Point(16, 46);
            dgvOdemeler.Name = "dgvOdemeler";
            dgvOdemeler.Size = new Size(1012, 428);
            dgvOdemeler.TabIndex = 1;
            // 
            // tabPersonelIzinleri
            // 
            tabPersonelIzinleri.BackColor = Color.White;
            tabPersonelIzinleri.Controls.Add(dgvPersonelIzinleri);
            tabPersonelIzinleri.Controls.Add(lblPersonelIzinleri);
            tabPersonelIzinleri.Location = new Point(4, 30);
            tabPersonelIzinleri.Name = "tabPersonelIzinleri";
            tabPersonelIzinleri.Padding = new Padding(16, 12, 16, 16);
            tabPersonelIzinleri.Size = new Size(1044, 490);
            tabPersonelIzinleri.TabIndex = 6;
            tabPersonelIzinleri.Text = "Personel İzinleri";
            // 
            // lblPersonelIzinleri
            // 
            lblPersonelIzinleri.Dock = DockStyle.Top;
            lblPersonelIzinleri.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPersonelIzinleri.ForeColor = Color.FromArgb(146, 74, 97);
            lblPersonelIzinleri.Location = new Point(16, 12);
            lblPersonelIzinleri.Name = "lblPersonelIzinleri";
            lblPersonelIzinleri.Size = new Size(1012, 34);
            lblPersonelIzinleri.TabIndex = 0;
            lblPersonelIzinleri.Text = "Personel İzinleri";
            lblPersonelIzinleri.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvPersonelIzinleri
            // 
            dgvPersonelIzinleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonelIzinleri.Dock = DockStyle.Fill;
            dgvPersonelIzinleri.Location = new Point(16, 46);
            dgvPersonelIzinleri.Name = "dgvPersonelIzinleri";
            dgvPersonelIzinleri.Size = new Size(1012, 428);
            dgvPersonelIzinleri.TabIndex = 1;
            // 
            // btnYenile
            // 
            btnYenile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYenile.BackColor = Color.FromArgb(250, 226, 234);
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYenile.ForeColor = Color.FromArgb(146, 74, 97);
            btnYenile.Location = new Point(24, 634);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(104, 36);
            btnYenile.TabIndex = 4;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // lblAltBilgi
            // 
            lblAltBilgi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAltBilgi.AutoSize = true;
            lblAltBilgi.ForeColor = Color.FromArgb(128, 112, 119);
            lblAltBilgi.Location = new Point(142, 645);
            lblAltBilgi.Name = "lblAltBilgi";
            lblAltBilgi.Size = new Size(39, 17);
            lblAltBilgi.TabIndex = 5;
            lblAltBilgi.Text = "Hazır";
            // 
            // FrmKayitlar
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 243, 246);
            ClientSize = new Size(1100, 700);
            Controls.Add(lblAltBilgi);
            Controls.Add(btnYenile);
            Controls.Add(tabControl);
            Controls.Add(btnGeriDon);
            Controls.Add(lblAciklamaUst);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(980, 640);
            Name = "FrmKayitlar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Güzellik Salonu - Kayıtlar";
            Load += FrmKayitlar_Load;
            tabControl.ResumeLayout(false);
            tabMusteriler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            tabPersoneller.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPersoneller).EndInit();
            tabHizmetler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHizmetler).EndInit();
            tabRandevular.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            tabRandevuHizmetleri.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRandevuHizmetleri).EndInit();
            tabOdemeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).EndInit();
            tabPersonelIzinleri.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPersonelIzinleri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabMusteriler;
        private DataGridView dgvMusteriler;
        private Label lblMusteriler;
        private TabPage tabPersoneller;
        private DataGridView dgvPersoneller;
        private Label lblPersoneller;
        private TabPage tabHizmetler;
        private DataGridView dgvHizmetler;
        private Label lblHizmetler;
        private TabPage tabRandevular;
        private DataGridView dgvRandevular;
        private Label lblRandevular;
        private TabPage tabRandevuHizmetleri;
        private DataGridView dgvRandevuHizmetleri;
        private Label lblRandevuHizmetleri;
        private TabPage tabOdemeler;
        private DataGridView dgvOdemeler;
        private Label lblOdemeler;
        private TabPage tabPersonelIzinleri;
        private DataGridView dgvPersonelIzinleri;
        private Label lblPersonelIzinleri;
        private Button btnYenile;
        private Label lblAltBilgi;
        private Label lblBaslik;
        private Label lblAciklamaUst;
        private Button btnGeriDon;
    }
}
