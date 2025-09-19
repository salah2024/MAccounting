using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;

public class RequestGetDetailUserGroupForEditDto
{
    [Display(Name = "شناسه گروه")]
    [Required(ErrorMessage = "وارد کردن شناسه گروه الزامی می باشد")]
    public Guid UserGroupId { get; set; }
}