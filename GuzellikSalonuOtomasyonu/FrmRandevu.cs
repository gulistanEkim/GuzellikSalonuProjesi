using System.Data;
using Microsoft.Data.SqlClient;

namespace GuzellikSalonuOtomasyonu
{
    public partial class FrmRandevu : Form
    {
        private const string BaglantiAdresi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=GuzellikSalonuDB;Integrated Security=True;TrustServerCertificate=True";

      
        private int _seciliRandevuID;

        public FrmRandevu()
        {
            InitializeComponent();
            Tema.DuvarKagidiUygula(this);
        }

        private void FrmRandevu_Load(object sender, EventArgs e)
        {
            PersonelleriGetir();
            HizmetleriGetir();
            MusterileriDoldur();
            RandevulariGetir();
        }

        private void MusterileriDoldur()
        {
            DataTable dt = TabloGetir("dbo.MusterileriListele");

           
            dt.Columns.Add("MusteriAdi", typeof(string));
            foreach (DataRow satir in dt.Rows)
                satir["MusteriAdi"] = (satir["Ad"].ToString() + " " + satir["Soyad"].ToString()).Trim();

            cmbMusteri.BeginUpdate();
            cmbMusteri.DisplayMember = "MusteriAdi";
            cmbMusteri.ValueMember = "MusteriID";
            cmbMusteri.DataSource = dt;
            cmbMusteri.SelectedIndex = -1;
            cmbMusteri.EndUpdate();
        }

        private void PersonelleriGetir()
        {
            DataTable dt = TabloGetir("dbo.PersonelleriListele");

            dt.Columns.Add("PersonelAdiSoyadi", typeof(string));
            foreach (DataRow satir in dt.Rows)
                satir["PersonelAdiSoyadi"] = (satir["Ad"].ToString() + " " + satir["Soyad"].ToString()).Trim();

            cmbPersonel.DisplayMember = "PersonelAdiSoyadi";
            cmbPersonel.ValueMember = "Personel_ID";
            cmbPersonel.DataSource = dt;
            cmbPersonel.SelectedIndex = -1;
        }

        private void HizmetleriGetir()
        {
            DataTable dt = TabloGetir("dbo.HizmetleriListele");

            cmbHizmet.DisplayMember = "Hizmet_adı";
            cmbHizmet.ValueMember = "Hizmet_ID";
            cmbHizmet.DataSource = dt;
            cmbHizmet.SelectedIndex = -1;
        }

