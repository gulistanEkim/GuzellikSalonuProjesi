using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GuzellikSalonuOtomasyonu
{
    /// <summary>
    /// Projedeki ortak renkler, yazı tipleri, tablo görünümü ve arka plan duvar kağıdı.
    /// Açık tonlarda, yumuşak pastel pembe bir palet kullanılır; ana vurgu gül kurusudur.
    /// Özel çizilen kontrol yoktur; standart Windows Forms kontrolleri kullanılır.
    /// </summary>
    internal static class Tema
    {
        public static readonly Color ArkaPlan = Color.FromArgb(253, 243, 246);
        public static readonly Color Beyaz = Color.White;

        // Ana vurgu: gül kurusu pembe ve pastel tonları
        public static readonly Color Vurgu = Color.FromArgb(191, 112, 136);
        public static readonly Color VurguKoyu = Color.FromArgb(146, 74, 97);
        public static readonly Color VurguAcik = Color.FromArgb(250, 226, 234);
        public static readonly Color VurguCokAcik = Color.FromArgb(253, 242, 246);
        public static readonly Color MenuArka = Color.FromArgb(252, 234, 241);

        public static readonly Color Koyu = Color.FromArgb(58, 47, 53);
        public static readonly Color Orta = Color.FromArgb(128, 112, 119);
        public static readonly Color Cizgi = Color.FromArgb(238, 219, 227);
        public static readonly Color GirdiArka = Color.FromArgb(253, 246, 249);

        public static readonly Color Basari = Color.FromArgb(47, 125, 90);
        public static readonly Color BasariAcik = Color.FromArgb(231, 244, 237);

        public static readonly Color Tehlike = Color.FromArgb(180, 83, 79);
        public static readonly Color TehlikeAcik = Color.FromArgb(251, 234, 232);

        public static readonly Color Uyari = Color.FromArgb(154, 106, 34);
        public static readonly Color UyariAcik = Color.FromArgb(251, 241, 221);

        public static readonly Color Bilgi = Color.FromArgb(74, 111, 165);
        public static readonly Color BilgiAcik = Color.FromArgb(232, 239, 248);

        // Arka plan duvar kağıdı yalnızca bir kez hazırlanır ve tüm formlar paylaşır.
        private static Image duvarKagidi;

        public static Font Govde(float boyut = 9.5F, FontStyle stil = FontStyle.Regular)
        {
            return new Font("Segoe UI", boyut, stil);
        }

        public static Font Baslik(float boyut = 14F, FontStyle stil = FontStyle.Bold)
        {
            return new Font("Segoe UI", boyut, stil);
        }

        /// <summary>
        /// Arka plan resmini yumuşatıp (beyaz perde) formların zemininde kullanılabilir hale getirir.
        /// Yazıların okunabilirliği için resim hafifçe soluklaştırılır.
        /// </summary>
        public static Image DuvarKagidi()
        {
            if (duvarKagidi == null)
            {
                using Image kaynak = Properties.Resources.kayitlar_arka_plan;
                Bitmap tuval = new Bitmap(kaynak.Width, kaynak.Height);

                using (Graphics cizim = Graphics.FromImage(tuval))
                {
                    cizim.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    cizim.DrawImage(kaynak, 0, 0, tuval.Width, tuval.Height);

                    // Resmi soluklaştıran yarı saydam beyaz perde
                    using (SolidBrush perde = new SolidBrush(Color.FromArgb(132, 255, 255, 255)))
                    {
                        cizim.FillRectangle(perde, 0, 0, tuval.Width, tuval.Height);
                    }

                    // Form başlıklarının bulunduğu üst bölümü yumuşakça açar (yazı okunabilirliği)
                    int bant = tuval.Height / 6;
                    using (LinearGradientBrush ustPerde = new LinearGradientBrush(
                        new Rectangle(0, 0, tuval.Width, bant),
                        Color.FromArgb(240, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255),
                        LinearGradientMode.Vertical))
                    {
                        cizim.FillRectangle(ustPerde, 0, 0, tuval.Width, bant);
                    }
                }

                duvarKagidi = tuval;
            }

            return duvarKagidi;
        }

        /// <summary>Formun arkasına pastel pembe duvar kağıdını yerleştirir.</summary>
        public static void DuvarKagidiUygula(Form form)
        {
            form.BackgroundImage = DuvarKagidi();
            form.BackgroundImageLayout = ImageLayout.Stretch;
        }

        /// <summary>DataGridView için sade ve okunaklı görünüm ayarları.</summary>
        public static void GridStili(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoGenerateColumns = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackColor = Color.White;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = VurguAcik;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;
            grid.ColumnHeadersDefaultCellStyle.Font = Govde(9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = VurguAcik;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Koyu;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Koyu;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 213, 225);
            grid.DefaultCellStyle.SelectionForeColor = Koyu;
            grid.DefaultCellStyle.Font = Govde(9.5F);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 249, 251);
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Cizgi;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 34;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        /// <summary>Sayı ve tarih sütunlarının biçimini düzenler.</summary>
        public static void GridBicimlendir(DataGridView grid)
        {
            foreach (DataGridViewColumn kolon in grid.Columns)
            {
                if (kolon.ValueType == typeof(decimal) || kolon.ValueType == typeof(double) || kolon.ValueType == typeof(float))
                {
                    kolon.DefaultCellStyle.Format = "#,##0.00";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (kolon.ValueType == typeof(DateTime))
                {
                    kolon.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            }
        }
    }
}
