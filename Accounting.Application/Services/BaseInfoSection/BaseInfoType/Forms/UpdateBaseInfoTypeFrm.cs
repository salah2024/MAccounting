using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Forms.UpdateBaseInfoType;

public class UpdateBaseInfoTypeFrm
{
    [Required]
    public Guid BaseInfoTypeId { get; set; }
    [Required]
    public string Name { get; set; }
    public string Description { get; set; }
}