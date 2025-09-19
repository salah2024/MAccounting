using Accounting.Application.Services.UserSection.Task.Queries.GetAllTasks;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Task.Queries.GetAllTasks;

public interface IGetAllTasksService
{
    ResultDto<List<ResultAllTasksDto>> GetAllTasks(RequestAllTasksDto Request);
}