using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Media;

[Table("tblMedia")]
public class clsMedia:clsBaseEntity
{
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string? Description { get; set; }
    public string ContentType { get; set; }
    public string FileLength { get; set; }
    public string? Extension { get; set; }
    public string? LocalPath { get; set; }
    public string? DownloadUrl { get; set; }
    
    [ForeignKey("MediaType")]
    public Guid MediaTypeId { get; set; }
    public clsBaseInfo MediaType { get; set; }
    public virtual ICollection<clsProductModelMedia> ProductModelMedias { get; set; }
    public virtual ICollection<clsUserInfoMedia> UserInfoMedias { get; set; }
    public virtual ICollection<clsCustomerPlaceMedia> CustomerPlaceMedias { get; set; }
}