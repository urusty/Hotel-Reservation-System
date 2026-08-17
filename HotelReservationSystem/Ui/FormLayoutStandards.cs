using System.Drawing;
using System.Windows.Forms;

namespace HotelReservationSystem.Ui
{
    public enum FormLayoutKind
    {
        Main,
        Login,
        DialogSmall,
        DialogMedium,
        DialogLarge,
        Reports
    }

    /// <summary>
    /// Recommended client sizes so dialogs feel consistent across the app.
    /// </summary>
    public static class FormLayoutStandards
    {
        public static readonly Size MainClient = new Size(1000, 640);
        public static readonly Size MainMinimum = new Size(900, 560);

        public static readonly Size LoginClient = new Size(420, 340);

        public static readonly Size DialogSmallClient = new Size(420, 280);
        public static readonly Size DialogMediumClient = new Size(480, 320);
        public static readonly Size DialogLargeClient = new Size(560, 360);

        public static readonly Size ReportsClient = new Size(900, 560);
        public static readonly Size ReportsMinimum = new Size(820, 520);

        public static void Apply(Form form, FormLayoutKind kind)
        {
            switch (kind)
            {
                case FormLayoutKind.Main:
                    form.ClientSize = MainClient;
                    form.MinimumSize = MainMinimum;
                    break;
                case FormLayoutKind.Login:
                    form.ClientSize = LoginClient;
                    break;
                case FormLayoutKind.DialogSmall:
                    form.ClientSize = DialogSmallClient;
                    break;
                case FormLayoutKind.DialogMedium:
                    form.ClientSize = DialogMediumClient;
                    break;
                case FormLayoutKind.DialogLarge:
                    form.ClientSize = DialogLargeClient;
                    break;
                case FormLayoutKind.Reports:
                    form.ClientSize = ReportsClient;
                    form.MinimumSize = ReportsMinimum;
                    break;
            }
        }
    }
}
