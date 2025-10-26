using System.Threading;
using System.Threading.Tasks;
using FraudChecker.Dtos;

namespace FraudChecker.Services
{
    public interface IModelClient
    {
        Task<double> GetFraudProbabilityAsync(ClaimRequestDto request, CancellationToken ct);
    }
}
