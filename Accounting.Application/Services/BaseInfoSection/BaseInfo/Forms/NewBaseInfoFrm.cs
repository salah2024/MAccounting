using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.InsertNewBaseInfo;

public class NewBaseInfoFrm
{
    [Required]
    public string Name { get; set; }
    public string? Description { get; set; }
    [Required]
    public Guid BaseInfoTypeId { get; set; }
}