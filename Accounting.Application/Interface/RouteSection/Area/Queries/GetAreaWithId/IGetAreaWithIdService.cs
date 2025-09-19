using Accounting.Application.Services.RouteSection.Area.Queries.GetAreaWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.Area.Queries.GetAreaWithId;

public interface IGetAreaWithIdService
{
    ResultDto<ResultAreaDto> GetAreaWithId(RequestAreaDto Request, ResultGetTokenDto resultGetTokenDto);

}