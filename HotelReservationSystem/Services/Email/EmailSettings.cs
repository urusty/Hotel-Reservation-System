using System;
using System.Configuration;

namespace HotelReservationSystem.Services.Email
{
    public sealed class EmailSettings
    {
        public bool Enabled { get; private set; }
        public string SmtpHost { get; private set; }
        public int SmtpPort { get; private set; }
        public bool EnableSsl { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string FromAddress { get; private set; }
        public string FromDisplayName { get; private set; }

        public static EmailSettings LoadFromConfig()
        {
            return new EmailSettings
            {
                Enabled = ReadBool("Email:Enabled", false),
                SmtpHost = ReadString("Email:SmtpHost", "smtp.gmail.com"),
                SmtpPort = ReadInt("Email:SmtpPort", 587),
                EnableSsl = ReadBool("Email:EnableSsl", true),
                Username = ReadString("Email:Username", string.Empty),
                Password = ReadString("Email:Password", string.Empty),
                FromAddress = ReadString("Email:FromAddress", string.Empty),
                FromDisplayName = ReadString("Email:FromDisplayName", "Hotel Reservations")
            };
        }

        public bool IsConfigured()
        {
            return !string.IsNullOrWhiteSpace(SmtpHost)
                && SmtpPort > 0
                && !string.IsNullOrWhiteSpace(FromAddress)
                && !string.IsNullOrWhiteSpace(Username)
                && !string.IsNullOrWhiteSpace(Password);
        }

        private static string ReadString(string key, string defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
        }

        private static int ReadInt(string key, int defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            int parsed;
            return int.TryParse(value, out parsed) ? parsed : defaultValue;
        }

        private static bool ReadBool(string key, bool defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            bool parsed;
            return bool.TryParse(value, out parsed) ? parsed : defaultValue;
        }
    }
}
