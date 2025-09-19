using Accounting.Application.Services.UserSection.Task.Queries.GetTaskWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Task.Queries.GetTaskWithId;

public interface IGetTaskWithIdService
{
    ResultDto<ResultTaskDto> GetTaskWithId(RequestTaskDto Request);
}