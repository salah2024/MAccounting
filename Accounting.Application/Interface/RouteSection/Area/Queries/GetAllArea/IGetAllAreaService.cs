using Accounting.Application.Services.RouteSection.Area.GetAllArea.Queries;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.Area.Queries.GetAllArea;

public interface IGetAllAreaService
{
    public ResultDto<List<ResultGetAllAreaDto>> GetAllArea(RequestGetAllAreaDto Request, ResultGetTokenDto resultGetTokenDto);

}