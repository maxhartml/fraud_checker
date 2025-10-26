using System.Net;
using FraudChecker.Options;
using FraudChecker.Services;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;

namespace FraudChecker;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // 1) Controllers (API endpoints)
        builder.Services.AddControllers();

        // 2) Bind ModelApi options from configuration ("ModelApi" section)
        builder.Services.Configure<ModelApiOptions>(builder.Configuration.GetSection("ModelApi"));

        // 3) Register a typed HttpClient with Polly policies
        builder.Services.AddHttpClient<IModelClient, ModelClient>((sp, http) =>
        {
            // resolve options
            var opts = sp.GetRequiredService<IOptions<ModelApiOptions>>().Value;

            http.BaseAddress = new Uri(opts.BaseUrl);
            http.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);

            // Good practice: accept JSON
            http.DefaultRequestHeaders.Accept.Clear();
            http.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        })
        // Add a short timeout policy (belt + braces; complements HttpClient.Timeout)
        .AddPolicyHandler(Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(2)))
        // Retry transient 5xx/408 up to 2 times, with small backoff
        .AddPolicyHandler(HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == HttpStatusCode.RequestTimeout)
            .WaitAndRetryAsync(2, retryAttempt => TimeSpan.FromMilliseconds(150 * retryAttempt)));

        var app = builder.Build();

        // HTTP-only while learning
        // app.UseHttpsRedirection();

        // app.UseAuthorization();

        app.MapControllers();

        app.MapGet("/ping", () =>
            Results.Ok(new { status = "ok", service = "FraudChecker", timeUtc = DateTime.UtcNow }));

        app.Run();
    }
}
