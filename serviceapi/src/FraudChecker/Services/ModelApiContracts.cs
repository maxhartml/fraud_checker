namespace FraudChecker.Services
{
    // What we POST to Python
    public class ModelApiRequest
    {
        public decimal claim_amount { get; set; }
        public int claimant_age { get; set; }
        public int previous_claims { get; set; }
    }

    // What Python returns
    public class ModelApiResponse
    {
        public double probability { get; set; }
        public string? model_version { get; set; }
    }
}
