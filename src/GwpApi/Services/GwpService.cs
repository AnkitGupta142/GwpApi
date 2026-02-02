using GwpApi.Models;
using GwpApi.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace GwpApi.Services;

/// <summary>
/// Service implementation for GWP calculations with caching
/// </summary>
public class GwpService : IGwpService
{
    private readonly IGwpRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GwpService> _logger;
    private const int StartYear = 2008;
    private const int EndYear = 2015;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    public GwpService(
        IGwpRepository repository,
        IMemoryCache cache,
        ILogger<GwpService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<GwpResponse> CalculateAverageGwpAsync(GwpRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));
        var cacheKey = GenerateCacheKey(request);

        if (_cache.TryGetValue<GwpResponse>(cacheKey, out var cachedResult))
        {
            _logger.LogInformation("Cache found for key: {CacheKey}", cacheKey);
            return cachedResult!;
        }

        _logger.LogInformation("Cache is missing for key: {CacheKey}", cacheKey);

        // Retrieve data from repository
        var records = await _repository.GetGwpRecordsAsync(
            request.Country,
            request.Lob);

        var recordsList = records.ToList();

        if (!recordsList.Any())
        {
            _logger.LogWarning(
                "No records found for country={Country}, lobs={Lobs}",
                request.Country, string.Join(",", request.Lob));
            
            throw new InvalidOperationException(
                $"No data found for country '{request.Country}' with the specified lines of business");
        }

        // Calculate avg grouped by line of business
        var result = new GwpResponse();
        
        var groupedByLob = recordsList.GroupBy(
            r => r.Lob,
            StringComparer.OrdinalIgnoreCase);

        foreach (var group in groupedByLob)
        {
            var average = group.Average(r => r.Gwp);
            result[group.Key.ToLowerInvariant()]= Math.Round(average, 1);
            
            _logger.LogDebug(
                "Calculated average for {Lob}: {Average} (from {Count} records)",
                group.Key, average, group.Count());
        }

        // Verify all requested LOBs have data
        foreach (var lob in request.Lob)
        {
            if (!result.ContainsKey(lob.ToLowerInvariant()))
            {
                _logger.LogWarning(
                    "No data found for LOB '{Lob}' in country '{Country}'",
                    lob, request.Country);
                
                throw new InvalidOperationException(
                    $"No data found for line of business '{lob}' in country '{request.Country}'");
            }
        }

        // Cache the result
        _cache.Set(cacheKey, result, CacheDuration);
        _logger.LogInformation("Cached result for key: {CacheKey}", cacheKey);

        return result;
    }

    private static string GenerateCacheKey(GwpRequest request)
    {
        var sortedLobs = request.Lob
            .Select(l => l.ToLowerInvariant())
            .OrderBy(l => l);
        
        return $"gwp:{request.Country.ToLowerInvariant()}:{string.Join(",", sortedLobs)}";
    }
}
