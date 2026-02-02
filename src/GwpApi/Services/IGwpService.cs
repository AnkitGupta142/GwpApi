using GwpApi.Models;

namespace GwpApi.Services;

public interface IGwpService
{
    /// <summary>
    /// Calculates average GWP for specified country and LIB over the years
    /// </summary>
    /// <param name="request">Request</param>
    /// <returns>mapping of line of business to average GWP</returns>
    Task<GwpResponse> CalculateAverageGwpAsync(GwpRequest request);
}
