using SmartHomes.Models.Domain;
using System.ComponentModel.DataAnnotations;
namespace SmartHomes.ViewModels;
public class PostHomeViewModel
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Province { get; set; } = string.Empty;

    [Required]
    public string District { get; set; } = string.Empty;

    [Required]
    public string Area { get; set; } = string.Empty;

    [Required]
    [Range(1, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, 20)]
    public int Bedrooms { get; set; }

    [Range(0, 20)]
    public int Bathrooms { get; set; }

    [Required]
    [Range(1, 100000)]
    public int AreaSize { get; set; }

    [Required]
    public bool IsForRent { get; set; }

    public IFormFile? Images { get; set; }
    // Only relevant if IsForRent = true
    public RentPeriod? RentPeriod { get; set; }
    public double? Latitude { get;  set; }
    public double? Longitude { get;  set; }
}
