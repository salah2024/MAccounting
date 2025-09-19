using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;


namespace Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;

public interface IGetAreaTranslateWithIdService
{
    ResultDto<ResultGetAreaTranslateWithIdDto> GetAreaTranslateWithId(RequestGetAreaTranslateWithIdDto reqFrm);
}