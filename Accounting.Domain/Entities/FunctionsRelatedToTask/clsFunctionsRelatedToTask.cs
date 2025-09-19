using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.ToolsOnForm;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblFunctionsRelatedToTask")]
public class clsFunctionsRelatedToTask:clsBaseEntity
{
    [ForeignKey("clsTask")]
    public Guid TaskId { get; set; }
    public virtual clsTask Task { get; set; }
    /// <summary>
    /// ابزارهای استفاده در رو فرم ها در این قسمت آورده میشود
    /// همانند
    /// Button
    /// Table
    /// ComboBox
    /// </summary>
    [ForeignKey("BaseInfoToolsOnForm")]
    public Guid ToolsOnFormId { get; set; }
    public virtual clsBaseInfo BaseInfoToolsOnForm { get; set; }
    public string FunctionName { get; set; }
    public string Description { get; set; }
    /// <summary>
    /// نوع ماهیت تابع درج شده را مشخص میکند
    /// 1-Select
    /// 2-Insert
    /// 3-Update
    /// 4-Delete
    /// </summary>
    /// 
    [ForeignKey("BaseInfo")]
    public Guid NatureType { get; set; }
    public virtual clsBaseInfo BaseInfo { get; set; }
    public ICollection<clsRoleTaskFunctionsRelatedToTask> RoleTaskFunctionsRelatedToTasks { get; set; }
}