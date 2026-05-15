using Doctor_Reservation_System.Models;
using Stripe;
using Stripe.Checkout;

namespace Doctor_Reservation_System.Services
{
    public interface IStripeService
    {
        Task<Session> CreateCheckoutSessionAsync(int appointmentId, int patientId, int doctorId, decimal amount, string patientEmail);
        Task<bool> ConfirmPaymentAsync(string sessionId, int appointmentId, int patientId);
        Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId);
    }

    public class StripeService : IStripeService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<StripeService> _logger;

        public StripeService(IConfiguration config, ILogger<StripeService> logger)
        {
            _config = config;
            _logger = logger;
            StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
        }

        /// <summary>
        /// Creates a Stripe checkout session for payment
        /// </summary>
        public async Task<Session> CreateCheckoutSessionAsync(int appointmentId, int patientId, int doctorId, decimal amount, string patientEmail)
        {
            try
            {
                var options = new SessionCreateOptions
                {
                    SuccessUrl = $"{_config["Stripe:SuccessUrl"]}?session_id={{CHECKOUT_SESSION_ID}}",
                    CancelUrl = $"{_config["Stripe:CancelUrl"]}",
                    PaymentMethodTypes = new List<string> { "card" },
                    Mode = "payment",
                    CustomerEmail = patientEmail,
                    Metadata = new Dictionary<string, string>
                    {
                        { "appointmentId", appointmentId.ToString() },
                        { "patientId", patientId.ToString() },
                        { "doctorId", doctorId.ToString() }
                    },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                UnitAmount = (long)(amount * 100), // Convert to cents
                                Currency = "usd",
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = $"Doctor Consultation Appointment",
                                    Description = $"Appointment ID: {appointmentId}"
                                }
                            },
                            Quantity = 1
                        }
                    }
                };

                var service = new SessionService();
                var session = await service.CreateAsync(options);

                _logger.LogInformation($"Checkout session created: {session.Id} for appointment {appointmentId}");
                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating Stripe session: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Confirms a payment by retrieving the session and verifying payment status
        /// </summary>
        public async Task<bool> ConfirmPaymentAsync(string sessionId, int appointmentId, int patientId)
        {
            try
            {
                var service = new SessionService();
                var session = await service.GetAsync(sessionId);

                if (session == null)
                {
                    _logger.LogWarning($"Session not found: {sessionId}");
                    return false;
                }

                if (session.PaymentStatus == "paid")
                {
                    _logger.LogInformation($"Payment confirmed for session {sessionId}, appointment {appointmentId}");
                    return true;
                }

                _logger.LogWarning($"Payment not completed for session {sessionId}, status: {session.PaymentStatus}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error confirming payment: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Retrieves payment intent details (for webhook validation)
        /// </summary>
        public async Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId)
        {
            try
            {
                var service = new PaymentIntentService();
                var paymentIntent = await service.GetAsync(transactionId);

                if (paymentIntent != null && paymentIntent.Status == "succeeded")
                {
                    return new Payment
                    {
                        TransactionId = transactionId,
                        PaymentStatus = "Completed",
                        Amount = (decimal)paymentIntent.Amount / 100 // Convert from cents
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving payment: {ex.Message}");
                return null;
            }
        }
    }
}

