using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;

public interface IGetFunctionsRelatedToTaskWithIdService
{
    ResultDto<ResultGetFunctionsRelatedToTaskWithIdDto> GetFunctionsRelatedToTaskWithId(
        RequestGetFunctionsRelatedToTaskWithIdDto request);
}