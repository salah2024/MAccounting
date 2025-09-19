using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskForDetails;



public interface IGetFunctionsRelatedToTaskForDetailsService
{
    ResultDto<ResultGetFunctionsRelatedToTaskForDetailsDto> GetFunctionsRelatedToTaskForDetails(
        RequestGetFunctionsRelatedToTaskForDetailsDto request);
}