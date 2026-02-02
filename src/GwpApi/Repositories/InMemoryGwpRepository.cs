using GwpApi.Models;
using System.Collections.Concurrent;

namespace GwpApi.Repositories;


public class InMemoryGwpRepository : IGwpRepository
{
    private readonly ConcurrentBag<GwpRecord> _gwpRecords;
    private readonly ILogger<InMemoryGwpRepository> _logger;

    public InMemoryGwpRepository(
        IEnumerable<GwpRecord> gwpRecords,
        ILogger<InMemoryGwpRepository> logger)
    {
        _gwpRecords = new ConcurrentBag<GwpRecord>(gwpRecords);
        _logger = logger;
        _logger.LogInformation("Initialized InMemoryGwpRepository with {Count} records", _gwpRecords.Count);
    }

    public Task<IEnumerable<GwpRecord>> GetGwpRecordsAsync(
        string country,
        IEnumerable<string> linesOfBusiness)
    {
        var lobSet = new HashSet<string>(linesOfBusiness, StringComparer.OrdinalIgnoreCase);
        
        var records = _gwpRecords
            .Where(r => r.Country.Equals(country, StringComparison.OrdinalIgnoreCase))
            .Where(r => lobSet.Contains(r.Lob))
            .ToList();

        return Task.FromResult<IEnumerable<GwpRecord>>(records);
    }

}
