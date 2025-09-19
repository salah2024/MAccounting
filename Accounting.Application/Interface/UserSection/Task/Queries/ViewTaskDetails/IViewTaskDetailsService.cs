using Accounting.Application.Services.UserSection.Task.Queries.ViewTaskDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Task.Queries.ViewTaskDetails;

public interface IViewTaskDetailsService
{
    public ResultDto<ResultTaskForDetailsDto> ViewTaskDetails(RequestTaskForDetailsDto Request);
}