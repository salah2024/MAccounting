using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.DataBaseBackUp;

[Table("tblBackUpHistory")]
public class clsBackUpHistory:clsBaseEntity
{
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public int Year { get; set; }
    public string? Description { get; set; }
}