using System.ComponentModel.DataAnnotations;

namespace HistoryCatalog.Models;

public class Collection
{
    public int Id { get; set; }
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    public int InstitutionId { get; set; }
    public Institution Institution { get; set; } = null!;
    public ICollection<Exhibit> Exhibits { get; set; } = new List<Exhibit>();
}

