using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace GuzellikSalonuOtomasyonu
{
    /// <summary>
    /// Uygulama açılırken veritabanını otomatik hazırlar:
    ///   - GuzellikSalonuDB yoksa oluşturur.
    ///   - Tablolar / FK / SP / trigger / index / view eksikse SQL scriptlerini sırayla çalıştırır.
    ///   - Veritabanı zaten kurulu ve eksiksizse hiçbir şeye dokunmaz (hızlı kontrol).
    /// Çalıştırılan scriptler (SQL klasörü altındaki üç alt klasörden sırayla):
    ///   1) 01_Tablolar_ve_Iliskiler\01_Tablolar.sql
    ///   2) 01_Tablolar_ve_Iliskiler\02_Yabanci_Anahtarlar.sql
    ///   3) 02_Stored_Procedures\01_CRUD_Prosedurleri.sql
    ///   4) 03_Triggerlar_ve_Indexler\01_Triggerlar.sql
    ///   5) 03_Triggerlar_ve_Indexler\02_Indexler.sql
    ///   6) 02_Stored_Procedures\02_Rapor_Prosedurleri.sql
    ///   7) 01_Tablolar_ve_Iliskiler\03_Gorunum_vw_RandevuDetay.sql
    ///   8) 01_Tablolar_ve_Iliskiler\04_Ornek_Veriler.sql
    /// Buradaki doğrudan SQL komutları uygulama CRUD işlemi değil, kurulum/katalog altyapısıdır.
    /// </summary>
    internal static class VeritabaniBaslatici
    {
        private const string MasterBaglantiAdresi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";

        private const string BaglantiAdresi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=GuzellikSalonuDB;Integrated Security=True;TrustServerCertificate=True";

        private static readonly string[] BeklenenTablolar =
        {
            "Musteriler", "Personeller", "Hizmetler", "Randevular",
            "Randevu_hizmetleri", "Odemeler", "Personel_izinleri"
        };

        // Proje stored procedure'leri: 29 CRUD + 7 rapor = 36
        private const int BeklenenSpSayisi = 36;

        // Kurulumda çalıştırılacak SQL scriptleri (SQL klasörüne göre göreli yollar, bağımlılık sırasıyla).
        private static readonly string[] KurulumScriptleri =
        {
            @"01_Tablolar_ve_Iliskiler\01_Tablolar.sql",
            @"01_Tablolar_ve_Iliskiler\02_Yabanci_Anahtarlar.sql",
            @"02_Stored_Procedures\01_CRUD_Prosedurleri.sql",
            @"03_Triggerlar_ve_Indexler\01_Triggerlar.sql",
            @"03_Triggerlar_ve_Indexler\02_Indexler.sql",
            @"02_Stored_Procedures\02_Rapor_Prosedurleri.sql",
            @"01_Tablolar_ve_Iliskiler\03_Gorunum_vw_RandevuDetay.sql",
            @"01_Tablolar_ve_Iliskiler\04_Ornek_Veriler.sql"
        };

        public static void Baslat()
        {
            try
            {
                bool yeniVeritabani = VeritabaniYoksaOlustur();

                using (SqlConnection baglanti = new SqlConnection(BaglantiAdresi))
                {
                    baglanti.Open();

                    if (yeniVeritabani || !KurulumTamamMi(baglanti))
                    {
                        foreach (string script in KurulumScriptleri)
                            ScriptCalistir(baglanti, script);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı otomatik hazırlanamadı.\r\n\r\n" +
                    "SQL Server Express çalışıyor mu ve '.\\SQLEXPRESS' örnek adı doğru mu kontrol et.\r\n\r\n" +
                    "Hata: " + ex.Message,
                    "Güzellik Salonu - Veritabanı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>GuzellikSalonuDB yoksa master üzerinden oluşturur. Yeni oluşturulduysa true döner.</summary>
        private static bool VeritabaniYoksaOlustur()
        {
            // Kurulum altyapısı: master üzerinde sistem/katalog sorgusu (uygulama CRUD işlemi değildir).
            using (SqlConnection baglanti = new SqlConnection(MasterBaglantiAdresi))
            {
                baglanti.Open();

                using (SqlCommand kontrol = new SqlCommand("SELECT DB_ID(@ad)", baglanti))
                {
                    kontrol.Parameters.AddWithValue("@ad", "GuzellikSalonuDB");
                    object sonuc = kontrol.ExecuteScalar();
                    if (sonuc != null && sonuc != DBNull.Value)
                        return false;
                }

                using (SqlCommand olustur = new SqlCommand("CREATE DATABASE [GuzellikSalonuDB];", baglanti))
                {
                    olustur.CommandTimeout = 120;
                    olustur.ExecuteNonQuery();
                }

                return true;
            }
        }

        /// <summary>Tablolar, FK'ler, SP'ler, trigger'lar, index'ler ve view yerinde mi? (Katalog kontrolü)</summary>
        private static bool KurulumTamamMi(SqlConnection baglanti)
        {
            // 1) Tablolar
            foreach (string tablo in BeklenenTablolar)
            {
                string sorgu = "SELECT CASE WHEN OBJECT_ID(N'dbo." + tablo + "', N'U') IS NULL THEN 0 ELSE 1 END";
                if (!KosulDogruMu(baglanti, sorgu))
                    return false;
            }

            // 2) Yabancı anahtarlar (6 adet)
            const string fkKontrol = @"SELECT CASE WHEN COUNT(*) >= 6 THEN 1 ELSE 0 END
                                       FROM sys.foreign_keys
                                       WHERE is_ms_shipped = 0
                                         AND name IN (N'FK_Randevular_Musteriler', N'FK_Randevular_Personeller',
                                                      N'FK_RandevuHizmetleri_Randevular', N'FK_RandevuHizmetleri_Hizmetler',
                                                      N'FK_Odemeler_Randevular', N'FK_PersonelIzinleri_Personeller')";
            if (!KosulDogruMu(baglanti, fkKontrol))
                return false;

            // 3) Stored procedure'ler (36 adet)
            string spKontrol = "SELECT CASE WHEN COUNT(*) >= " + BeklenenSpSayisi + " THEN 1 ELSE 0 END " +
                               "FROM sys.procedures WHERE is_ms_shipped = 0 " +
                               "AND name NOT LIKE N'sp_%diagram%' AND name <> N'TestProsedur'";
            if (!KosulDogruMu(baglanti, spKontrol))
                return false;

            // 4) Trigger'lar (3 adet)
            const string trgKontrol = @"SELECT CASE WHEN COUNT(*) >= 3 THEN 1 ELSE 0 END
                                        FROM sys.triggers
                                        WHERE is_ms_shipped = 0
                                          AND name IN (N'trg_RandevuCakisma', N'trg_OdemeDurumGuncelle', N'trg_MusteriEkle')";
            if (!KosulDogruMu(baglanti, trgKontrol))
                return false;

            // 5) View
            if (!KosulDogruMu(baglanti, "SELECT CASE WHEN OBJECT_ID(N'dbo.vw_RandevuDetay', N'V') IS NULL THEN 0 ELSE 1 END"))
                return false;

            // 6) Index'ler (11 adet)
            const string ixKontrol = @"SELECT CASE WHEN COUNT(*) >= 11 THEN 1 ELSE 0 END
                                       FROM sys.indexes
                                       WHERE name IN (N'IX_Randevular_Tarih', N'IX_Randevular_Personel_Tarih', N'IX_Randevular_Musteri',
                                                      N'IX_Odemeler_Randevu', N'IX_Odemeler_Tarih', N'IX_Randevu_hizmetleri_Randevu',
                                                      N'IX_Randevu_hizmetleri_Hizmet', N'IX_Personel_izinleri_Personel',
                                                      N'IX_Hizmetler_Fiyat', N'IX_Musteriler_AdSoyad', N'IX_Musteriler_Telefon')";
            return KosulDogruMu(baglanti, ixKontrol);
        }

        private static bool KosulDogruMu(SqlConnection baglanti, string sorgu)
        {
            using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
            {
                object sonuc = komut.ExecuteScalar();
                return sonuc != null && sonuc != DBNull.Value && Convert.ToInt32(sonuc) == 1;
            }
        }

        /// <summary>SQL script dosyasını GO ayırıcılarına göre parçalayıp sırayla çalıştırır.</summary>
        private static void ScriptCalistir(SqlConnection baglanti, string goreliYol)
        {
            string yol = ScriptYoluBul(goreliYol);
            string script = File.ReadAllText(yol, Encoding.UTF8);

            foreach (string batch in BatchAyir(script))
            {
                // Kurulum scripti batch'i olduğu gibi çalıştırılır (CRUD komutu değildir).
                using (SqlCommand komut = new SqlCommand(batch, baglanti))
                {
                    komut.CommandTimeout = 180;
                    komut.ExecuteNonQuery();
                }
            }
        }

        private static string ScriptYoluBul(string goreliYol)
        {
            // 1) Uygulama çıktısının yanındaki SQL klasörü (derlemede oraya kopyalanır)
            string aday = Path.Combine(AppContext.BaseDirectory, "SQL", goreliYol);
            if (File.Exists(aday))
                return aday;

            // 2) Proje klasörüne kadar yukarı çıkıp ara (ör. farklı çıktı klasöründen çalıştırılırsa)
            DirectoryInfo dizin = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 8 && dizin != null; i++, dizin = dizin.Parent)
            {
                string projeIci = Path.Combine(dizin.FullName, "SQL", goreliYol);
                if (File.Exists(projeIci))
                    return projeIci;

                string projeKlasoru = Path.Combine(dizin.FullName, "GuzellikSalonuOtomasyonu", "SQL", goreliYol);
                if (File.Exists(projeKlasoru))
                    return projeKlasoru;
            }

            throw new FileNotFoundException(
                "SQL script dosyası bulunamadı: " + goreliYol +
                ". SQL klasörünün uygulama yanında (çıktı klasöründe) olduğundan emin ol.");
        }

        /// <summary>Script metnini yalnızca satır başındaki GO ayırıcılarından bölerek batch'lere ayırır.</summary>
        private static IEnumerable<string> BatchAyir(string script)
        {
            string[] satirlar = script.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            Regex goSatiri = new Regex(@"^\s*GO\s*(?:\d+)?\s*(?:--.*)?$", RegexOptions.IgnoreCase);
            StringBuilder batch = new StringBuilder();

            foreach (string satir in satirlar)
            {
                if (goSatiri.IsMatch(satir))
                {
                    string metin = batch.ToString().Trim();
                    if (metin.Length > 0)
                        yield return metin;
                    batch.Clear();
                }
                else
                {
                    batch.AppendLine(satir);
                }
            }

            string kalan = batch.ToString().Trim();
            if (kalan.Length > 0)
                yield return kalan;
        }
    }
}
