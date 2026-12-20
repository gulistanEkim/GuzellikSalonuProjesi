using System.Data;
using Microsoft.Data.SqlClient;

namespace GuzellikSalonuOtomasyonu
{
    public partial class FrmRapor : Form
    {
        private const string BaglantiAdresi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=GuzellikSalonuDB;Integrated Security=True;TrustServerCertificate=True";

       
        private class RaporBilgi
        {
            public string Ad;
            public string Sp;
            public string EtiketKolonu;
            public string DegerKolonu;
            public int Adet;

            public RaporBilgi(string ad, string sp, string etiketKolonu, string degerKolonu, int adet)
            {
                Ad = ad;
                Sp = sp;
                EtiketKolonu = etiketKolonu;
                DegerKolonu = degerKolonu;
                Adet = adet;
            }
        }

        private readonly RaporBilgi[] _raporlar =
        {
            new RaporBilgi("En Pahalı Hizmetler",            "dbo.sp_EnPahaliHizmetler",          "Hizmet_adı",  "Fiyat",         10),
            new RaporBilgi("En Ucuz Hizmetler",              "dbo.sp_EnUcuzHizmetler",            "Hizmet_adı",  "Fiyat",         10),
            new RaporBilgi("En Çok Randevu Alan Müşteriler", "dbo.sp_EnCokRandevuAlanMusteriler", "MusteriAdi",  "RandevuSayisi", 10),
            new RaporBilgi("En Çok Tercih Edilen Hizmetler", "dbo.sp_EnCokTercihEdilenHizmetler", "Hizmet_adı",  "TercihSayisi",  10),
            new RaporBilgi("Personel Randevu Özeti",         "dbo.sp_PersonelRandevuOzeti",       "PersonelAdi", "RandevuSayisi",  0),
            new RaporBilgi("Aylık Gelir Raporu",             "dbo.sp_AylikGelirRaporu",           "Ay",          "ToplamGelir",    0),
            new RaporBilgi("Genel Ödeme Özeti",              "dbo.sp_OdemeOzeti",                 "",            "",               0)
        };

        
        private static readonly string[] BaslikKolonlari =
        {
            "Hizmet_adı", "Sure_dakika", "Sure(dakika)", "MusteriAdi", "PersonelAdi",
            "RandevuSayisi", "TercihSayisi", "ToplamGelir", "OdemeSayisi", "ToplamTutar",
            "OrtalamaTutar", "EnDusukTutar", "EnYuksekTutar", "Ay", "Fiyat"
        };

        private static readonly string[] BaslikMetinleri =
        {
            "Hizmet", "Süre (dk)", "Süre (dk)", "Müşteri", "Personel",
            "Randevu Sayısı", "Tercih Sayısı", "Toplam Gelir", "Ödeme Sayısı", "Toplam Tutar",
            "Ortalama", "En Düşük", "En Yüksek", "Ay", "Fiyat"
        };

        private static readonly string[] ParaKolonlari =
        {
            "Fiyat", "ToplamGelir", "ToplamTutar", "Tutar",
            "OrtalamaTutar", "EnDusukTutar", "EnYuksekTutar", "Birim_Fiyat"
        };

        private DataTable _tablo;
        private string _etiketKolonu = "";
        private string _degerKolonu = "";

        public FrmRapor()
        {
            InitializeComponent();
            Tema.DuvarKagidiUygula(this);
        }

        private void FrmRapor_Load(object sender, EventArgs e)
        {
            if (cmbRapor.SelectedIndex < 0)
                cmbRapor.SelectedIndex = 0;
            else
                RaporuGetir();
        }

