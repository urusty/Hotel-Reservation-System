using System.Drawing;
using System.Windows.Forms;

namespace HotelReservationSystem.Ui
{
    public static class AppBranding
    {
        public static void ApplyToForm(Form form)
        {
            if (form == null)
                return;

            Icon icon = AppIconFactory.GetApplicationIcon();
            if (icon != null)
                form.Icon = icon;
        }
    }
}
