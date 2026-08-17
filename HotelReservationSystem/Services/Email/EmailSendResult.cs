namespace HotelReservationSystem.Services.Email
{
    public sealed class EmailSendResult
    {
        public bool Sent { get; private set; }
        public bool Skipped { get; private set; }
        public string Message { get; private set; }

        public static EmailSendResult Success()
        {
            return new EmailSendResult { Sent = true, Message = "Confirmation email sent." };
        }

        public static EmailSendResult NotSent(string reason)
        {
            return new EmailSendResult { Skipped = true, Message = reason };
        }

        public static EmailSendResult Failed(string reason)
        {
            return new EmailSendResult { Message = reason };
        }
    }
}
