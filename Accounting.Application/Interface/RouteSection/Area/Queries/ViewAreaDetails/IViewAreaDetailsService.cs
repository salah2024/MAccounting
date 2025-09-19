using Accounting.Application.Services.RouteSection.Area.Queries.ViewAreaDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.Area.Queries.ViewAreaDetails;

public interface IViewAreaDetailsService
{
    public ResultDto<ResultAreaForDetailsDto> ViewAreaDetails(RequestAreaForDetailsDto Request, ResultGetTokenDto resultGetTokenDto);
}