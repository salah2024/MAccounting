using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.DefaultValues;

[Table("tblDefaultValues")]
public class clsDefaultValues:clsBaseEntity
{
    [Required]
    public string Key { get; set; }
    [Required]
    public string Value { get; set; }
    [Required]
    public string RelatedTo { get; set; }

    /// <summary>
    /// نوع 
    /// Value 
    /// را مشخص مینماید، مثلا درصد، عدد
    /// 
    /// </summary>
    [ForeignKey("clsBaseInfo")]
    public Guid BaseInfoId { get; set; }
    public virtual clsBaseInfo BaseInfo { get; set; }

}