using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FraudChecker.Dtos;
using FraudChecker.Options;
using Microsoft.Extensions.Options;

namespace FraudChecker.Services
{
    public class ModelClient : IModelClient
    {
        private readonly HttpClient _http;
        private readonly ModelApiOptions _options;

        public ModelClient(HttpClient httpClient, IOptions<ModelApiOptions> options)
        {
            _http = httpClient;
            _options = options.Value;
        }

        public async Task<double> GetFraudProbabilityAsync(ClaimRequestDto request, CancellationToken ct)
        {
            // Map public DTO to Python's expected payload
            var payload = new ModelApiRequest
            {
                claim_amount = request.Amount,
                claimant_age = request.Age,
                previous_claims = request.PreviousClaims
            };

            // Optional header for API key (we'll use later if we lock down FastAPI)
            if (!string.IsNullOrWhiteSpace(_options.ApiKey))
            {
                _http.DefaultRequestHeaders.Remove("X-API-Key");
                _http.DefaultRequestHeaders.Add("X-API-Key", _options.ApiKey);
            }

            using var response = await _http.PostAsJsonAsync("/predict", payload, ct);

            // Throws on non-success (so Polly's retry can trigger on 5xx)
            response.EnsureSuccessStatusCode();

            var modelResult = await response.Content.ReadFromJsonAsync<ModelApiResponse>(cancellationToken: ct);

            if (modelResult is null)
                throw new HttpRequestException("Model API returned empty body.");

            return modelResult.probability;
        }
    }
}
