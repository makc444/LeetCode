/*using System.Net.Http.Json;

public class PaymentService
{
    private readonly ILogger _logger;
    private readonly HttpClient _httpClient = new HttpClient();
    private readonly string _connectionString = "Server=localhost;Database=payments;User=root;Password=admin123;";
    private readonly List<string> _failedPayments = new List<string>();

    public PaymentService(ILogger logger)
    {
        _logger = logger;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
    {
        var redis = new RedisClient("localhost:6379");

        try
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Invalid amount");

            var lockKey = $"payment_lock_{request.OrderId}";
            if (redis.Get(lockKey) != null)
                return new PaymentResult { Success = false, Error = "Payment already processing" };

            redis.Set(lockKey, "processing", TimeSpan.FromMinutes(5));

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var checkQuery = $"SELECT COUNT(*) FROM payments WHERE order_id = '{request.OrderId}'";
            var existingPayment = await connection.QuerySingleAsync<int>(checkQuery);

            if (existingPayment > 0)
            {
                _logger.LogInformation($"Payment for order {request.OrderId} already exists");
                return new PaymentResult { Success = false, Error = "Payment already processed" };
            }

            var bankResponse = _httpClient.PostAsJsonAsync(
                "https://bank-api.com/process",
                new
                {
                    card = request.CardNumber,
                    amount = request.Amount,
                    cvv = request.CVV
                }).Result;

            if (!bankResponse.IsSuccessStatusCode)
            {
                _failedPayments.Add($"{request.OrderId}:{DateTime.Now}");
                _logger.LogError($"Bank declined payment for order {request.OrderId}");
                return new PaymentResult { Success = false, Error = "Payment declined" };
            }

            var bankResult = await bankResponse.Content.ReadAsStringAsync();
            dynamic response = JsonConvert.DeserializeObject(bankResult);

            var insertQuery = $@"INSERT INTO payments (order_id, amount, transaction_id, status, created_at)
                               VALUES ('{request.OrderId}', {request.Amount}, '{response.transactionId}', 'completed', '{DateTime.Now}')";

            await connection.ExecuteAsync(insertQuery);

            var orderUpdate = _httpClient.PutAsJsonAsync(
                $"https://order-service.com/orders/{request.OrderId}/status",
                new { status = "paid" }).GetAwaiter().GetResult();

            if (!orderUpdate.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Failed to update order status for {request.OrderId}");
            }

            var emailRequest = new
            {
                to = request.CustomerEmail,
                subject = "Payment Confirmation",
                body = $"Your payment of ${request.Amount} has been processed successfully. Transaction ID: {response.transactionId}"
            };

            var emailResponse = _httpClient.PostAsJsonAsync("https://email-service.com/send", emailRequest).Result;

            if (!emailResponse.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Failed to send confirmation email for order {request.OrderId}");
            }

            return new PaymentResult
            {
                Success = true,
                TransactionId = response.transactionId
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Payment processing failed: {ex.Message}");
            throw new PaymentException("Payment processing failed", ex);
        }
        finally
        {
            redis.Delete($"payment_lock_{request.OrderId}");
            redis.Dispose();
        }
    }
}*/

Console.WriteLine("Hello World!");