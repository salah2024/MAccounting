using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;

public interface IGetAllStoreHouseTranslateService
{
    ResultDto<List<ResultGetAllStoreHouseTranslateDto>> GetAllStoreHouseTranslate(RequestGetAllStoreHouseTranslateDto reqFrm);
}