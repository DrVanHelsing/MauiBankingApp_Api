using MauiBankingExercise.Configurations;
using MauiBankingExercise.Interface;
using MauiBankingExercise.Models;
using System.Text.Json;
using System.Text;

namespace MauiBankingExercise.Services
{
    /// <summary>
    /// Concrete implementation of IBankingService that communicates with the RESTful Banking API.
    /// Encapsulates all HTTP concerns (serialization, endpoints, error handling) so that
    /// view models remain clean and focused on presentation logic.
    /// </summary>
    public class BankingApiService : IBankingService, IDisposable
    {
        private readonly HttpClient _httpClient;          // Shared HttpClient instance for connection reuse
        private readonly ApplicationSettings _settings;   // Provides the base service URL

        public BankingApiService(ApplicationSettings settings)
        {
            _settings = settings;
#if DEBUG
            // In development we relax certificate validation to simplify working with self-signed / local certs.
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (m, c, ch, e) => true,
                UseProxy = false,
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };
            _httpClient = new HttpClient(handler);
#else
            _httpClient = new HttpClient();
#endif
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.Timeout = TimeSpan.FromSeconds(60);               // Reasonable upper bound for mobile networks
            _httpClient.BaseAddress = new Uri(_settings.ServiceUrl);      // Base endpoint (e.g., http://10.0.2.2:5224/)
        }

