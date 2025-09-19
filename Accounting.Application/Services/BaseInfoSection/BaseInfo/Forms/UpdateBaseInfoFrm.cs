using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.UpdateBaseInfo;

public class UpdateBaseInfoFrm
{
    [Required]
    public Guid BaseInfoId { get; set; }
    [Required]
    public string Name { get; set; }
    public string Description { get; set; }
}