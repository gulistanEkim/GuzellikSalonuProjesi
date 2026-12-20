using System.Data;
using Microsoft.Data.SqlClient;

namespace GuzellikSalonuOtomasyonu
{
    public partial class FrmMusteriListesi : Form
    {
        private const string BaglantiAdresi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=GuzellikSalonuDB;Integrated Security=True;TrustServerCertificate=True";

        private DataTable _tablo;
        private int _seciliMusteriID;
        private bool _yukleniyor;

        public FrmMusteriListesi()
        {
            InitializeComponent();
            Tema.DuvarKagidiUygula(this);
        }

        private void FrmMusteriListesi_Load(object sender, EventArgs e)
        {
            MusterileriGetir();
        }

       
        private void MusterileriGetir()
        {
            try
            {
                using SqlConnection baglanti = new SqlConnection(BaglantiAdresi);
                using SqlCommand komut = new SqlCommand("dbo.MusterileriListele", baglanti)
                {
                    CommandType = CommandType.StoredProcedure
                };

                SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                _tablo = tablo;

                _yukleniyor = true;
                dgvMusteriler.DataSource = tablo;
                GridKolonlari();
                _yukleniyor = false;

                FiltreUygula();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GridKolonlari()
        {
            Tema.GridStili(dgvMusteriler);

            DataGridViewColumn idKolonu = dgvMusteriler.Columns["MusteriID"];
            if (idKolonu != null)
                idKolonu.Visible = false;

            AktifKolonuMetneCevir();

            SutunDuzelt("Ad", "Ad", 17, 0);
            SutunDuzelt("Soyad", "Soyad", 19, 1);
            SutunDuzelt("Telefon", "Telefon", 19, 2);
            SutunDuzelt("Eposta", "E-posta", 26, 3);
            SutunDuzelt("Kayıt_Tarihi", "Kayıt Tarihi", 17, 4);
            SutunDuzelt("Aktif_Mi", "Aktif", 10, 5);

            Tema.GridBicimlendir(dgvMusteriler);
        }

     
        private void AktifKolonuMetneCevir()
        {
            DataGridViewColumn eski = dgvMusteriler.Columns["Aktif_Mi"];
            if (eski == null || eski.ValueType != typeof(bool))
                return;

            DataGridViewTextBoxColumn yeni = new DataGridViewTextBoxColumn
            {
                Name = "Aktif_Mi",
                HeaderText = "Aktif",
                DataPropertyName = eski.DataPropertyName,
                ReadOnly = true,
                FillWeight = 10,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            yeni.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            yeni.DefaultCellStyle.Font = Tema.Govde(9F, FontStyle.Bold);

            dgvMusteriler.Columns.Remove(eski);
            dgvMusteriler.Columns.Add(yeni);
        }

        private void SutunDuzelt(string ad, string baslik, int agirlik, int sira)
        {
            DataGridViewColumn kolon = dgvMusteriler.Columns[ad];
            if (kolon == null)
                return;

            kolon.HeaderText = baslik;
            kolon.FillWeight = agirlik;
            kolon.DisplayIndex = sira;
        }

       
        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            FiltreUygula();
        }

        private void FiltreUygula()
        {
            if (_tablo == null || _yukleniyor)
                return;

            string ara = txtAra.Text.Trim();

            _yukleniyor = true;
            if (ara.Length == 0)
            {
                _tablo.DefaultView.RowFilter = "";
            }
            else
            {
                string guvenli = ara.Replace("'", "''")
                                    .Replace("[", "[[]")
                                    .Replace("%", "[%]")
                                    .Replace("*", "[*]");

                _tablo.DefaultView.RowFilter =
                    $"Ad LIKE '%{guvenli}%' OR Soyad LIKE '%{guvenli}%' " +
                    $"OR Telefon LIKE '%{guvenli}%' OR Eposta LIKE '%{guvenli}%' " +
                    $"OR (Ad + ' ' + Soyad) LIKE '%{guvenli}%'";
            }

            rozetSayi.Text = $"{_tablo.DefaultView.Count} kayıt";
            _yukleniyor = false;

            if (dgvMusteriler.Rows.Count > 0)
                IlkSatiriSec();
            else
                SecimiTemizle();
        }

        private void IlkSatiriSec()
        {
            if (dgvMusteriler.Rows.Count == 0)
                return;

            dgvMusteriler.ClearSelection();
            DataGridViewRow satir = dgvMusteriler.Rows[0];
            satir.Selected = true;

            foreach (DataGridViewCell hucre in satir.Cells)
            {
                if (hucre.Visible)
                {
                    dgvMusteriler.CurrentCell = hucre;
                    break;
                }
            }
        }

        private void SatirSec(int musteriId)
        {
            foreach (DataGridViewRow satir in dgvMusteriler.Rows)
            {
                object deger = satir.Cells["MusteriID"].Value;
                if (deger == null || deger == DBNull.Value)
                    continue;

                if (Convert.ToInt32(deger) == musteriId)
                {
                    dgvMusteriler.ClearSelection();
                    satir.Selected = true;
                    foreach (DataGridViewCell hucre in satir.Cells)
                    {
                        if (hucre.Visible)
                        {
                            dgvMusteriler.CurrentCell = hucre;
                            break;
                        }
                    }
                    return;
                }
            }
        }

        
        private void dgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor)
                return;

            DataGridViewRow satir = dgvMusteriler.CurrentRow;
            if (satir == null || !satir.Selected ||
                satir.Cells["MusteriID"].Value == null ||
                satir.Cells["MusteriID"].Value == DBNull.Value)
            {
                SecimiTemizle();
                return;
            }

            _seciliMusteriID = Convert.ToInt32(satir.Cells["MusteriID"].Value);

            txtAd.Text = Convert.ToString(satir.Cells["Ad"].Value);
            txtSoyad.Text = Convert.ToString(satir.Cells["Soyad"].Value);
            txtTelefon.Text = Convert.ToString(satir.Cells["Telefon"].Value);
            txtEposta.Text = Convert.ToString(satir.Cells["Eposta"].Value);

            string kayit = "—";
            object kayitDegeri = satir.Cells["Kayıt_Tarihi"].Value;
            if (kayitDegeri != null && kayitDegeri != DBNull.Value)
                kayit = Convert.ToDateTime(kayitDegeri).ToString("dd.MM.yyyy");

            string durum = "Belirtilmemiş";
            object aktifDeger = satir.Cells["Aktif_Mi"].Value;
            if (aktifDeger != null && aktifDeger != DBNull.Value)
            {
                if (Convert.ToBoolean(aktifDeger))
                    durum = "Aktif";
                else
                    durum = "Pasif";
            }

            lblKayitBilgi.Text = $"Müşteri No: {_seciliMusteriID}  •  Kayıt: {kayit}  •  Durum: {durum}";

            btnMusteriGuncelle.Enabled = true;
            btnMusteriSil.Enabled = true;
        }

