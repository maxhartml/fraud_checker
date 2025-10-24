using Microsoft.AspNetCore.Mvc;
using FraudChecker.Dtos;

namespace FraudChecker.Controllers
{
    // [ApiController] turns on automatic model binding & validation
    // [Route] defines the base route for all actions in this controller
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsController : ControllerBase
    {
        // POST /api/claims/check
        [HttpPost("check")]
        public ActionResult<PredictionResponseDto> Check([FromBody] ClaimRequestDto request)
        {
            // If we reach here, [ApiController] has already validated the request DTO.
            // Any validation errors would have yielded a 400 with details automatically.

            // For today's lesson, stub the "model" result so we can test the API flow.
            // We'll replace this with the Python call in the next lesson.
            var probability = StubProbability(request);
            var riskBand = ComputeRiskBand(probability);

            var response = new PredictionResponseDto
            {
                Probability = probability,
                RiskBand = riskBand,
                CreatedAtUtc = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier // unique per-request id
            };

            // ActionResult<T> lets us return typed content with proper status codes.
            return Ok(response);
        }

        // --- Helpers for this lesson only ---

        private static double StubProbability(ClaimRequestDto r)
        {
            // A harmless deterministic stub:
            // scale amount (cap at 10k), previous claims have some weight, older age tends to be lower risk
            var amtScore = Math.Min((double)r.Amount / 10000.0, 1.0);
            var prevScore = Math.Min(r.PreviousClaims / 5.0, 1.0);
            var ageFactor = 1.0 - (Math.Clamp(r.Age, 18, 120) - 18) / 102.0; // 18 -> 1.0, 120 -> ~0.0

            var raw = 0.6 * amtScore + 0.3 * prevScore + 0.1 * ageFactor;

            // squish into (0..1) a bit more gently
            return Math.Round(Math.Clamp(raw, 0.0, 1.0), 4);
        }

        private static string ComputeRiskBand(double p)
        {
            if (p >= 0.80) return "High";
            if (p >= 0.50) return "Medium";
            return "Low";
        }
    }
}
