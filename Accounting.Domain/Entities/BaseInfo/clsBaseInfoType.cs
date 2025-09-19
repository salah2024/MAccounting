using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BaseInfo;

[Table("tblBaseInfoType")]
public class clsBaseInfoType:clsBaseEntity
{
    [Required]
    public string  Name { get; set; }
    public string? Description { get; set; }
    public ICollection<clsBaseInfoTypeTranslate> BaseInfoTypeTranslates { get; set; }
    public virtual ICollection<clsBaseInfo> BaseInfos { get; set; }
}