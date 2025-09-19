using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Forms;

public class UpdateFunctionsRelatedToTaskFrm
{
    [Required]
    public Guid FunctionsRelatedToTaskId { get; set; }
    [Required]
    public Guid ToolsOnFormId { get; set; }
    [Required]
    public Guid TaskId { get; set; }

    [Required]
    public Guid NatureTypeId { get; set; }
    [Required]
    public string FunctionName { get; set; }
    public string Description { get; set; }
}