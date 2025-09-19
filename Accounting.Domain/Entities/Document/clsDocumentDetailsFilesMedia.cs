using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentDetailsFiles")]
public class clsDocumentDetailsFilesMedia:clsBaseEntity
{
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public virtual clsDocumentDetails DocumentDetails { get; set; }
    public int FileNum { get; set; }
    public string FileName { get; set; }
    //public string FilePath { get; set; }
    //public string ContentType { get; set; }
    //public string FileLength { get; set; }
    public DateTime FileDate { get; set; }
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    public int Order { get; set; }
    //موقع درج  چه ریویو ای در جزییات سند فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که جزییات سند فعال در موقع درج این رکورد کدام بوده است
    public long DocumentDetailsReviewNumber { get; set; }

}