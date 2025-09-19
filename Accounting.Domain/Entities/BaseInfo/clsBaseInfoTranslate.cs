using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BaseInfo;

[Table("tblBaseInfoTranslate")]
public class clsBaseInfoTranslate : clsBaseEntity
{
    [ForeignKey("BaseInfo")]
    public Guid BaseInfoId { get; set; }
    public clsBaseInfo BaseInfo { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}