using System.ComponentModel.DataAnnotations;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblCategory")]
public class clsCategory : clsBaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; }
    public string? Description { get; set; }
    [ForeignKey("Category")]
    public Guid? ParentId { get; set; }
    public virtual clsCategory? Category { get; set; }
    public string Code { get; set; }
    public bool IsActive { get; set; }
    public ICollection<clsCategoryGuild> CategoryGuilds { get; set; }
    public virtual ICollection<clsProduct> Products { get; set; }
    public virtual ICollection<clsCategoryOffCommission> CategoryOffCommissions { get; set; }
    public virtual ICollection<clsCategoryMedia> CategoryMedias { get; set; }
    public ICollection<clsCategory> Children { get; set; }
    public ICollection<clsCategoryTranslate> CategoryTranslates { get; set; }
}