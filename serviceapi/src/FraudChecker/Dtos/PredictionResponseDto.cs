namespace FraudChecker.Dtos
{
    public class PredictionResponseDto
    {
        public double Probability { get; set; }
        public string RiskBand { get; set; } = "Unknown";
        public DateTime CreatedAtUtc { get; set; }
        public string RequestId { get; set; } = string.Empty;
    }
}
