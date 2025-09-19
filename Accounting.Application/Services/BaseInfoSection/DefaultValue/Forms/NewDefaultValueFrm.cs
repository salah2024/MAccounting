using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Forms;

public class NewDefaultValueFrm
{
    [Required]
    public string Key { get; set; }
    [Required]
    public string Value { get; set; }
    [Required]
    public string RelatedTo { get; set; }
    [Required]
    public Guid BaseInfoId { get; set; }
}