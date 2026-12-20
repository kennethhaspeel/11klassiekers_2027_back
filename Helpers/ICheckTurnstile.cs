using _11klassiekers_2027_back.Models;

namespace _11klassiekers_2027_back.Helpers
{
    public interface ICheckTurnstile
    {
        Task VerifyTokenAsync(string token, CancellationToken cancellationToken);
    }

    public class CheckTurnstile : ICheckTurnstile
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly string _turnstileSecret;
        private readonly string _verwachteHostname;
        public CheckTurnstile(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _turnstileSecret = configuration["Turnstile:SecretKey"] ?? throw new InvalidOperationException("Turnstile-secret ontbreekt.");
            _verwachteHostname = configuration["Turnstile:Hostname"] ?? throw new InvalidOperationException("Turnstile-hostname ontbreekt.");
        }
        public async Task VerifyTokenAsync(string token, CancellationToken cancellationToken)
        {
           
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("secret", _turnstileSecret),
                new KeyValuePair<string, string>("response", token)
            });
            var response = await _httpClient.PostAsync("https://challenges.cloudflare.com/turnstile/v0/siteverify", content, cancellationToken);
            response.EnsureSuccessStatusCode();
            var resultaat = await response.Content.ReadFromJsonAsync<TurnstileResponse>(cancellationToken: cancellationToken);
            if (resultaat is null || !resultaat.Success || !string.Equals(resultaat.Hostname,_verwachteHostname,StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Ongeldige Turnstile-respons.");
            }

        }
    }
}
