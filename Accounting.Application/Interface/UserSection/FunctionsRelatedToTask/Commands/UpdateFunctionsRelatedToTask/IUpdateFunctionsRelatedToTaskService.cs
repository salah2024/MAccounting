using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.UpdateFunctionsRelatedToTask;

public interface IUpdateFunctionsRelatedToTaskService
{
    ResultDto UpdateFunctionsRelatedToTask(UpdateFunctionsRelatedToTaskFrm request);
}