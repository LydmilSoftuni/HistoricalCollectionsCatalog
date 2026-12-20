using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HistoryCatalog.Models;

public class Collection
{
    public int Id { get; set; }

    [Display(Name = "Име")]
    [Required(ErrorMessage = "Въведете име.")]
    [MaxLength(200, ErrorMessage = "Името може да съдържа до 200 символа.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    [MaxLength(2000, ErrorMessage = "Описанието може да съдържа до 2000 символа.")]
    public string? Description { get; set; }

    [Display(Name = "Институция")]
    [Range(1, int.MaxValue, ErrorMessage = "Изберете институция.")]
    public int InstitutionId { get; set; }
    [ValidateNever]
    public Institution Institution { get; set; } = null!;

    [ValidateNever]
    public ICollection<Exhibit> Exhibits { get; set; } = new List<Exhibit>();
}
