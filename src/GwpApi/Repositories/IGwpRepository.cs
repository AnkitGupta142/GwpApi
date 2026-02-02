using GwpApi.Models;

namespace GwpApi.Repositories;


public interface IGwpRepository
{
    /// <summary>
    /// Gets GWP records for a specific country, lines of business, and year range
    /// </summary>
    /// <param name="country">Country code</param>
    /// <param name="linesOfBusiness">List of lines of business</param>
    /// <returns>Collection of matching GWP records</returns>
    Task<IEnumerable<GwpRecord>> GetGwpRecordsAsync(
        string country, 
        IEnumerable<string> linesOfBusiness);
}
