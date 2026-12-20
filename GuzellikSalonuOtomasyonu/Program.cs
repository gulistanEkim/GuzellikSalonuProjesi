namespace GuzellikSalonuOtomasyonu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Uygulama açılırken veritabanı yoksa oluşturur, eksik nesneleri/örnek verileri tamamlar.
            VeritabaniBaslatici.Baslat();

            Application.Run(new Form1());
        }
    }
}