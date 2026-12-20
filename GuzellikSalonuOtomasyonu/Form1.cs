using System.Data;
using Microsoft.Data.SqlClient;

namespace GuzellikSalonuOtomasyonu
{
    public partial class Form1 : Form
    {
        private const string BaglantiAdresi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=GuzellikSalonuDB;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
            Tema.DuvarKagidiUygula(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtAd.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) ||
                string.IsNullOrWhiteSpace(soyad) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen ad, soyad ve telefon alanlarını doldurun.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (string.IsNullOrWhiteSpace(ad)) txtAd.Focus();
                else if (string.IsNullOrWhiteSpace(soyad)) txtSoyad.Focus();
                else txtTelefon.Focus();
                return;
            }

            
            string telefon = RakamlariTemizle(txtTelefon.Text);
            if (telefon.Length != 10)
            {
                MessageBox.Show("Telefon numarası 10 haneli olmalıdır (örn. 5051234567).",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                txtTelefon.SelectAll();
                return;
            }

            if (eposta.Length > 0 &&
                (!eposta.Contains('@') || eposta.StartsWith('@') || eposta.EndsWith('@')))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin (örn. ad@ornek.com) veya alanı boş bırakın.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEposta.Focus();
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                using (SqlCommand komut = new SqlCommand("dbo.MusteriEkle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.Add("@Ad", SqlDbType.NVarChar, 50).Value = ad;
                    komut.Parameters.Add("@Soyad", SqlDbType.NVarChar, 50).Value = soyad;
                    komut.Parameters.Add("@Telefon", SqlDbType.NVarChar, 10).Value = telefon;
                    komut.Parameters.Add("@Eposta", SqlDbType.NVarChar, 50).Value =
                        eposta.Length == 0 ? (object)DBNull.Value : eposta;

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Müşteri başarıyla kaydedildi!",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AlanlariTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAd.Focus();
        }

        private static string RakamlariTemizle(string metin)
        {
            string sonuc = "";
            for (int i = 0; i < metin.Length; i++)
            {
                if (char.IsDigit(metin[i]))
                    sonuc = sonuc + metin[i];
            }
            return sonuc;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }

        private void btnMusteriKayit_Click(object sender, EventArgs e)
        {
            txtAd.Focus();
        }

        
        private void AltEkraniAc(Form ekran)
        {
            Hide();
            ekran.FormClosed += AltEkranKapandi;
            ekran.Show();
        }

        private void AltEkranKapandi(object sender, FormClosedEventArgs e)
        {
            Show();
            Activate();
        }

        private void btnMuslerileriListele_Click(object sender, EventArgs e)
        {
            AltEkraniAc(new FrmMusteriListesi());
        }

        private void btnRandevular_Click(object sender, EventArgs e)
        {
            AltEkraniAc(new FrmRandevu());
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            AltEkraniAc(new FrmRapor());
        }

        private void btnKayitlar_Click(object sender, EventArgs e)
        {
            AltEkraniAc(new FrmKayitlar());
        }
    }
}
