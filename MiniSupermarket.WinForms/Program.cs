namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Khởi chạy màn hình đăng nhập đầu tiên theo yêu cầu Buổi 2
            Application.Run(new FormLogin());
        }
    }
}