        private void cmbRapor_SelectedIndexChanged(object sender, EventArgs e)
        {
            RaporuGetir();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RaporuGetir();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
           
            Close();
        }

       
        private void RaporuGetir()
        {
            if (cmbRapor.SelectedIndex < 0)
                return;

            RaporBilgi rapor = _raporlar[cmbRapor.SelectedIndex];

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                using (SqlCommand komut = new SqlCommand(rapor.Sp, baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    if (rapor.Adet > 0)
                        komut.Parameters.Add("@Adet", SqlDbType.Int).Value = rapor.Adet;

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    _tablo = dt;
                    _etiketKolonu = rapor.EtiketKolonu;
                    _degerKolonu = rapor.DegerKolonu;

                    dgvRapor.DataSource = dt;
                    TabloBicimlendir(dgvRapor);

                    rozetKayit.Text = dt.Rows.Count + " kayıt";
                    lblGrafikBaslik.Text = rapor.Ad;

                    if (OdemeOzetiMi(dt))
                        lblGrafikAlt.Text = "Ödeme özeti bilgileri";
                    else
                        lblGrafikAlt.Text = "İlk 10 kayıt - büyükten küçüğe";

                    pnlGrafik.Invalidate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string BaslikBul(string kolon)
        {
            for (int i = 0; i < BaslikKolonlari.Length; i++)
            {
                if (BaslikKolonlari[i] == kolon)
                    return BaslikMetinleri[i];
            }
            return kolon;
        }

        private static bool ParaKolonuMu(string kolon)
        {
            for (int i = 0; i < ParaKolonlari.Length; i++)
            {
                if (ParaKolonlari[i] == kolon)
                    return true;
            }
            return false;
        }

        private static void TabloBicimlendir(DataGridView grid)
        {
            Tema.GridStili(grid);
            Tema.GridBicimlendir(grid);

            foreach (DataGridViewColumn kolon in grid.Columns)
            {
                kolon.HeaderText = BaslikBul(kolon.Name);

                if (ParaKolonuMu(kolon.Name) && kolon.ValueType == typeof(decimal))
                {
                    kolon.DefaultCellStyle.Format = "#,##0.00 ₺";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (kolon.Name == "RandevuSayisi" ||
                         kolon.Name == "TercihSayisi" ||
                         kolon.Name == "OdemeSayisi")
                {
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private static bool OdemeOzetiMi(DataTable dt)
        {
            return dt != null &&
                   dt.Columns.Contains("OdemeSayisi") &&
                   dt.Columns.Contains("ToplamTutar") &&
                   dt.Columns.Contains("OrtalamaTutar") &&
                   dt.Columns.Contains("EnDusukTutar") &&
                   dt.Columns.Contains("EnYuksekTutar");
        }

        
        private void pnlGrafik_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            if (_tablo == null)
            {
                BosMesajCiz(g, "Görüntülemek için bir rapor seçin.");
                return;
            }

            if (OdemeOzetiMi(_tablo))
            {
                if (_tablo.Rows.Count > 0)
                    OdemeOzetiCiz(g, _tablo.Rows[0]);
                else
                    BosMesajCiz(g, "Ödeme kaydı bulunamadı.");
                return;
            }

            if (_etiketKolonu.Length == 0 || _degerKolonu.Length == 0 ||
                !_tablo.Columns.Contains(_etiketKolonu) || !_tablo.Columns.Contains(_degerKolonu))
            {
                BosMesajCiz(g, "Bu rapor için grafik bulunmuyor.\nSonuçları soldaki tablodan inceleyebilirsiniz.");
                return;
            }

            
            int satirSayisi = _tablo.Rows.Count;
            string[] etiketler = new string[satirSayisi];
            decimal[] degerler = new decimal[satirSayisi];
            int veriSayisi = 0;

            foreach (DataRow satir in _tablo.Rows)
            {
                object ham = satir[_degerKolonu];
                if (ham == null || ham == DBNull.Value)
                    continue;

                decimal deger;
                if (!decimal.TryParse(ham.ToString(), out deger) || deger <= 0)
                    continue;

                etiketler[veriSayisi] = Convert.ToString(satir[_etiketKolonu]);
                degerler[veriSayisi] = deger;
                veriSayisi++;
            }

            if (veriSayisi == 0)
            {
                BosMesajCiz(g, "Grafik için veri yok.");
                return;
            }

           
            for (int i = 0; i < veriSayisi - 1; i++)
            {
                for (int j = i + 1; j < veriSayisi; j++)
                {
                    if (degerler[j] > degerler[i])
                    {
                        decimal geciciDeger = degerler[i];
                        degerler[i] = degerler[j];
                        degerler[j] = geciciDeger;

                        string geciciEtiket = etiketler[i];
                        etiketler[i] = etiketler[j];
                        etiketler[j] = geciciEtiket;
                    }
                }
            }

            int gosterilecek = veriSayisi;
            if (gosterilecek > 10)
                gosterilecek = 10;

            int w = pnlGrafik.ClientSize.Width;
            int h = pnlGrafik.ClientSize.Height;
            bool para = ParaKolonuMu(_degerKolonu);

            int solBosluk = 12;
            int etiketGenislik = Math.Min(160, Math.Max(100, w / 4));
            int degerBosluk = 92;
            int cubukBaslaX = solBosluk + etiketGenislik + 10;
            int cubukAlanGenislik = Math.Max(40, w - cubukBaslaX - degerBosluk - 12);

            int satirYuksekligi = Math.Min(38, Math.Max(26, (h - 20) / gosterilecek));
            int toplamYukseklik = satirYuksekligi * gosterilecek;
            int baslaY = 10 + Math.Max(0, (h - 20 - toplamYukseklik) / 2);

            decimal enBuyuk = degerler[0];

            using Font etiketFont = Tema.Govde(9F);
            using Font degerFont = Tema.Govde(9F, FontStyle.Bold);
            using SolidBrush yaziFircasi = new SolidBrush(Tema.Koyu);
            using SolidBrush degerFircasi = new SolidBrush(Tema.VurguKoyu);
            using SolidBrush arkaFirca = new SolidBrush(Color.FromArgb(250, 238, 243));
            using SolidBrush cubukFircasi = new SolidBrush(Tema.Vurgu);

            using StringFormat sagaHizali = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            using StringFormat solaHizali = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            for (int i = 0; i < gosterilecek; i++)
            {
                string etiket = etiketler[i];
                decimal deger = degerler[i];

                int y = baslaY + i * satirYuksekligi;
                int cubukYuksekligi = 18;
                int cubukY = y + (satirYuksekligi - cubukYuksekligi) / 2;

                
                Rectangle etiketAlan = new Rectangle(solBosluk, y, etiketGenislik, satirYuksekligi);
                g.DrawString(etiket, etiketFont, yaziFircasi, etiketAlan, sagaHizali);

                
                Rectangle arkaAlan = new Rectangle(cubukBaslaX, cubukY, cubukAlanGenislik, cubukYuksekligi);
                g.FillRectangle(arkaFirca, arkaAlan);

               
                int cubukGenislik = (int)Math.Round((double)(deger / enBuyuk) * cubukAlanGenislik);
                cubukGenislik = Math.Max(4, Math.Min(cubukAlanGenislik, cubukGenislik));
                Rectangle cubukAlan = new Rectangle(cubukBaslaX, cubukY, cubukGenislik, cubukYuksekligi);
                g.FillRectangle(cubukFircasi, cubukAlan);

               
                string degerYazisi;
                if (para)
                    degerYazisi = deger.ToString("N0") + " ₺";
                else
                    degerYazisi = deger.ToString("N0");

                Rectangle degerAlan = new Rectangle(cubukBaslaX + cubukAlanGenislik + 8, y, degerBosluk - 8, satirYuksekligi);
                g.DrawString(degerYazisi, degerFont, degerFircasi, degerAlan, solaHizali);
            }
        }

       
        private void OdemeOzetiCiz(Graphics g, DataRow satir)
        {
            int odemeSayisi = 0;
            if (satir.Table.Columns.Contains("OdemeSayisi") && satir["OdemeSayisi"] != DBNull.Value)
                odemeSayisi = Convert.ToInt32(satir["OdemeSayisi"]);

            string[] satirlar =
            {
                "Ödeme Sayısı: " + odemeSayisi.ToString("N0"),
                "Toplam Tahsilat: " + OzetDegeri(satir, "ToplamTutar").ToString("N2") + " ₺",
                "Ortalama Ödeme: " + OzetDegeri(satir, "OrtalamaTutar").ToString("N2") + " ₺",
                "En Düşük Ödeme: " + OzetDegeri(satir, "EnDusukTutar").ToString("N2") + " ₺",
                "En Yüksek Ödeme: " + OzetDegeri(satir, "EnYuksekTutar").ToString("N2") + " ₺"
            };

            using Font baslikFont = Tema.Baslik(14F);
            using Font satirFont = Tema.Govde(11F);
            using SolidBrush baslikFirca = new SolidBrush(Tema.VurguKoyu);
            using SolidBrush satirFirca = new SolidBrush(Tema.Koyu);
            using Pen cizgi = new Pen(Tema.Cizgi);

            g.DrawString("Ödeme Özeti", baslikFont, baslikFirca, new PointF(24, 22));
            g.DrawLine(cizgi, 24, 58, pnlGrafik.ClientSize.Width - 24, 58);

            for (int i = 0; i < satirlar.Length; i++)
                g.DrawString(satirlar[i], satirFont, satirFirca, new PointF(24, 74 + i * 38));
        }

        private static decimal OzetDegeri(DataRow satir, string kolon)
        {
            if (satir.Table.Columns.Contains(kolon) && satir[kolon] != DBNull.Value)
                return Convert.ToDecimal(satir[kolon]);
            return 0m;
        }

        private void BosMesajCiz(Graphics g, string mesaj)
        {
            using Font font = Tema.Govde(10F);
            using SolidBrush firca = new SolidBrush(Tema.Orta);
            using StringFormat bicim = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            RectangleF alan = new RectangleF(16, 16, pnlGrafik.ClientSize.Width - 32, pnlGrafik.ClientSize.Height - 32);
            g.DrawString(mesaj, font, firca, alan, bicim);
        }
    }
}
