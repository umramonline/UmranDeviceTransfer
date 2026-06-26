using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UmranDeviceTransfer.UI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login());
        }
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            // Hata yakalandığında kullanıcıya mesaj gösterebilirsiniz
            MessageBox.Show("Bir hata oluştu: " + e.Exception.Message);
            // Gerekirse loglama yapılabilir
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            // Hata yakalandığında kullanıcıya mesaj gösterebilirsiniz
            MessageBox.Show("Bir sistem hatası oluştu: " + ex.Message);
            // Gerekirse loglama yapılabilir
        }
    }
}
