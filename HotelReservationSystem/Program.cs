using HotelReservationSystem.Data;
using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace HotelReservationSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            CultureInfo culture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            try
            {
                Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not connect to SQL Server LocalDB.\r\n\r\n" +
                    "Install SQL Server Express LocalDB (via Visual Studio or SQL Server installer).\r\n\r\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
