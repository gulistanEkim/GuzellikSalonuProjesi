using System.Drawing;
using System.Windows.Forms;

namespace GuzellikSalonuOtomasyonu
{
    partial class FrmMusteriListesi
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
            grpListe = new GroupBox();
            lblArama = new Label();
            txtAra = new TextBox();
            rozetSayi = new Label();
            dgvMusteriler = new DataGridView();
            grpDetay = new GroupBox();
            lblSecimAciklama = new Label();
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblKayitBilgi = new Label();
            btnMusteriGuncelle = new Button();
            btnMusteriSil = new Button();
            lblSilUyari = new Label();
            lblBaslik = new Label();
            lblAciklamaUst = new Label();
            btnGeriDon = new Button();
            grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            grpDetay.SuspendLayout();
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
            lblBaslik.Size = new Size(181, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Müşteri Listesi";
            // 
            // lblAciklamaUst
            // 
            lblAciklamaUst.AutoSize = true;
            lblAciklamaUst.Font = new Font("Segoe UI", 9.5F);
            lblAciklamaUst.ForeColor = Color.FromArgb(128, 112, 119);
            lblAciklamaUst.BackColor = Color.Transparent;
            lblAciklamaUst.Location = new Point(26, 56);
            lblAciklamaUst.Name = "lblAciklamaUst";
            lblAciklamaUst.Size = new Size(382, 17);
            lblAciklamaUst.TabIndex = 1;
            lblAciklamaUst.Text = "Kayıtlı müşterileri görüntüleyin, bilgilerini güncelleyin veya silin.";
            // 
            // btnGeriDon
            // 
            btnGeriDon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGeriDon.BackColor = Color.White;
            btnGeriDon.FlatAppearance.BorderColor = Color.FromArgb(191, 112, 136);
            btnGeriDon.FlatStyle = FlatStyle.Flat;
            btnGeriDon.Location = new Point(964, 24);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(128, 36);
            btnGeriDon.TabIndex = 2;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // grpListe
            // 
            grpListe.BackColor = Color.White;
            grpListe.Controls.Add(lblArama);
            grpListe.Controls.Add(txtAra);
            grpListe.Controls.Add(rozetSayi);
            grpListe.Controls.Add(dgvMusteriler);
            grpListe.Font = new Font("Segoe UI", 9.5F);
            grpListe.ForeColor = Color.FromArgb(58, 47, 53);
            grpListe.Location = new Point(24, 90);
            grpListe.Name = "grpListe";
            grpListe.Size = new Size(660, 550);
            grpListe.TabIndex = 3;
            grpListe.TabStop = false;
            grpListe.Text = "Kayıtlı Müşteriler";
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(16, 30);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(32, 17);
            lblArama.TabIndex = 0;
            lblArama.Text = "Ara:";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(56, 26);
            txtAra.Name = "txtAra";
            txtAra.BorderStyle = BorderStyle.FixedSingle;
            txtAra.PlaceholderText = "Ad, soyad, telefon veya e-posta ile ara...";
            txtAra.Size = new Size(492, 24);
            txtAra.TabIndex = 1;
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // rozetSayi
            // 
            rozetSayi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rozetSayi.ForeColor = Color.FromArgb(146, 74, 97);
            rozetSayi.Location = new Point(556, 28);
            rozetSayi.Name = "rozetSayi";
            rozetSayi.Size = new Size(90, 20);
            rozetSayi.TabIndex = 2;
            rozetSayi.Text = "0 kayıt";
            rozetSayi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Location = new Point(14, 68);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(632, 466);
            dgvMusteriler.TabIndex = 3;
            dgvMusteriler.CellFormatting += dgvMusteriler_CellFormatting;
            dgvMusteriler.SelectionChanged += dgvMusteriler_SelectionChanged;
            // 
            // grpDetay
            // 
            grpDetay.BackColor = Color.White;
            grpDetay.Controls.Add(lblSecimAciklama);
            grpDetay.Controls.Add(lblAd);
            grpDetay.Controls.Add(txtAd);
            grpDetay.Controls.Add(lblSoyad);
            grpDetay.Controls.Add(txtSoyad);
            grpDetay.Controls.Add(lblTelefon);
            grpDetay.Controls.Add(txtTelefon);
            grpDetay.Controls.Add(lblEposta);
            grpDetay.Controls.Add(txtEposta);
            grpDetay.Controls.Add(lblKayitBilgi);
            grpDetay.Controls.Add(btnMusteriGuncelle);
            grpDetay.Controls.Add(btnMusteriSil);
            grpDetay.Controls.Add(lblSilUyari);
            grpDetay.Font = new Font("Segoe UI", 9.5F);
            grpDetay.ForeColor = Color.FromArgb(58, 47, 53);
            grpDetay.Location = new Point(700, 90);
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new Size(396, 550);
            grpDetay.TabIndex = 4;
            grpDetay.TabStop = false;
            grpDetay.Text = "Müşteri Bilgileri";
            // 
            // lblSecimAciklama
            // 
            lblSecimAciklama.AutoSize = true;
            lblSecimAciklama.Font = new Font("Segoe UI", 9F);
            lblSecimAciklama.ForeColor = Color.FromArgb(128, 112, 119);
            lblSecimAciklama.Location = new Point(18, 26);
            lblSecimAciklama.Name = "lblSecimAciklama";
            lblSecimAciklama.Size = new Size(218, 15);
            lblSecimAciklama.TabIndex = 0;
            lblSecimAciklama.Text = "Listeden bir müşteri seçerek bilgilerini düzenleyin.";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(20, 58);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(25, 17);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad *";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(20, 76);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.BorderStyle = BorderStyle.FixedSingle;
            txtAd.Size = new Size(344, 24);
            txtAd.TabIndex = 2;
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(20, 116);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(52, 17);
            lblSoyad.TabIndex = 3;
            lblSoyad.Text = "Soyad *";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(20, 134);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtSoyad.Size = new Size(344, 24);
            txtSoyad.TabIndex = 4;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(20, 174);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(115, 17);
            lblTelefon.TabIndex = 5;
            lblTelefon.Text = "Telefon (10 hane) *";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(20, 192);
            txtTelefon.MaxLength = 10;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.BorderStyle = BorderStyle.FixedSingle;
            txtTelefon.Size = new Size(344, 24);
            txtTelefon.TabIndex = 6;
            // 
            // lblEposta
            // 
            lblEposta.AutoSize = true;
            lblEposta.Location = new Point(20, 232);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(106, 17);
            lblEposta.TabIndex = 7;
            lblEposta.Text = "E-posta (isteğe bağlı)";
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(20, 250);
            txtEposta.MaxLength = 50;
            txtEposta.Name = "txtEposta";
            txtEposta.BorderStyle = BorderStyle.FixedSingle;
            txtEposta.Size = new Size(344, 24);
            txtEposta.TabIndex = 8;
            // 
            // lblKayitBilgi
            // 
            lblKayitBilgi.BackColor = Color.FromArgb(250, 226, 234);
            lblKayitBilgi.BorderStyle = BorderStyle.FixedSingle;
            lblKayitBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKayitBilgi.ForeColor = Color.FromArgb(146, 74, 97);
            lblKayitBilgi.Location = new Point(20, 296);
            lblKayitBilgi.Name = "lblKayitBilgi";
            lblKayitBilgi.Padding = new Padding(8, 0, 8, 0);
            lblKayitBilgi.Size = new Size(344, 42);
            lblKayitBilgi.TabIndex = 9;
            lblKayitBilgi.Text = "Listeden bir müşteri seçin.";
            lblKayitBilgi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnMusteriGuncelle
            // 
            btnMusteriGuncelle.BackColor = Color.FromArgb(191, 112, 136);
            btnMusteriGuncelle.Enabled = false;
            btnMusteriGuncelle.FlatAppearance.BorderSize = 0;
            btnMusteriGuncelle.FlatStyle = FlatStyle.Flat;
            btnMusteriGuncelle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMusteriGuncelle.ForeColor = Color.White;
            btnMusteriGuncelle.Location = new Point(20, 356);
            btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            btnMusteriGuncelle.Size = new Size(170, 38);
            btnMusteriGuncelle.TabIndex = 10;
            btnMusteriGuncelle.Text = "Güncelle";
            btnMusteriGuncelle.UseVisualStyleBackColor = false;
            btnMusteriGuncelle.Click += btnMusteriGuncelle_Click;
            // 
            // btnMusteriSil
            // 
            btnMusteriSil.BackColor = Color.FromArgb(251, 234, 232);
            btnMusteriSil.Enabled = false;
            btnMusteriSil.FlatAppearance.BorderSize = 0;
            btnMusteriSil.FlatStyle = FlatStyle.Flat;
            btnMusteriSil.Font = new Font("Segoe UI", 10F);
            btnMusteriSil.ForeColor = Color.FromArgb(180, 83, 79);
            btnMusteriSil.Location = new Point(206, 356);
            btnMusteriSil.Name = "btnMusteriSil";
            btnMusteriSil.Size = new Size(120, 38);
            btnMusteriSil.TabIndex = 11;
            btnMusteriSil.Text = "Sil";
            btnMusteriSil.UseVisualStyleBackColor = false;
            btnMusteriSil.Click += btnMusteriSil_Click;
            // 
            // lblSilUyari
            // 
            lblSilUyari.Font = new Font("Segoe UI", 8.5F);
            lblSilUyari.ForeColor = Color.FromArgb(128, 112, 119);
            lblSilUyari.Location = new Point(20, 414);
            lblSilUyari.Name = "lblSilUyari";
            lblSilUyari.Size = new Size(344, 44);
            lblSilUyari.TabIndex = 12;
            lblSilUyari.Text = "Randevusu bulunan müşteriler güvenlik amacıyla silinemez.";
            // 
            // FrmMusteriListesi
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 243, 246);
            ClientSize = new Size(1120, 660);
            Controls.Add(grpDetay);
            Controls.Add(grpListe);
            Controls.Add(btnGeriDon);
            Controls.Add(lblAciklamaUst);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMusteriListesi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Müşteri Listesi - Güzellik Salonu";
            Load += FrmMusteriListesi_Load;
            grpListe.ResumeLayout(false);
            grpListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            grpDetay.ResumeLayout(false);
            grpDetay.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpListe;
        private Label lblArama;
        private TextBox txtAra;
        private Label rozetSayi;
        private DataGridView dgvMusteriler;
        private GroupBox grpDetay;
        private Label lblSecimAciklama;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblKayitBilgi;
        private Button btnMusteriGuncelle;
        private Button btnMusteriSil;
        private Label lblSilUyari;
        private Label lblBaslik;
        private Label lblAciklamaUst;
        private Button btnGeriDon;
    }
}
