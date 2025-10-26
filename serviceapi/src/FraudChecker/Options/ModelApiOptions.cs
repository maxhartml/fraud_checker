namespace FraudChecker.Options
{
    public class ModelApiOptions
    {
        public string BaseUrl { get; set; } = "http://localhost:8000";
        public int TimeoutSeconds { get; set; } = 2;
        public string ApiKey { get; set; } = string.Empty;
    }
}
