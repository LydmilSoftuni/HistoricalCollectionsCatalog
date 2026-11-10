using System.ComponentModel.DataAnnotations;

namespace HistoryCatalog.Models;

public class Exhibit
{
    public int Id { get; set; }
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    public int CollectionId { get; set; }
    public Collection Collection { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public int HistoricalPeriodId { get; set; }
    public HistoricalPeriod HistoricalPeriod { get; set; } = null!;
}

