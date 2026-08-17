using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace HotelReservationSystem.Services.Email
{
    public sealed class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings settings;

        public SmtpEmailService() : this(EmailSettings.LoadFromConfig())
        {
        }

        public SmtpEmailService(EmailSettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public Task<EmailSendResult> SendBookingConfirmationAsync(BookingConfirmationMessage message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            return Task.Run(() => SendBookingConfirmation(message));
        }

        private EmailSendResult SendBookingConfirmation(BookingConfirmationMessage message)
        {
            if (!settings.Enabled)
                return EmailSendResult.NotSent("Email sending is disabled in App.config (Email:Enabled).");

            if (!settings.IsConfigured())
                return EmailSendResult.NotSent("SMTP settings are incomplete. Check App.config.");

            if (string.IsNullOrWhiteSpace(message.GuestEmail))
                return EmailSendResult.NotSent("The guest has no email address on file.");

            string configError = ValidateProviderSettings();
            if (configError != null)
                return EmailSendResult.Failed(configError);

            try
            {
                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress(settings.FromAddress, settings.FromDisplayName);
                    mail.To.Add(message.GuestEmail.Trim());
                    mail.Subject = BookingConfirmationEmailBuilder.BuildSubject(message);
                    mail.Body = BookingConfirmationEmailBuilder.BuildBody(message, settings.FromDisplayName);
                    mail.IsBodyHtml = false;

                    using (var client = new SmtpClient(settings.SmtpHost, settings.SmtpPort))
                    {
                        client.EnableSsl = settings.EnableSsl;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        client.UseDefaultCredentials = false;
                        client.Credentials = new NetworkCredential(settings.Username, settings.Password);
                        client.Send(mail);
                    }
                }

                return EmailSendResult.Success();
            }
            catch (Exception ex)
            {
                return EmailSendResult.Failed(FormatError(ex));
            }
        }

        private string ValidateProviderSettings()
        {
            if (settings.SmtpHost.IndexOf("gmail", StringComparison.OrdinalIgnoreCase) < 0)
                return null;

            string normalizedPassword = settings.Password.Replace(" ", string.Empty);
            if (normalizedPassword.Length == 16)
                return null;

            return "Gmail App Password must be exactly 16 characters (shown once when created).\r\n" +
                "Regenerate at https://myaccount.google.com/apppasswords and paste it into Email:Password in App.config.\r\n" +
                "Do not use your normal Gmail sign-in password.";
        }

        private static string FormatError(Exception ex)
        {
            var parts = new System.Collections.Generic.List<string>();
            for (Exception current = ex; current != null; current = current.InnerException)
            {
                if (!string.IsNullOrWhiteSpace(current.Message))
                    parts.Add(current.Message.Trim());
            }

            return string.Join("\r\n", parts);
        }
    }
}
