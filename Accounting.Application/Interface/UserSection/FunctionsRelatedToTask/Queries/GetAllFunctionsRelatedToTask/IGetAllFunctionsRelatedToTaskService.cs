using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;

public interface IGetAllFunctionsRelatedToTaskService
{
    ResultDto<List<ResultGetAllFunctionsRelatedToTaskDto>> GetAllFunctionsRelatedToTask(
        RequestGetAllFunctionsRelatedToTaskDto request);
}