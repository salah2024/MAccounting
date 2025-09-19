using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;

public interface IGetStoreHouseTranslateWithIdService
{
    ResultDto<ResultGetStoreHouseTranslateWithIdDto> GetStoreHouseTranslateWithId(
        RequestGetStoreHouseTranslateWithIdDto reqFrm);
}