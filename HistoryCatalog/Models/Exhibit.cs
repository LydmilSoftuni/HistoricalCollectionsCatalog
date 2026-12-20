using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HistoryCatalog.Models;

public class Exhibit
{
    public int Id { get; set; }

    [Display(Name = "Име")]
    [Required(ErrorMessage = "Въведете име.")]
    [MaxLength(200, ErrorMessage = "Името може да съдържа до 200 символа.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    [MaxLength(2000, ErrorMessage = "Описанието може да съдържа до 2000 символа.")]
    public string? Description { get; set; }

    [Display(Name = "Колекция")]
    [Range(1, int.MaxValue, ErrorMessage = "Изберете колекция.")]
    public int CollectionId { get; set; }
    [ValidateNever]
    public Collection Collection { get; set; } = null!;

    [Display(Name = "Категория")]
    [Range(1, int.MaxValue, ErrorMessage = "Изберете категория.")]
    public int CategoryId { get; set; }
    [ValidateNever]
    public Category Category { get; set; } = null!;

    [Display(Name = "Исторически период")]
    [Range(1, int.MaxValue, ErrorMessage = "Изберете исторически период.")]
    public int HistoricalPeriodId { get; set; }
    [ValidateNever]
    public HistoricalPeriod HistoricalPeriod { get; set; } = null!;


}
