using System.ComponentModel.DataAnnotations;

namespace CLDV6212POE.SharedStorage.Models;

public class Product
{
    [Required]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 999999)]
    public decimal Price { get; set; } = 0M;

    public string ImageUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