        // Shared JSON (de)serialization options for consistent payload handling
        private JsonSerializerOptions JsonOptions => new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
        };

        /// <summary>
        /// Helper for GET requests that centralizes minor logging / future cross-cutting behavior.
        /// </summary>
        private async Task<HttpResponseMessage> SafeGetAsync(string relativePath)
        {
            return await _httpClient.GetAsync(relativePath);
        }

        public IBankingService CreateBankingService() => this;
        public void InitializeDatabase() { }
        public Task SeedDatabaseAsync() => Task.CompletedTask;

        #region Customers
        /// <summary>
        /// Retrieves all customers from the API.
        /// </summary>
        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            try
            {
                var resp = await SafeGetAsync("api/Customers");
                if (!resp.IsSuccessStatusCode) return new List<Customer>();
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Customer>>(json, JsonOptions) ?? new List<Customer>();
            }
            catch
            {
                return new List<Customer>();
            }
        }

        /// <summary>
        /// Retrieves a customer by their unique identifier.
        /// </summary>
        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            try
            {
                var resp = await SafeGetAsync($"api/Customers/{customerId}");
                if (!resp.IsSuccessStatusCode) return null;
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Customer>(json, JsonOptions);
            }
            catch { return null; }
        }

        /// <summary>
        /// Creates a new customer record.
        /// </summary>
        public async Task<Customer?> CreateCustomerAsync(Customer customer)
        {
            try
            {
                var content = new StringContent(JsonSerializer.Serialize(customer), Encoding.UTF8, "application/json");
                using var resp = await _httpClient.PostAsync("api/Customers", content);
                if (!resp.IsSuccessStatusCode) return null;
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Customer>(json, JsonOptions);
            }
            catch { return null; }
        }

        /// <summary>
        /// Updates an existing customer record.
        /// </summary>
        public async Task<Customer?> UpdateCustomerAsync(Customer customer)
        {
            try
            {
                var content = new StringContent(JsonSerializer.Serialize(customer), Encoding.UTF8, "application/json");
                using var resp = await _httpClient.PutAsync($"api/Customers/{customer.CustomerId}", content);
                return resp.IsSuccessStatusCode ? customer : null;
            }
            catch { return null; }
        }

        /// <summary>
        /// Deletes a customer record.
        /// </summary>
        public async Task<bool> DeleteCustomerAsync(int customerId)
        {
            try
            {
                using var resp = await _httpClient.DeleteAsync($"api/Customers/{customerId}");
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        /// <summary>
        /// Searches for customers by a search term that can match first name, last name, or email.
        /// </summary>
        public async Task<List<Customer>> SearchCustomersAsync(string searchTerm)
        {
            var all = await GetAllCustomersAsync();
            if (string.IsNullOrWhiteSpace(searchTerm)) return all;
            searchTerm = searchTerm.ToLowerInvariant();
            return all.Where(c => (c.FirstName ?? string.Empty).ToLowerInvariant().Contains(searchTerm) ||
                                  (c.LastName ?? string.Empty).ToLowerInvariant().Contains(searchTerm) ||
                                  (c.Email ?? string.Empty).ToLowerInvariant().Contains(searchTerm))
                        .ToList();
        }
        #endregion

        #region Accounts
        /// <summary>
        /// Retrieves all accounts associated with a specific customer.
        /// </summary>
        public async Task<List<Account>> GetAccountsByCustomerIdAsync(int customerId)
        {
            try
            {
                var resp = await SafeGetAsync($"api/Accounts/customer/{customerId}");
                if (!resp.IsSuccessStatusCode) return new List<Account>();
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Account>>(json, JsonOptions) ?? new List<Account>();
            }
            catch { return new List<Account>(); }
        }

        /// <summary>
        /// Retrieves an account by its unique identifier.
        /// </summary>
        public async Task<Account?> GetAccountByIdAsync(int accountId)
        {
            try
            {
                var resp = await SafeGetAsync($"api/Accounts/{accountId}");
                if (!resp.IsSuccessStatusCode) return null;
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Account>(json, JsonOptions);
            }
            catch { return null; }
        }

        /// <summary>
        /// Creates a new account record.
        /// </summary>
        public async Task<Account?> CreateAccountAsync(Account account)
        {
            try
            {
                var content = new StringContent(JsonSerializer.Serialize(account), Encoding.UTF8, "application/json");
                using var resp = await _httpClient.PostAsync("api/Accounts", content);
                if (!resp.IsSuccessStatusCode) return null;
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Account>(json, JsonOptions);
            }
            catch { return null; }
        }

        /// <summary>
        /// Updates an existing account record.
        /// </summary>
        public async Task<Account?> UpdateAccountAsync(Account account)
        {
            try
            {
                var content = new StringContent(JsonSerializer.Serialize(account), Encoding.UTF8, "application/json");
                using var resp = await _httpClient.PutAsync($"api/Accounts/{account.AccountId}", content);
                return resp.IsSuccessStatusCode ? account : null;
            }
            catch { return null; }
        }

        /// <summary>
        /// Deletes an account record.
        /// </summary>
        public async Task<bool> DeleteAccountAsync(int accountId)
        {
            try
            {
                using var resp = await _httpClient.DeleteAsync($"api/Accounts/{accountId}");
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }
        #endregion

        #region Transactions
        /// <summary>
        /// Retrieves all transactions associated with a specific account.
        /// </summary>
        public async Task<List<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
        {
            try
            {
                var resp = await SafeGetAsync($"api/Transactions/account/{accountId}");
                if (!resp.IsSuccessStatusCode) return new List<Transaction>();
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Transaction>>(json, JsonOptions) ?? new List<Transaction>();
            }
            catch { return new List<Transaction>(); }
        }

        /// <summary>
        /// Retrieves a transaction by its unique identifier.
        /// </summary>
        public async Task<Transaction?> GetTransactionByIdAsync(int transactionId)
        {
            try
            {
                var resp = await SafeGetAsync($"api/Transactions/{transactionId}");
                if (!resp.IsSuccessStatusCode) return null;
                var json = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Transaction>(json, JsonOptions);
            }
            catch { return null; }
        }

        public Task<Transaction?> UpdateTransactionByIdAsync(int transactionId, Transaction updatedTransaction) => Task.FromResult<Transaction?>(null);

        /// <summary>
        /// Creates a new transaction record (either deposit or withdrawal).
        /// </summary>
        public async Task<bool> CreateTransactionAsync(int accountId, decimal amount, string transactionType)
        {
            try
            {
                // Map human readable type to numeric id expected by API (1=Deposit, 2=Withdrawal)
                int typeId = transactionType.Equals("Withdrawal", StringComparison.OrdinalIgnoreCase) ? 2 : 1;
                
                // For withdrawals, ensure amount is negative; for deposits, ensure it's positive
                if (typeId == 2) // Withdrawal
                {
                    amount = -Math.Abs(amount); // Force negative
                }
                else // Deposit
                {
                    amount = Math.Abs(amount); // Force positive
                }

                var transaction = new Transaction
                {
                    AccountId = accountId,
                    Amount = amount,
                    TransactionTypeId = typeId,
                    Description = $"{transactionType} transaction",
                    TransactionDate = DateTime.UtcNow
                };

                var json = JsonSerializer.Serialize(transaction, JsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                // Add debug logging
                System.Diagnostics.Debug.WriteLine($"Sending transaction JSON: {json}");
                
                var resp = await _httpClient.PostAsync("api/Transactions", content);
                
                if (!resp.IsSuccessStatusCode)
                {
                    // Log the error response for debugging
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Error: {resp.StatusCode} - {errorContent}");
                    return false;
                }
                
                return true;
            }
            catch (Exception ex)
            { 
                System.Diagnostics.Debug.WriteLine($"CreateTransactionAsync Exception: {ex}");
                return false; 
            }
        }

        /// <summary>
        /// Validates whether a withdrawal can be performed without violating account limits (e.g., overdraft).
        /// </summary>
        public async Task<bool> ValidateWithdrawalAsync(int accountId, decimal amount)
        {
            try
            {
                var payload = new { AccountId = accountId, Amount = amount };
                var json = JsonSerializer.Serialize(payload, JsonOptions);
                var resp = await _httpClient.PostAsync("api/Transactions/validate-withdrawal", new StringContent(json, Encoding.UTF8, "application/json"));
                if (!resp.IsSuccessStatusCode) return false;
                var body = await resp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(body, JsonOptions);
            }
            catch { return false; }
        }
        #endregion

        public void LoadData() { }
        public void SaveData() { }
        public void Dispose() => _httpClient.Dispose();
    }
}
