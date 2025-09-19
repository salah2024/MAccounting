using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Forms;

public class AddFunctionRelatedToTaskFrm
{
    [Required]
    public Guid ToolsOnFormId { get; set; }

    [Required]
    public Guid NutureTypeId { get; set; }

    [Required]
    public Guid TaskId { get; set; }
    [Required]
    public string FunctionName { get; set; }
    public string Description { get; set; }
}