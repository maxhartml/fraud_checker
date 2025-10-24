namespace FraudChecker;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // enable controllers
        builder.Services.AddControllers();

        var app = builder.Build();

        // HTTP-only for now while learning
        // app.UseHttpsRedirection();

        // app.UseAuthorization();

        app.MapControllers();

        // keep the tiny ping endpoint for smoke tests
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
