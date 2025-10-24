namespace FraudChecker;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // 1) Add MVC controller support (we'll add real controllers next lesson)
        builder.Services.AddControllers();

        // (Optional) OpenAPI/Swagger later. Keeping it disabled for now to reduce noise.
        // builder.Services.AddEndpointsApiExplorer();
        // builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // We are running HTTP-only while learning, so leave HTTPS redirection off:
        // app.UseHttpsRedirection();

        // No auth yet; we’ll add it later when useful
        // app.UseAuthorization();

        // Map attribute-routed controllers (even if we don't have any yet)
        app.MapControllers();

        // A tiny health-style endpoint so you can curl something immediately
        app.MapGet("/ping", () =>
            Results.Ok(new
            {
                status = "ok",
                service = "FraudChecker",
                timeUtc = DateTime.UtcNow
            }));

        app.Run();
    }
}
