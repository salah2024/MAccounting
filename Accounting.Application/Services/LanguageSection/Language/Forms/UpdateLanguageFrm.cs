using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.LanguageSection.Language.Forms;

public class UpdateLanguageFrm
{
    public Guid LanguageId { get; set; }
    [Required]
    [Display(Name = "Title")]
    [MaxLength(50)]
    public string Name { get; set; }
    [Display(Name = "Description")]
    [MaxLength(200)]
    public string Description { get; set; }
}