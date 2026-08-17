using System;
using System.Drawing;
using System.IO;

namespace HotelReservationSystem.Ui
{
    public static class AppIconFactory
    {
        private static Icon cachedIcon;

        public static Icon GetApplicationIcon()
        {
            if (cachedIcon != null)
                return cachedIcon;

            string icoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Resources",
                "AppIcon.ico");

            if (!File.Exists(icoPath))
                return null;

            using (FileStream stream = File.OpenRead(icoPath))
            {
                cachedIcon = new Icon(stream);
            }

            return cachedIcon;
        }
    }
}
