using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblTask")]
public class clsTask:clsBaseEntity
{
    public Guid? ParentId { get;set; }
    [Display(Name="عنوان وظیفه")]
    [MaxLength(50)]
    [Required]
    public string Name { get;set; }
        
    [Display(Name = "توضیحات")]
    [MaxLength(200)]
    public string? Description { get;set; }
    public virtual ICollection<clsRoleTask> RoleTasks { get; set; }
    public virtual ICollection<clsFunctionsRelatedToTask> FunctionsRelatedToTasks { get; set; }
    public virtual ICollection<clsTaskTranslate> TaskTranslates { get; set; }
}