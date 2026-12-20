using System.Data;
using Microsoft.Data.SqlClient;

namespace GuzellikSalonuOtomasyonu
{
    public partial class FrmKayitlar : Form
    {
        private const string BaglantiAdresi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=GuzellikSalonuDB;Integrated Security=True;TrustServerCertificate=True";

        
        private class TabloBilgi
        {
            public TabPage Sayfa;
            public DataGridView Grid;
            public Label Bilgi;
            public string SpAdi;
            public string Baslik;

            public TabloBilgi(TabPage sayfa, DataGridView grid, Label bilgi, string spAdi, string baslik)
            {
                Sayfa = sayfa;
                Grid = grid;
                Bilgi = bilgi;
                SpAdi = spAdi;
                Baslik = baslik;
            }
        }

        private readonly TabloBilgi[] _tablolar;

        private bool _hazir;

       
        private static readonly string[] KolonAdlari =
        {
            "MusteriID", "Personel_ID", "Hizmet_ID", "Randevu_ID", "Musteri_ID",
            "Odeme_ID", "İzin_ID", "Hizmet_adı", "Sure_dakika", "Sure(dakika)",
            "Birim_Fiyat", "Aktif_Mi", "Aktif_mi", "Kayıt_Tarihi", "Ise_baslama_tarihi",
            "Randevu_tarihi", "Odeme_tarihi", "Odeme_yontemi", "Odeme_durumu",
            "Baslangıc_tarihi", "Baslangic_tarihi", "Bitis_tarihi", "MusteriAdi",
            "PersonelAdi", "Eposta", "Aciklama", "Açıklama", "Gorev", "Notlar", "Tutar"
        };

        private static readonly string[] KolonBasliklari =
        {
            "Müşteri No", "Personel No", "Hizmet No", "Randevu No", "Müşteri No",
            "Ödeme No", "İzin No", "Hizmet", "Süre (dk)", "Süre (dk)",
            "Birim Fiyat", "Aktif", "Aktif", "Kayıt Tarihi", "İşe Başlama",
            "Randevu Tarihi", "Ödeme Tarihi", "Ödeme Yöntemi", "Ödeme Durumu",
            "Başlangıç Tarihi", "Başlangıç Tarihi", "Bitiş Tarihi", "Müşteri",
            "Personel", "E-posta", "Açıklama", "Açıklama", "Görev", "Notlar", "Tutar"
        };

        public FrmKayitlar()
        {
            InitializeComponent();
            Tema.DuvarKagidiUygula(this);

           
            _tablolar = new TabloBilgi[]
            {
                new TabloBilgi(tabMusteriler, dgvMusteriler, lblMusteriler, "dbo.MusterileriListele", "Müşteriler"),
                new TabloBilgi(tabPersoneller, dgvPersoneller, lblPersoneller, "dbo.PersonelleriListele", "Personeller"),
                new TabloBilgi(tabHizmetler, dgvHizmetler, lblHizmetler, "dbo.HizmetleriListele", "Hizmetler"),
                new TabloBilgi(tabRandevular, dgvRandevular, lblRandevular, "dbo.RandevulariListele", "Randevular"),
                new TabloBilgi(tabRandevuHizmetleri, dgvRandevuHizmetleri, lblRandevuHizmetleri, "dbo.RandevuHizmetleriListele", "Randevu Hizmetleri"),
                new TabloBilgi(tabOdemeler, dgvOdemeler, lblOdemeler, "dbo.OdemeleriListele", "Ödemeler"),
                new TabloBilgi(tabPersonelIzinleri, dgvPersonelIzinleri, lblPersonelIzinleri, "dbo.PersonelIzinleriListele", "Personel İzinleri")
            };

            for (int i = 0; i < _tablolar.Length; i++)
            {
                Tema.GridStili(_tablolar[i].Grid);
                _tablolar[i].Grid.CellFormatting += Grid_CellFormatting;
            }
        }

        private void FrmKayitlar_Load(object sender, EventArgs e)
        {
            _hazir = true;
            SekmeYukle();
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_hazir)
                SekmeYukle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SekmeYukle();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            
            Close();
        }

        
        private void SekmeYukle()
        {
            TabPage sayfa = tabControl.SelectedTab;
            if (sayfa == null)
                return;

            TabloBilgi bilgi = null;
            for (int i = 0; i < _tablolar.Length; i++)
            {
                if (_tablolar[i].Sayfa == sayfa)
                {
                    bilgi = _tablolar[i];
                    break;
                }
            }

            if (bilgi == null)
                return;

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                using (SqlCommand komut = new SqlCommand(bilgi.SpAdi, baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridDoldur(bilgi.Grid, dt);
                    bilgi.Bilgi.Text = bilgi.Baslik + "   •   " + dt.Rows.Count + " kayıt";
                    lblAltBilgi.Text = "Aktif sekme: " + bilgi.Baslik + "  (" + dt.Rows.Count + " kayıt)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string KolonBasligiBul(string kolon)
        {
            for (int i = 0; i < KolonAdlari.Length; i++)
            {
                if (KolonAdlari[i] == kolon)
                    return KolonBasliklari[i];
            }
            return "";
        }

        private static void GridDoldur(DataGridView grid, DataTable dt)
        {
            grid.DataSource = dt;
            Tema.GridBicimlendir(grid);
            BoolKolonlariniMetneCevir(grid);

            foreach (DataGridViewColumn kolon in grid.Columns)
            {
                string baslik = KolonBasligiBul(kolon.Name);
                if (baslik.Length > 0)
                    kolon.HeaderText = baslik;
            }
        }

      
        private static void BoolKolonlariniMetneCevir(DataGridView grid)
        {
            for (int i = grid.Columns.Count - 1; i >= 0; i--)
            {
                DataGridViewColumn eski = grid.Columns[i];
                if (eski.ValueType != typeof(bool))
                    continue;

                DataGridViewTextBoxColumn yeni = new DataGridViewTextBoxColumn
                {
                    Name = eski.Name,
                    HeaderText = eski.HeaderText,
                    DataPropertyName = eski.DataPropertyName,
                    ReadOnly = true,
                    FillWeight = eski.FillWeight,
                    Width = eski.Width,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                yeni.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                yeni.DefaultCellStyle.Font = Tema.Govde(9F, FontStyle.Bold);

                int sira = eski.DisplayIndex;
                grid.Columns.Remove(eski);
                grid.Columns.Add(yeni);
                yeni.DisplayIndex = Math.Min(sira, grid.Columns.Count - 1);
            }
        }

        private static void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView grid = sender as DataGridView;
            if (grid == null || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string kolon = grid.Columns[e.ColumnIndex].Name;
            if (kolon == "Aktif_Mi" || kolon == "Aktif_mi")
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
    }
}
