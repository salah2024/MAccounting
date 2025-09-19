using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BaseInfo;

[Table("tblBaseInfoTypeTranslate")]
public class clsBaseInfoTypeTranslate:clsBaseEntity
{
    [ForeignKey("BaseInfoType")]
    public Guid BaseInfoTypeId { get; set; }
    public clsBaseInfoType BaseInfoType { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}