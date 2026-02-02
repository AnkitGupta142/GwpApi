namespace GwpApi.Models;

/// <summary>
///  single GWP record
/// </summary>
public class GwpRecord
{
    public string Country { get; set; } = string.Empty;
    public string Lob { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal Gwp { get; set; }
}
