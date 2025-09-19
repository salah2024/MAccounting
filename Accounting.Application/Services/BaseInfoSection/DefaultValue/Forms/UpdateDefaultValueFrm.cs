using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Forms;

public class UpdateDefaultValueFrm
{
    public Guid DefaultValueId { get; set; } 
    [Required]
    public string Key { get; set; }
    [Required]
    public string Value { get; set; }
    [Required]
    public string RelatedTo { get; set; }
}