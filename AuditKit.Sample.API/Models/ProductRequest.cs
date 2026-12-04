using System.ComponentModel.DataAnnotations;

namespace AuditKit.Sample.API.Models;

/// <summary>
/// Holds product create and update data.
/// </summary>
public sealed class ProductRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(200)]
    public string? InternalCode { get; set; }
}