        private DataTable TabloGetir(string spAdi)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
            using (SqlCommand komut = new SqlCommand(spAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

       
        private void RandevulariGetir()
        {
            try
            {
                using SqlConnection baglanti = new SqlConnection(BaglantiAdresi);
                using SqlCommand komut = new SqlCommand("dbo.RandevulariListele", baglanti)
                {
                    CommandType = CommandType.StoredProcedure
                };

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataTable musteriTablosu = cmbMusteri.DataSource as DataTable;
                DataTable personelTablosu = cmbPersonel.DataSource as DataTable;

                dt.Columns.Add("MusteriAdi", typeof(string));
                dt.Columns.Add("PersonelAdi", typeof(string));

                foreach (DataRow satir in dt.Rows)
                {
                    int musteriId = Convert.ToInt32(satir["Musteri_ID"]);
                    int personelId = Convert.ToInt32(satir["Personel_ID"]);

                    satir["MusteriAdi"] = MusteriAdiBul(musteriTablosu, musteriId);
                    satir["PersonelAdi"] = PersonelAdiBul(personelTablosu, personelId);
                }

                dgvRandevular.DataSource = dt;
                RandevuGridKolonlari();
                _seciliRandevuID = 0; 
                rozetSayi.Text = $"{dt.Rows.Count} kayıt";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Randevular yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string MusteriAdiBul(DataTable tablo, int musteriId)
        {
            if (tablo != null)
            {
                foreach (DataRow satir in tablo.Rows)
                {
                    if (Convert.ToInt32(satir["MusteriID"]) == musteriId)
                        return (satir["Ad"].ToString() + " " + satir["Soyad"].ToString()).Trim();
                }
            }
            return "#" + musteriId;
        }

        private static string PersonelAdiBul(DataTable tablo, int personelId)
        {
            if (tablo != null)
            {
                foreach (DataRow satir in tablo.Rows)
                {
                    if (Convert.ToInt32(satir["Personel_ID"]) == personelId)
                        return (satir["Ad"].ToString() + " " + satir["Soyad"].ToString()).Trim();
                }
            }
            return "#" + personelId;
        }

       
        private void RandevuGridKolonlari()
        {
            Tema.GridStili(dgvRandevular);
            Tema.GridBicimlendir(dgvRandevular);

            foreach (string gizli in new[] { "Randevu_ID", "Musteri_ID", "Personel_ID" })
            {
                DataGridViewColumn gizliKolon = dgvRandevular.Columns[gizli];
                if (gizliKolon != null)
                    gizliKolon.Visible = false;
            }

            SutunDuzelt("MusteriAdi", "Müşteri", 21, 0);
            SutunDuzelt("PersonelAdi", "Personel", 21, 1);
            SutunDuzelt("Randevu_tarihi", "Tarih & Saat", 26, 2);
            SutunDuzelt("Durum", "Durum", 18, 3);
            SutunDuzelt("Notlar", "Notlar", 20, 4);

            DataGridViewColumn tarih = dgvRandevular.Columns["Randevu_tarihi"];
            if (tarih != null)
                tarih.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }

        private void SutunDuzelt(string ad, string baslik, int agirlik, int sira)
        {
            DataGridViewColumn kolon = dgvRandevular.Columns[ad];
            if (kolon == null)
                return;

            kolon.HeaderText = baslik;
            kolon.FillWeight = agirlik;
            kolon.DisplayIndex = sira;
        }

        
        private int SeciliMusteriId()
        {
            DataRowView satir = cmbMusteri.SelectedItem as DataRowView;
            if (satir == null)
                return 0;

            return Convert.ToInt32(satir["MusteriID"]);
        }

        private int SeciliPersonelId()
        {
            DataRowView satir = cmbPersonel.SelectedItem as DataRowView;
            if (satir == null)
                return 0;

            return Convert.ToInt32(satir["Personel_ID"]);
        }

        private string SeciliDurum()
        {
            if (cmbDurum.SelectedItem == null)
                return "";

            return Convert.ToString(cmbDurum.SelectedItem).Trim();
        }

        private void cmbHizmet_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView satir = cmbHizmet.SelectedItem as DataRowView;
            if (satir == null)
            {
                txtAciklama.Clear();
                txtSure.Clear();
                txtFiyat.Clear();
                return;
            }

            txtAciklama.Text = Convert.ToString(satir["Aciklama"]);
            txtSure.Text = Convert.ToString(satir["Sure(dakika)"]);
            txtFiyat.Text = Convert.ToString(satir["Fiyat"]);
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cmbPersonel_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            DataRowView satir = cmbPersonel.SelectedItem as DataRowView;
            if (satir == null)
            {
                txtAdSoyad.Clear();
                txtTelefon.Clear();
                txtPersonelGorev.Clear();
                txtAktifMi.Clear();
                return;
            }

            txtAdSoyad.Text = (Convert.ToString(satir["Ad"]) + " " + Convert.ToString(satir["Soyad"])).Trim();
            txtTelefon.Text = Convert.ToString(satir["Telefon"]).Trim();
            txtPersonelGorev.Text = Convert.ToString(satir["Gorev"]);

            object aktif = satir["Aktif_mi"];
            if (aktif == null || aktif == DBNull.Value || !Convert.ToBoolean(aktif))
                txtAktifMi.Text = "Hayır";
            else
                txtAktifMi.Text = "Evet";
        }

        
        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvRandevular.Rows[e.RowIndex];

            object randevuDegeri = satir.Cells["Randevu_ID"].Value;
            if (randevuDegeri != null && randevuDegeri != DBNull.Value)
                _seciliRandevuID = Convert.ToInt32(randevuDegeri);

            object musteriDegeri = satir.Cells["Musteri_ID"].Value;
            if (musteriDegeri != null && musteriDegeri != DBNull.Value)
                cmbMusteri.SelectedValue = Convert.ToInt32(musteriDegeri);

            object personelDegeri = satir.Cells["Personel_ID"].Value;
            if (personelDegeri != null && personelDegeri != DBNull.Value)
                cmbPersonel.SelectedValue = Convert.ToInt32(personelDegeri);

            object tarihDegeri = satir.Cells["Randevu_tarihi"].Value;
            if (tarihDegeri != null && tarihDegeri != DBNull.Value)
            {
                DateTime randevuTarihi = Convert.ToDateTime(tarihDegeri);
                dtpTarih.Value = randevuTarihi;
                dtpSaat.Value = randevuTarihi;
            }

            string durum = DurumNormallestir(Convert.ToString(satir.Cells["Durum"].Value));
            cmbDurum.SelectedIndex = cmbDurum.Items.IndexOf(durum);

            txtNotlar.Text = Convert.ToString(satir.Cells["Notlar"].Value);
        }

        private void dgvRandevular_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvRandevular.Columns[e.ColumnIndex].Name != "Durum")
                return;

            string durum = DurumNormallestir(Convert.ToString(e.Value));
            if (durum.Length == 0)
                return;

            Color arkaRenk;
            Color yaziRenk;
            if (durum == "Bekliyor")
            {
                arkaRenk = Tema.UyariAcik;
                yaziRenk = Tema.Uyari;
            }
            else if (durum == "Onaylandı")
            {
                arkaRenk = Tema.BilgiAcik;
                yaziRenk = Tema.Bilgi;
            }
            else if (durum == "Tamamlandı")
            {
                arkaRenk = Tema.BasariAcik;
                yaziRenk = Tema.Basari;
            }
            else if (durum == "İptal Edildi")
            {
                arkaRenk = Tema.TehlikeAcik;
                yaziRenk = Tema.Tehlike;
            }
            else
            {
                arkaRenk = Tema.VurguAcik;
                yaziRenk = Tema.VurguKoyu;
            }

            e.Value = durum;
            e.FormattingApplied = true;
            e.CellStyle.BackColor = arkaRenk;
            e.CellStyle.ForeColor = yaziRenk;
            e.CellStyle.SelectionBackColor = arkaRenk;
            e.CellStyle.SelectionForeColor = yaziRenk;
            e.CellStyle.Font = Tema.Govde(9F, FontStyle.Bold);
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        
        private static string DurumNormallestir(string ham)
        {
            string d = ham.Trim();
            if (d.Length == 0)
                return "";

           
            if (char.IsDigit(d[0]))
            {
                int nokta = d.IndexOf('.');
                if (nokta >= 0)
                    d = d.Substring(nokta + 1).Trim();
            }

            if (d.StartsWith("İptal", StringComparison.OrdinalIgnoreCase) ||
                d.StartsWith("Iptal", StringComparison.OrdinalIgnoreCase))
                return "İptal Edildi";
            if (d.StartsWith("Bekle", StringComparison.OrdinalIgnoreCase))
                return "Bekliyor";
            if (d.StartsWith("Onay", StringComparison.OrdinalIgnoreCase))
                return "Onaylandı";
            if (d.StartsWith("Tamam", StringComparison.OrdinalIgnoreCase))
                return "Tamamlandı";

            return d;
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RandevulariGetir();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            int musteriId = SeciliMusteriId();
            int personelId = SeciliPersonelId();

            if (musteriId <= 0 || personelId <= 0)
            {
                MessageBox.Show("Lütfen müşteri ve personel seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string durum = SeciliDurum();
            if (durum.Length == 0)
                durum = "Bekliyor";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                using (SqlCommand komut = new SqlCommand("dbo.RandevuEkle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.Add("@Musteri_ID", SqlDbType.Int).Value = musteriId;
                    komut.Parameters.Add("@Personel_ID", SqlDbType.Int).Value = personelId;
                    komut.Parameters.Add("@Randevu_tarihi", SqlDbType.DateTime).Value =
                        dtpTarih.Value.Date + dtpSaat.Value.TimeOfDay;
                    komut.Parameters.Add("@Durum", SqlDbType.NVarChar, 50).Value = durum;
                    komut.Parameters.Add("@Notlar", SqlDbType.NVarChar, 250).Value =
                        string.IsNullOrWhiteSpace(txtNotlar.Text)
                            ? (object)DBNull.Value
                            : txtNotlar.Text.Trim();

                    baglanti.Open();
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Randevu başarıyla kaydedildi.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RandevulariGetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGucelle_Click(object sender, EventArgs e)
        {
            if (_seciliRandevuID <= 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek randevuyu seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int randevuID = _seciliRandevuID;

            int musteriId = SeciliMusteriId();
            int personelId = SeciliPersonelId();

            if (musteriId <= 0 || personelId <= 0)
            {
                MessageBox.Show("Lütfen müşteri ve personel seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string durum = SeciliDurum();
            if (durum.Length == 0)
            {
                MessageBox.Show("Lütfen randevu durumunu seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                using (SqlCommand komut = new SqlCommand("dbo.RandevuGuncelle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.Add("@Randevu_ID", SqlDbType.Int).Value = randevuID;
                    komut.Parameters.Add("@Musteri_ID", SqlDbType.Int).Value = musteriId;
                    komut.Parameters.Add("@Personel_ID", SqlDbType.Int).Value = personelId;
                    komut.Parameters.Add("@Randevu_tarihi", SqlDbType.DateTime).Value =
                        dtpTarih.Value.Date + dtpSaat.Value.TimeOfDay;
                    komut.Parameters.Add("@Durum", SqlDbType.NVarChar, 50).Value = durum;
                    komut.Parameters.Add("@Notlar", SqlDbType.NVarChar, 250).Value =
                        string.IsNullOrWhiteSpace(txtNotlar.Text)
                            ? (object)DBNull.Value
                            : txtNotlar.Text.Trim();

                    baglanti.Open();
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Randevu güncellendi.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RandevulariGetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliRandevuID <= 0)
            {
                MessageBox.Show("Lütfen listeden silinecek randevuyu seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int randevuID = _seciliRandevuID;

            DialogResult cevap = MessageBox.Show(
                "Seçili randevuyu silmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                using (SqlCommand komut = new SqlCommand("dbo.RandevuSil", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.Add("@Randevu_ID", SqlDbType.Int).Value = randevuID;

                    baglanti.Open();
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Randevu silindi.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RandevulariGetir(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
           
            cmbMusteri.SelectedIndex = -1;
            cmbPersonel.SelectedIndex = -1;
            cmbHizmet.SelectedIndex = -1;
            cmbDurum.SelectedIndex = -1;

            dtpTarih.Value = DateTime.Now;
            dtpSaat.Value = DateTime.Now;

            txtNotlar.Clear();

          
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtAktifMi.Clear();
            txtPersonelGorev.Clear();

           
            txtAciklama.Clear();
            txtSure.Clear();
            txtFiyat.Clear();

            dgvRandevular.ClearSelection();
            _seciliRandevuID = 0;
        }

        private void btnGeridon_Click(object sender, EventArgs e)
        {
           
            Close();
        }
    }
}
