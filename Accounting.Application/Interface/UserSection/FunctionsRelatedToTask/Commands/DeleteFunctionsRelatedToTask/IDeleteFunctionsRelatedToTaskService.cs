using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;

public interface IDeleteFunctionsRelatedToTaskService
{
    ResultDto DeleteFunctionRelatedToTask(RequestDeleteFunctionsRelatedToTaskDto request);
}