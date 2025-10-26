using Microsoft.AspNetCore.Mvc;
using FraudChecker.Dtos;
using FraudChecker.Services;

namespace FraudChecker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsController : ControllerBase
    {
        private readonly IModelClient _modelClient;

        public ClaimsController(IModelClient modelClient)
        {
            _modelClient = modelClient;
        }

        // POST /api/claims/check
        [HttpPost("check")]
        public async Task<ActionResult<PredictionResponseDto>> Check([FromBody] ClaimRequestDto request, CancellationToken ct)
        {
            // If we reach here, request DTO is valid (thanks to [ApiController] + DataAnnotations)

            // Call Python model via our resilient client
            double probability;
            try
            {
                probability = await _modelClient.GetFraudProbabilityAsync(request, ct);
            }
            catch (TaskCanceledException)
            {
                // Timed out or cancelled
                return StatusCode(504, new { message = "Model service timed out." });
            }
            catch (HttpRequestException ex)
            {
                // Network/HTTP errors (after retries)
                return StatusCode(502, new { message = "Model service unavailable.", detail = ex.Message });
            }

            var riskBand = ComputeRiskBand(probability);

            var response = new PredictionResponseDto
            {
                Probability = probability,
                RiskBand = riskBand,
                CreatedAtUtc = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };

            return Ok(response);
        }

        // Same bands as before
        private static string ComputeRiskBand(double p)
        {
            if (p >= 0.80) return "High";
            if (p >= 0.50) return "Medium";
            return "Low";
        }
    }
}
