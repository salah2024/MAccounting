using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.ProductSection.Category.Forms.InsertNewCategory;

public class NewCategoryFrm
{
    public Guid? ParentId { get; set; }
    [Display(Name = "Title")]
    [Required]
    public string Name { get; set; }
    [MaxLength(200)]
    public string? Description { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
}