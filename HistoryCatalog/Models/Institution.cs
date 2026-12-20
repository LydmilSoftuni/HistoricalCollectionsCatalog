using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HistoryCatalog.Models;

public class Institution
{
    public int Id { get; set; }

    [Display(Name = "Име")]
    [Required(ErrorMessage = "Въведете име.")]
    [MaxLength(200, ErrorMessage = "Името може да съдържа до 200 символа.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    [MaxLength(2000, ErrorMessage = "Описанието може да съдържа до 2000 символа.")]
    public string? Description { get; set; }

    [Display(Name = "Вид институция")]
    [Required(ErrorMessage = "Изберете вид институция.")]
    [MaxLength(50, ErrorMessage = "Видът може да съдържа до 50 символа.")]
    [RegularExpression("^(Музей|Училище)$", ErrorMessage = "Изберете Музей или Училище.")]
    public string Type { get; set; } = string.Empty;


    [ValidateNever]
    public ICollection<Collection> Collections { get; set; } = new List<Collection>();
}
