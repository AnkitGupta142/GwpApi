using System.ComponentModel.DataAnnotations;

namespace GwpApi.Models;

/// <summary>
/// Request model for GWP average calculation
/// </summary>
public class GwpRequest
{
    /// <summary>
    /// Country code
    /// </summary>
    [Required(ErrorMessage = "Country code is required")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "Country code must be of 2 characters")]
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// List of lines of business
    /// </summary>
    [Required(ErrorMessage = "At least one line of business is required")]
    [MinLength(1, ErrorMessage = "At least one line of business must be specified")]
    public List<string> Lob { get; set; } = new();
}
