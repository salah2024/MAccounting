using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Forms.InsertNewBaseInfoType;

public class NewBaseInfoTypeFrm
{
    [Required]
    public string Name { get; set; }
    public string? Description { get; set; }
}