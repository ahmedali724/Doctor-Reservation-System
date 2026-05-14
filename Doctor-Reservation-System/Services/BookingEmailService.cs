using System.Net;
using System.Net.Mail;

namespace Doctor_Reservation_System.Services;

public static class BookingEmailService
{
    public static async Task SendBookingEmail(string doctorEmail, string patientName, string appointmentTime)
    {
        try
        {
            var senderEmail = new MailAddress("ahmedzomor123@gmail.com", "tabibi System");
            var receiverEmail = new MailAddress(doctorEmail, "Doctor");
            var password = "rmxb xvfm qjsr xfub"; // Not your account password!

            var sub = "New Appointment Booking";
            var body = $"Dear Doctor, \n\n{patientName} has booked a new appointment for {appointmentTime}. \n\nPlease log in to the portal to confirm.";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com", // Or smtp.office365.com for Outlook
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(senderEmail.Address, password)
            };

            using (var mess = new MailMessage(senderEmail, receiverEmail) { Subject = sub, Body = body })
            {
                await smtp.SendMailAsync(mess); // Use await here
            }
        }
        catch (Exception ex)
        {
            // Log the error (e.g., to a text file or database)
            // Don't let an email failure crash the whole booking process!
        }
    }
}
