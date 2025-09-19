using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;

public interface IGetGenerateCodeForStorehouseInsertService
{
    ResultDto<ResultGetGenerateCodeForStorehouseInsertDto> GetGenerateCodeForStorehouseInsert();
}