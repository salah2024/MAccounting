using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroup;

public class RequestUpdateUserGroupDto
{
    [Required]
    public Guid UserGroupId { get; set; }
    [Display(Name = "نام گروه ")]
    [Required(ErrorMessage = "وارد کردن نام گروه الزامی می باشد")]
    public string Name { get; set; }
    [Display(Name = "رنگ ")]
    [Required(ErrorMessage = "وارد کردن رنگ الزامی می باشد")]
    public string Color { get; set; }
    public string Description { get; set; }
}