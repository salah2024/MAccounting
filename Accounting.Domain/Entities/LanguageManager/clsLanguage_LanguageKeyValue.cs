using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.LanguageManager;

[Table("tblLanguage_LanguageKeyValue")]
public class clsLanguage_LanguageKeyValue:clsBaseEntity
{
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public virtual clsBaseInfo language { get; set; }
    [ForeignKey("clsLanguageKeyValue")]
    public Guid LanguageKeyValueId { get; set; }
    public virtual clsLanguageKeyValue languageKeyValue { get; set; }
    public string Equal { get; set; }
}