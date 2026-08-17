using System.Threading.Tasks;

namespace HotelReservationSystem.Services.Email
{
    public interface IEmailService
    {
        Task<EmailSendResult> SendBookingConfirmationAsync(BookingConfirmationMessage message);
    }
}
