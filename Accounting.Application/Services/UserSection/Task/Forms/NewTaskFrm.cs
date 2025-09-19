using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.Task.Forms;

public class NewTaskFrm
{
    public Guid ParentId { get; set; }
    [Display(Name = "عنوان وظیفه")]
    [MaxLength(50)]
    [Required]
    public string Name { get; set; }
    [Display(Name = "توضیحات")]
    [MaxLength(200)]
    public string Description { get; set; }

}