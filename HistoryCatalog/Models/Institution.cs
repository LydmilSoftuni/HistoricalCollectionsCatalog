using System.ComponentModel.DataAnnotations;

namespace HistoryCatalog.Models;

public class Institution
{
    public int Id { get; set; }
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    // Например: музей или училище.
    [Required, MaxLength(50)]
    public string Type { get; set; } = string.Empty;
    public ICollection<Collection> Collections { get; set; } = new List<Collection>();
}