        private void dgvMusteriler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvMusteriler.Columns[e.ColumnIndex].Name == "Aktif_Mi")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    bool aktif = Convert.ToBoolean(e.Value);
                    e.Value = aktif ? "Evet" : "Hayır";
                    e.CellStyle.ForeColor = aktif ? Tema.Basari : Tema.Tehlike;
                }
                else
                {
                    e.Value = "—";
                    e.CellStyle.ForeColor = Tema.Orta;
                }

                e.FormattingApplied = true;
                e.CellStyle.Font = Tema.Govde(9F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void SecimiTemizle()
        {
            _seciliMusteriID = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            lblKayitBilgi.Text = "Listeden bir müşteri seçin.";
            btnMusteriGuncelle.Enabled = false;
            btnMusteriSil.Enabled = false;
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

        
        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMusteriID <= 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz müşteriyi seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen ad, soyad ve telefon alanlarını doldurun.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            int musteriID = _seciliMusteriID;

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                using (SqlCommand komut = new SqlCommand("dbo.MusteriGuncelle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.Add("@MusteriID", SqlDbType.Int).Value = musteriID;
                    komut.Parameters.Add("@Ad", SqlDbType.NVarChar, 50).Value = ad;
                    komut.Parameters.Add("@Soyad", SqlDbType.NVarChar, 50).Value = soyad;
                    komut.Parameters.Add("@Telefon", SqlDbType.NVarChar, 10).Value = telefon;
                    komut.Parameters.Add("@Eposta", SqlDbType.NVarChar, 50).Value =
                        eposta.Length == 0 ? (object)DBNull.Value : eposta;

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Müşteri başarıyla güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusterileriGetir();
                SatirSec(musteriID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (_seciliMusteriID <= 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz müşteriyi seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int musteriID = _seciliMusteriID;
            string adSoyad = (txtAd.Text.Trim() + " " + txtSoyad.Text.Trim()).Trim();

            DialogResult cevap = MessageBox.Show(
                $"'{adSoyad}' adlı müşteriyi silmek istiyor musunuz?\n\nBu işlem geri alınamaz.",
                "Müşteri Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using SqlConnection baglanti = new SqlConnection(BaglantiAdresi);
                using SqlCommand komut = new SqlCommand("dbo.MusteriSil", baglanti)
                {
                    CommandType = CommandType.StoredProcedure
                };
                komut.Parameters.Add("@MusteriID", SqlDbType.Int).Value = musteriID;

                baglanti.Open();
                komut.ExecuteNonQuery();

                MessageBox.Show("Müşteri başarıyla silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusterileriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Silinemiyor",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
           
            Close();
        }
    }
}
