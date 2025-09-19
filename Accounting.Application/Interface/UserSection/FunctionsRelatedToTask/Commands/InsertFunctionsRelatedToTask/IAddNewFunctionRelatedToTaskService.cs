using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.InsertFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.InsertFunctionsRelatedToTask;

public interface IAddNewFunctionRelatedToTaskService
{
    ResultDto<ResultAddNewFunctionRelatedToTaskDto>
        AddNewFunctionRelatedToTask(AddFunctionRelatedToTaskFrm request);
}