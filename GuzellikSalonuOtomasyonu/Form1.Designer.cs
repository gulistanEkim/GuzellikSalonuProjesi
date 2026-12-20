using System.Drawing;
using System.Windows.Forms;

namespace GuzellikSalonuOtomasyonu
{
    partial class Form1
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

        /// <summary>
        ///  Ana sayfa: solda diğer ekranlara erişim menüsü, sağda müşteri kayıt alanı.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            lblMenuBaslik = new Label();
            lblMenuAlt = new Label();
            btnMusteriKayit = new Button();
            btnMuslerileriListele = new Button();
            btnRandevular = new Button();
            btnRaporlar = new Button();
            btnKayitlar = new Button();
            grpKisisel = new GroupBox();
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblZorunlu = new Label();
            btnKaydet = new Button();
            btnTemizle = new Button();
            pnlMenu.SuspendLayout();
            grpKisisel.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(252, 234, 241);
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(lblMenuBaslik);
            pnlMenu.Controls.Add(lblMenuAlt);
            pnlMenu.Controls.Add(btnMusteriKayit);
            pnlMenu.Controls.Add(btnMuslerileriListele);
            pnlMenu.Controls.Add(btnRandevular);
            pnlMenu.Controls.Add(btnRaporlar);
            pnlMenu.Controls.Add(btnKayitlar);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(204, 440);
            pnlMenu.TabIndex = 0;
            // 
            // lblMenuBaslik
            // 
            lblMenuBaslik.AutoSize = true;
            lblMenuBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMenuBaslik.ForeColor = Color.FromArgb(146, 74, 97);
            lblMenuBaslik.Location = new Point(20, 28);
            lblMenuBaslik.Name = "lblMenuBaslik";
            lblMenuBaslik.Size = new Size(139, 23);
            lblMenuBaslik.TabIndex = 0;
            lblMenuBaslik.Text = "Güzellik Salonu";
            // 
            // lblMenuAlt
            // 
            lblMenuAlt.AutoSize = true;
            lblMenuAlt.Font = new Font("Segoe UI", 8F);
            lblMenuAlt.ForeColor = Color.FromArgb(128, 112, 119);
            lblMenuAlt.Location = new Point(21, 56);
            lblMenuAlt.Name = "lblMenuAlt";
            lblMenuAlt.Size = new Size(157, 13);
            lblMenuAlt.TabIndex = 1;
            lblMenuAlt.Text = "Randevu ve Yönetim Sistemi";
            // 
            // btnMusteriKayit
            // 
            btnMusteriKayit.BackColor = Color.FromArgb(191, 112, 136);
            btnMusteriKayit.Cursor = Cursors.Hand;
            btnMusteriKayit.FlatAppearance.BorderSize = 0;
            btnMusteriKayit.FlatStyle = FlatStyle.Flat;
            btnMusteriKayit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMusteriKayit.ForeColor = Color.White;
            btnMusteriKayit.Location = new Point(18, 104);
            btnMusteriKayit.Name = "btnMusteriKayit";
            btnMusteriKayit.Padding = new Padding(12, 0, 0, 0);
            btnMusteriKayit.Size = new Size(168, 38);
            btnMusteriKayit.TabIndex = 2;
            btnMusteriKayit.Text = "Müşteri Kayıt";
            btnMusteriKayit.TextAlign = ContentAlignment.MiddleLeft;
            btnMusteriKayit.UseVisualStyleBackColor = false;
            btnMusteriKayit.Click += btnMusteriKayit_Click;
            // 
            // btnMuslerileriListele
            // 
            btnMuslerileriListele.BackColor = Color.FromArgb(252, 234, 241);
            btnMuslerileriListele.Cursor = Cursors.Hand;
            btnMuslerileriListele.FlatAppearance.BorderSize = 0;
            btnMuslerileriListele.FlatStyle = FlatStyle.Flat;
            btnMuslerileriListele.Font = new Font("Segoe UI", 9.5F);
            btnMuslerileriListele.ForeColor = Color.FromArgb(58, 47, 53);
            btnMuslerileriListele.Location = new Point(18, 148);
            btnMuslerileriListele.Name = "btnMuslerileriListele";
            btnMuslerileriListele.Padding = new Padding(12, 0, 0, 0);
            btnMuslerileriListele.Size = new Size(168, 38);
            btnMuslerileriListele.TabIndex = 3;
            btnMuslerileriListele.Text = "Müşteri Listesi";
            btnMuslerileriListele.TextAlign = ContentAlignment.MiddleLeft;
            btnMuslerileriListele.UseVisualStyleBackColor = false;
            btnMuslerileriListele.Click += btnMuslerileriListele_Click;
            // 
            // btnRandevular
            // 
            btnRandevular.BackColor = Color.FromArgb(252, 234, 241);
            btnRandevular.Cursor = Cursors.Hand;
            btnRandevular.FlatAppearance.BorderSize = 0;
            btnRandevular.FlatStyle = FlatStyle.Flat;
            btnRandevular.Font = new Font("Segoe UI", 9.5F);
            btnRandevular.ForeColor = Color.FromArgb(58, 47, 53);
            btnRandevular.Location = new Point(18, 192);
            btnRandevular.Name = "btnRandevular";
            btnRandevular.Padding = new Padding(12, 0, 0, 0);
            btnRandevular.Size = new Size(168, 38);
            btnRandevular.TabIndex = 4;
            btnRandevular.Text = "Randevular";
            btnRandevular.TextAlign = ContentAlignment.MiddleLeft;
            btnRandevular.UseVisualStyleBackColor = false;
            btnRandevular.Click += btnRandevular_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.BackColor = Color.FromArgb(252, 234, 241);
            btnRaporlar.Cursor = Cursors.Hand;
            btnRaporlar.FlatAppearance.BorderSize = 0;
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.Font = new Font("Segoe UI", 9.5F);
            btnRaporlar.ForeColor = Color.FromArgb(58, 47, 53);
            btnRaporlar.Location = new Point(18, 236);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Padding = new Padding(12, 0, 0, 0);
            btnRaporlar.Size = new Size(168, 38);
            btnRaporlar.TabIndex = 5;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.TextAlign = ContentAlignment.MiddleLeft;
            btnRaporlar.UseVisualStyleBackColor = false;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // btnKayitlar
            // 
            btnKayitlar.BackColor = Color.FromArgb(252, 234, 241);
            btnKayitlar.Cursor = Cursors.Hand;
            btnKayitlar.FlatAppearance.BorderSize = 0;
            btnKayitlar.FlatStyle = FlatStyle.Flat;
            btnKayitlar.Font = new Font("Segoe UI", 9.5F);
            btnKayitlar.ForeColor = Color.FromArgb(58, 47, 53);
            btnKayitlar.Location = new Point(18, 280);
            btnKayitlar.Name = "btnKayitlar";
            btnKayitlar.Padding = new Padding(12, 0, 0, 0);
            btnKayitlar.Size = new Size(168, 38);
            btnKayitlar.TabIndex = 6;
            btnKayitlar.Text = "Kayıtlar";
            btnKayitlar.TextAlign = ContentAlignment.MiddleLeft;
            btnKayitlar.UseVisualStyleBackColor = false;
            btnKayitlar.Click += btnKayitlar_Click;
            // 
            // grpKisisel
            // 
            grpKisisel.BackColor = Color.White;
            grpKisisel.Controls.Add(lblAd);
            grpKisisel.Controls.Add(txtAd);
            grpKisisel.Controls.Add(lblSoyad);
            grpKisisel.Controls.Add(txtSoyad);
            grpKisisel.Controls.Add(lblTelefon);
            grpKisisel.Controls.Add(txtTelefon);
            grpKisisel.Controls.Add(lblEposta);
            grpKisisel.Controls.Add(txtEposta);
            grpKisisel.Controls.Add(lblZorunlu);
            grpKisisel.Controls.Add(btnKaydet);
            grpKisisel.Controls.Add(btnTemizle);
            grpKisisel.Font = new Font("Segoe UI", 9.5F);
            grpKisisel.ForeColor = Color.FromArgb(58, 47, 53);
            grpKisisel.Location = new Point(256, 50);
            grpKisisel.Name = "grpKisisel";
            grpKisisel.Size = new Size(632, 340);
            grpKisisel.TabIndex = 1;
            grpKisisel.TabStop = false;
            grpKisisel.Text = "Müşteri Kayıt";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(30, 44);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(33, 17);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad *";
            // 
            // txtAd
            // 
            txtAd.BackColor = Color.White;
            txtAd.BorderStyle = BorderStyle.FixedSingle;
            txtAd.ForeColor = Color.FromArgb(58, 47, 53);
            txtAd.Location = new Point(30, 68);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(270, 28);
            txtAd.TabIndex = 1;
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(330, 44);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(53, 17);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad *";
            // 
            // txtSoyad
            // 
            txtSoyad.BackColor = Color.White;
            txtSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtSoyad.ForeColor = Color.FromArgb(58, 47, 53);
            txtSoyad.Location = new Point(330, 68);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(270, 28);
            txtSoyad.TabIndex = 3;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(30, 116);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(117, 17);
            lblTelefon.TabIndex = 4;
            lblTelefon.Text = "Telefon (10 hane) *";
            // 
            // txtTelefon
            // 
            txtTelefon.BackColor = Color.White;
            txtTelefon.BorderStyle = BorderStyle.FixedSingle;
            txtTelefon.ForeColor = Color.FromArgb(58, 47, 53);
            txtTelefon.Location = new Point(30, 140);
            txtTelefon.MaxLength = 10;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(270, 28);
            txtTelefon.TabIndex = 5;
            // 
            // lblEposta
            // 
            lblEposta.AutoSize = true;
            lblEposta.Location = new Point(330, 116);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(133, 17);
            lblEposta.TabIndex = 6;
            lblEposta.Text = "E-posta (isteğe bağlı)";
            // 
            // txtEposta
            // 
            txtEposta.BackColor = Color.White;
            txtEposta.BorderStyle = BorderStyle.FixedSingle;
            txtEposta.ForeColor = Color.FromArgb(58, 47, 53);
            txtEposta.Location = new Point(330, 140);
            txtEposta.MaxLength = 50;
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(270, 28);
            txtEposta.TabIndex = 7;
            // 
            // lblZorunlu
            // 
            lblZorunlu.AutoSize = true;
            lblZorunlu.Font = new Font("Segoe UI", 8.5F);
            lblZorunlu.ForeColor = Color.FromArgb(128, 112, 119);
            lblZorunlu.Location = new Point(30, 190);
            lblZorunlu.Name = "lblZorunlu";
            lblZorunlu.Size = new Size(280, 15);
            lblZorunlu.TabIndex = 8;
            lblZorunlu.Text = "* işaretli alanların doldurulması zorunludur.";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(191, 112, 136);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(30, 236);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(170, 44);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.White;
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(191, 112, 136);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 10F);
            btnTemizle.ForeColor = Color.FromArgb(146, 74, 97);
            btnTemizle.Location = new Point(216, 236);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 44);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 243, 246);
            ClientSize = new Size(940, 440);
            Controls.Add(grpKisisel);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Güzellik Salonu - Müşteri Kayıt";
            Load += Form1_Load;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            grpKisisel.ResumeLayout(false);
            grpKisisel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblMenuBaslik;
        private Label lblMenuAlt;
        private Button btnMusteriKayit;
        private Button btnMuslerileriListele;
        private Button btnRandevular;
        private Button btnRaporlar;
        private Button btnKayitlar;
        private GroupBox grpKisisel;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblZorunlu;
        private Button btnKaydet;
        private Button btnTemizle;
    }
}
