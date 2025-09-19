using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.FieldsForFilter;

[Table("tblFieldsForFilter")]
public class clsFieldsForFilter:clsBaseEntity
{
    public string ObjectName { get; set; }
    public string FieldsName { get; set; }
    public string Description { get; set; }
}