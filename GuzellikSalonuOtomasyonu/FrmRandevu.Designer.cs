using System.Drawing;
using System.Windows.Forms;

namespace GuzellikSalonuOtomasyonu
{
    partial class FrmRandevu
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
            grpRandevuBilgileri = new GroupBox();
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            lblPersonel = new Label();
            cmbPersonel = new ComboBox();
            lblHizmet = new Label();
            cmbHizmet = new ComboBox();
            lblSure = new Label();
            txtSure = new TextBox();
            lblFiyat = new Label();
            txtFiyat = new TextBox();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblSaat = new Label();
            dtpSaat = new DateTimePicker();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            lblNotlar = new Label();
            txtNotlar = new TextBox();
            grpPersonelBilgileri = new GroupBox();
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblGorev = new Label();
            txtPersonelGorev = new TextBox();
            lblAktif = new Label();
            txtAktifMi = new TextBox();
            btnKaydet = new Button();
            btnGucelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            grpRandevuListesi = new GroupBox();
            rozetSayi = new Label();
            btnYenile = new Button();
            dgvRandevular = new DataGridView();
            lblBaslik = new Label();
            lblAciklamaUst = new Label();
            btnGeridon = new Button();
            grpRandevuBilgileri.SuspendLayout();
            grpPersonelBilgileri.SuspendLayout();
            grpRandevuListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).BeginInit();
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
            lblBaslik.Size = new Size(250, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Randevu İşlemleri";
            // 
            // lblAciklamaUst
            // 
            lblAciklamaUst.AutoSize = true;
            lblAciklamaUst.Font = new Font("Segoe UI", 9.5F);
            lblAciklamaUst.ForeColor = Color.FromArgb(128, 112, 119);
            lblAciklamaUst.BackColor = Color.Transparent;
            lblAciklamaUst.Location = new Point(26, 56);
            lblAciklamaUst.Name = "lblAciklamaUst";
            lblAciklamaUst.Size = new Size(398, 17);
            lblAciklamaUst.TabIndex = 1;
            lblAciklamaUst.Text = "Yeni randevu ekleyin, mevcut randevuları güncelleyin veya silin.";
            // 
            // btnGeridon
            // 
            btnGeridon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGeridon.BackColor = Color.White;
            btnGeridon.FlatAppearance.BorderColor = Color.FromArgb(191, 112, 136);
            btnGeridon.FlatStyle = FlatStyle.Flat;
            btnGeridon.Location = new Point(1024, 24);
            btnGeridon.Name = "btnGeridon";
            btnGeridon.Size = new Size(128, 36);
            btnGeridon.TabIndex = 2;
            btnGeridon.Text = "Geri Dön";
            btnGeridon.UseVisualStyleBackColor = false;
            btnGeridon.Click += btnGeridon_Click;
            // 
            // grpRandevuBilgileri
            // 
            grpRandevuBilgileri.BackColor = Color.White;
            grpRandevuBilgileri.Controls.Add(lblMusteri);
            grpRandevuBilgileri.Controls.Add(cmbMusteri);
            grpRandevuBilgileri.Controls.Add(lblPersonel);
            grpRandevuBilgileri.Controls.Add(cmbPersonel);
            grpRandevuBilgileri.Controls.Add(lblHizmet);
            grpRandevuBilgileri.Controls.Add(cmbHizmet);
            grpRandevuBilgileri.Controls.Add(lblSure);
            grpRandevuBilgileri.Controls.Add(txtSure);
            grpRandevuBilgileri.Controls.Add(lblFiyat);
            grpRandevuBilgileri.Controls.Add(txtFiyat);
            grpRandevuBilgileri.Controls.Add(lblAciklama);
            grpRandevuBilgileri.Controls.Add(txtAciklama);
            grpRandevuBilgileri.Controls.Add(lblTarih);
            grpRandevuBilgileri.Controls.Add(dtpTarih);
            grpRandevuBilgileri.Controls.Add(lblSaat);
            grpRandevuBilgileri.Controls.Add(dtpSaat);
            grpRandevuBilgileri.Controls.Add(lblDurum);
            grpRandevuBilgileri.Controls.Add(cmbDurum);
            grpRandevuBilgileri.Controls.Add(lblNotlar);
            grpRandevuBilgileri.Controls.Add(txtNotlar);
            grpRandevuBilgileri.Controls.Add(grpPersonelBilgileri);
            grpRandevuBilgileri.Controls.Add(btnKaydet);
            grpRandevuBilgileri.Controls.Add(btnGucelle);
            grpRandevuBilgileri.Controls.Add(btnSil);
            grpRandevuBilgileri.Controls.Add(btnTemizle);
            grpRandevuBilgileri.Font = new Font("Segoe UI", 9.5F);
            grpRandevuBilgileri.ForeColor = Color.FromArgb(58, 47, 53);
            grpRandevuBilgileri.Location = new Point(24, 92);
            grpRandevuBilgileri.Name = "grpRandevuBilgileri";
            grpRandevuBilgileri.Size = new Size(556, 564);
            grpRandevuBilgileri.TabIndex = 3;
            grpRandevuBilgileri.TabStop = false;
            grpRandevuBilgileri.Text = "Randevu Bilgileri";
            // 
            // lblMusteri
            // 
            lblMusteri.AutoSize = true;
            lblMusteri.Location = new Point(20, 32);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(58, 17);
            lblMusteri.TabIndex = 0;
            lblMusteri.Text = "Müşteri *";
            // 
            // cmbMusteri
            // 
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(20, 50);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(250, 25);
            cmbMusteri.TabIndex = 1;
            cmbMusteri.SelectedIndexChanged += cmbMusteri_SelectedIndexChanged;
            // 
            // lblPersonel
            // 
            lblPersonel.AutoSize = true;
            lblPersonel.Location = new Point(286, 32);
            lblPersonel.Name = "lblPersonel";
            lblPersonel.Size = new Size(65, 17);
            lblPersonel.TabIndex = 2;
            lblPersonel.Text = "Personel *";
            // 
            // cmbPersonel
            // 
            cmbPersonel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonel.FormattingEnabled = true;
            cmbPersonel.Location = new Point(286, 50);
            cmbPersonel.Name = "cmbPersonel";
            cmbPersonel.Size = new Size(250, 25);
            cmbPersonel.TabIndex = 3;
            cmbPersonel.SelectedIndexChanged += cmbPersonel_SelectedIndexChanged;
            // 
            // lblHizmet
            // 
            lblHizmet.AutoSize = true;
            lblHizmet.Location = new Point(20, 92);
            lblHizmet.Name = "lblHizmet";
            lblHizmet.Size = new Size(54, 17);
            lblHizmet.TabIndex = 4;
            lblHizmet.Text = "Hizmet";
            // 
            // cmbHizmet
            // 
            cmbHizmet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmet.FormattingEnabled = true;
            cmbHizmet.Location = new Point(20, 110);
            cmbHizmet.Name = "cmbHizmet";
            cmbHizmet.Size = new Size(516, 25);
            cmbHizmet.TabIndex = 5;
            cmbHizmet.SelectedIndexChanged += cmbHizmet_SelectedIndexChanged;
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Location = new Point(20, 152);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(63, 17);
            lblSure.TabIndex = 6;
            lblSure.Text = "Süre (dk)";
            // 
            // txtSure
            // 
            txtSure.BackColor = Color.FromArgb(253, 246, 249);
            txtSure.Location = new Point(20, 170);
            txtSure.Name = "txtSure";
            txtSure.BorderStyle = BorderStyle.FixedSingle;
            txtSure.ReadOnly = true;
            txtSure.Size = new Size(100, 24);
            txtSure.TabIndex = 7;
            txtSure.TabStop = false;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(134, 152);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(57, 17);
            lblFiyat.TabIndex = 8;
            lblFiyat.Text = "Fiyat (TL)";
            // 
            // txtFiyat
            // 
            txtFiyat.BackColor = Color.FromArgb(253, 246, 249);
            txtFiyat.Location = new Point(134, 170);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.BorderStyle = BorderStyle.FixedSingle;
            txtFiyat.ReadOnly = true;
            txtFiyat.Size = new Size(110, 24);
            txtFiyat.TabIndex = 9;
            txtFiyat.TabStop = false;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(258, 152);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(61, 17);
            lblAciklama.TabIndex = 10;
            lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            txtAciklama.BackColor = Color.FromArgb(253, 246, 249);
            txtAciklama.Location = new Point(258, 170);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.BorderStyle = BorderStyle.FixedSingle;
            txtAciklama.ReadOnly = true;
            txtAciklama.Size = new Size(278, 24);
            txtAciklama.TabIndex = 11;
            txtAciklama.TabStop = false;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(20, 210);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(89, 17);
            lblTarih.TabIndex = 12;
            lblTarih.Text = "Randevu Tarihi";
            // 
            // dtpTarih
            // 
            dtpTarih.CustomFormat = "dd.MM.yyyy";
            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.Location = new Point(20, 228);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(150, 24);
            dtpTarih.TabIndex = 13;
            // 
            // lblSaat
            // 
            lblSaat.AutoSize = true;
            lblSaat.Location = new Point(184, 210);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(33, 17);
            lblSaat.TabIndex = 14;
            lblSaat.Text = "Saat";
            // 
            // dtpSaat
            // 
            dtpSaat.CustomFormat = "HH:mm";
            dtpSaat.Format = DateTimePickerFormat.Custom;
            dtpSaat.Location = new Point(184, 228);
            dtpSaat.Name = "dtpSaat";
            dtpSaat.ShowUpDown = true;
            dtpSaat.Size = new Size(100, 24);
            dtpSaat.TabIndex = 15;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(298, 210);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(48, 17);
            lblDurum.TabIndex = 16;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Items.AddRange(new object[] { "Bekliyor", "Onaylandı", "Tamamlandı", "İptal Edildi" });
            cmbDurum.Location = new Point(298, 228);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(238, 25);
            cmbDurum.TabIndex = 17;
            // 
            // lblNotlar
            // 
            lblNotlar.AutoSize = true;
            lblNotlar.Location = new Point(20, 266);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Size = new Size(77, 17);
            lblNotlar.TabIndex = 18;
            lblNotlar.Text = "Notlar (isteğe bağlı)";
            // 
            // txtNotlar
            // 
            txtNotlar.Location = new Point(20, 284);
            txtNotlar.MaxLength = 250;
            txtNotlar.Multiline = true;
            txtNotlar.Name = "txtNotlar";
            txtNotlar.BorderStyle = BorderStyle.FixedSingle;
            txtNotlar.ScrollBars = ScrollBars.Vertical;
            txtNotlar.Size = new Size(516, 54);
            txtNotlar.TabIndex = 19;
            // 
            // grpPersonelBilgileri
            // 
            grpPersonelBilgileri.Controls.Add(lblAdSoyad);
            grpPersonelBilgileri.Controls.Add(txtAdSoyad);
            grpPersonelBilgileri.Controls.Add(lblTelefon);
            grpPersonelBilgileri.Controls.Add(txtTelefon);
            grpPersonelBilgileri.Controls.Add(lblGorev);
            grpPersonelBilgileri.Controls.Add(txtPersonelGorev);
            grpPersonelBilgileri.Controls.Add(lblAktif);
            grpPersonelBilgileri.Controls.Add(txtAktifMi);
            grpPersonelBilgileri.ForeColor = Color.FromArgb(146, 74, 97);
            grpPersonelBilgileri.Location = new Point(20, 354);
            grpPersonelBilgileri.Name = "grpPersonelBilgileri";
            grpPersonelBilgileri.Size = new Size(516, 102);
            grpPersonelBilgileri.TabIndex = 20;
            grpPersonelBilgileri.TabStop = false;
            grpPersonelBilgileri.Text = "Personel Bilgileri";
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.ForeColor = Color.FromArgb(128, 112, 119);
            lblAdSoyad.Location = new Point(12, 22);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(57, 17);
            lblAdSoyad.TabIndex = 0;
            lblAdSoyad.Text = "Ad Soyad";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.BackColor = Color.FromArgb(253, 246, 249);
            txtAdSoyad.Location = new Point(12, 42);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtAdSoyad.ReadOnly = true;
            txtAdSoyad.Size = new Size(136, 24);
            txtAdSoyad.TabIndex = 1;
            txtAdSoyad.TabStop = false;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.ForeColor = Color.FromArgb(128, 112, 119);
            lblTelefon.Location = new Point(160, 22);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(50, 17);
            lblTelefon.TabIndex = 2;
            lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            txtTelefon.BackColor = Color.FromArgb(253, 246, 249);
            txtTelefon.Location = new Point(160, 42);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.BorderStyle = BorderStyle.FixedSingle;
            txtTelefon.ReadOnly = true;
            txtTelefon.Size = new Size(106, 24);
            txtTelefon.TabIndex = 3;
            txtTelefon.TabStop = false;
            // 
            // lblGorev
            // 
            lblGorev.AutoSize = true;
            lblGorev.ForeColor = Color.FromArgb(128, 112, 119);
            lblGorev.Location = new Point(278, 22);
            lblGorev.Name = "lblGorev";
            lblGorev.Size = new Size(41, 17);
            lblGorev.TabIndex = 4;
            lblGorev.Text = "Görev";
            // 
            // txtPersonelGorev
            // 
            txtPersonelGorev.BackColor = Color.FromArgb(253, 246, 249);
            txtPersonelGorev.Location = new Point(278, 42);
            txtPersonelGorev.Name = "txtPersonelGorev";
            txtPersonelGorev.BorderStyle = BorderStyle.FixedSingle;
            txtPersonelGorev.ReadOnly = true;
            txtPersonelGorev.Size = new Size(112, 24);
            txtPersonelGorev.TabIndex = 5;
            txtPersonelGorev.TabStop = false;
            // 
            // lblAktif
            // 
            lblAktif.AutoSize = true;
            lblAktif.ForeColor = Color.FromArgb(128, 112, 119);
            lblAktif.Location = new Point(402, 22);
            lblAktif.Name = "lblAktif";
            lblAktif.Size = new Size(58, 17);
            lblAktif.TabIndex = 6;
            lblAktif.Text = "Aktif mi?";
            // 
            // txtAktifMi
            // 
            txtAktifMi.BackColor = Color.FromArgb(253, 246, 249);
            txtAktifMi.Location = new Point(402, 42);
            txtAktifMi.Name = "txtAktifMi";
            txtAktifMi.BorderStyle = BorderStyle.FixedSingle;
            txtAktifMi.ReadOnly = true;
            txtAktifMi.Size = new Size(96, 24);
            txtAktifMi.TabIndex = 7;
            txtAktifMi.TabStop = false;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(191, 112, 136);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(20, 482);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 38);
            btnKaydet.TabIndex = 21;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGucelle
            // 
            btnGucelle.BackColor = Color.FromArgb(250, 226, 234);
            btnGucelle.FlatAppearance.BorderSize = 0;
            btnGucelle.FlatStyle = FlatStyle.Flat;
            btnGucelle.ForeColor = Color.FromArgb(146, 74, 97);
            btnGucelle.Location = new Point(138, 482);
            btnGucelle.Name = "btnGucelle";
            btnGucelle.Size = new Size(110, 38);
            btnGucelle.TabIndex = 22;
            btnGucelle.Text = "Güncelle";
            btnGucelle.UseVisualStyleBackColor = false;
            btnGucelle.Click += btnGucelle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(251, 234, 232);
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.FromArgb(180, 83, 79);
            btnSil.Location = new Point(256, 482);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(90, 38);
            btnSil.TabIndex = 23;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.White;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(191, 112, 136);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.ForeColor = Color.FromArgb(146, 74, 97);
            btnTemizle.Location = new Point(354, 482);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 38);
            btnTemizle.TabIndex = 24;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // grpRandevuListesi
            // 
            grpRandevuListesi.BackColor = Color.White;
            grpRandevuListesi.Controls.Add(rozetSayi);
            grpRandevuListesi.Controls.Add(btnYenile);
            grpRandevuListesi.Controls.Add(dgvRandevular);
            grpRandevuListesi.Font = new Font("Segoe UI", 9.5F);
            grpRandevuListesi.ForeColor = Color.FromArgb(58, 47, 53);
            grpRandevuListesi.Location = new Point(600, 92);
            grpRandevuListesi.Name = "grpRandevuListesi";
            grpRandevuListesi.Size = new Size(556, 564);
            grpRandevuListesi.TabIndex = 4;
            grpRandevuListesi.TabStop = false;
            grpRandevuListesi.Text = "Randevu Listesi";
            // 
            // rozetSayi
            // 
            rozetSayi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rozetSayi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rozetSayi.ForeColor = Color.FromArgb(146, 74, 97);
            rozetSayi.Location = new Point(348, 20);
            rozetSayi.Name = "rozetSayi";
            rozetSayi.Size = new Size(94, 20);
            rozetSayi.TabIndex = 1;
            rozetSayi.Text = "0 kayıt";
            rozetSayi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnYenile
            // 
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.BackColor = Color.FromArgb(250, 226, 234);
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.ForeColor = Color.FromArgb(146, 74, 97);
            btnYenile.Location = new Point(450, 16);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(90, 28);
            btnYenile.TabIndex = 2;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // dgvRandevular
            // 
            dgvRandevular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRandevular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRandevular.Location = new Point(14, 56);
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.Size = new Size(528, 492);
            dgvRandevular.TabIndex = 3;
            dgvRandevular.CellClick += dgvRandevular_CellClick;
            dgvRandevular.CellFormatting += dgvRandevular_CellFormatting;
            // 
            // FrmRandevu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 243, 246);
            ClientSize = new Size(1180, 680);
            Controls.Add(grpRandevuListesi);
            Controls.Add(grpRandevuBilgileri);
            Controls.Add(btnGeridon);
            Controls.Add(lblAciklamaUst);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmRandevu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Randevu İşlemleri - Güzellik Salonu";
            Load += FrmRandevu_Load;
            grpRandevuBilgileri.ResumeLayout(false);
            grpRandevuBilgileri.PerformLayout();
            grpPersonelBilgileri.ResumeLayout(false);
            grpPersonelBilgileri.PerformLayout();
            grpRandevuListesi.ResumeLayout(false);
            grpRandevuListesi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpRandevuBilgileri;
        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblPersonel;
        private ComboBox cmbPersonel;
        private Label lblHizmet;
        private ComboBox cmbHizmet;
        private Label lblSure;
        private TextBox txtSure;
        private Label lblFiyat;
        private TextBox txtFiyat;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblSaat;
        private DateTimePicker dtpSaat;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Label lblNotlar;
        private TextBox txtNotlar;
        private GroupBox grpPersonelBilgileri;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblGorev;
        private TextBox txtPersonelGorev;
        private Label lblAktif;
        private TextBox txtAktifMi;
        private Button btnKaydet;
        private Button btnGucelle;
        private Button btnSil;
        private Button btnTemizle;
        private GroupBox grpRandevuListesi;
        private Label rozetSayi;
        private Button btnYenile;
        private DataGridView dgvRandevular;
        private Label lblBaslik;
        private Label lblAciklamaUst;
        private Button btnGeridon;
    }
}
