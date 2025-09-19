using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;

public interface IGetAllTasksForFunctionRelatedService
{
    ResultDto<List<ResultGetAllTasksForFunctionRelatedDto>> GetAllTasksForFunctionRelated();
}