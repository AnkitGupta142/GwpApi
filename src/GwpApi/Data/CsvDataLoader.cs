using CsvHelper;
using CsvHelper.Configuration;
using GwpApi.Models;
using System.Globalization;

namespace GwpApi.Data;

/// <summary>
/// CSV data loader for GWP records
/// </summary>
public class CsvDataLoader
{
    private readonly ILogger<CsvDataLoader> _logger;

    public CsvDataLoader(ILogger<CsvDataLoader> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Loads GWP records from a CSV file
    /// </summary>
    /// <param name="filePath">Path to the CSV file</param>
    /// <returns>Collection of GWP records</returns>
    public async Task<IEnumerable<GwpRecord>> LoadFromCsvAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            _logger.LogError("CSV file not found at path: {FilePath}", filePath);
            throw new FileNotFoundException($"CSV file not found: {filePath}");
        }

        try
        {
            _logger.LogInformation("Loading GWP data from {FilePath}", filePath);

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                TrimOptions = TrimOptions.Trim,
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);

            csv.Context.RegisterClassMap<GwpRecordMap>();
            
            var records = new List<GwpRecord>();
            
            await foreach (var record in csv.GetRecordsAsync<GwpRecord>())
            {
                records.Add(record);
            }

            _logger.LogInformation("Successfully loaded {Count} records from CSV", records.Count);
            
            return records;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading CSV file from {FilePath}", filePath);
            throw new InvalidOperationException($"Failed to load CSV data: {ex.Message}", ex);
        }
    }
}

/// <summary>
/// CSV mapping  for GwpRecord
/// </summary>
public sealed class GwpRecordMap : ClassMap<GwpRecord>
{
    public GwpRecordMap()
    {
        Map(m => m.Country).Name("country");
        Map(m => m.Lob).Name("lob");
        Map(m => m.Year).Name("year");
        Map(m => m.Gwp).Name("gwp");
    }
}
