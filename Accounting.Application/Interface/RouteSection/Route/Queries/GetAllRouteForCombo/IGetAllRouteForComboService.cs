using Accounting.Application.Services.RouteSection.Route.Queries.GetAllRouteForCombo;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteForCombo;

public interface IGetAllRouteForComboService
{
    public ResultDto<List<ResultGetAllRouteForComboDto>> GetAllRouteForCombo(RequestGetAllRouteForComboDto Request, ResultGetTokenDto resultGetTokenDto);
}