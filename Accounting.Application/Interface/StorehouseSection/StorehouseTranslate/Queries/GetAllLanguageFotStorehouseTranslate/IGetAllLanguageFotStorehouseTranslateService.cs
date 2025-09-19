using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetAllLanguageFotStorehouseTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllLanguageFotStorehouseTranslate;



public interface IGetAllLanguageFotStorehouseTranslateService
{
    ResultDto<List<ResultGetAllLanguageFotStorehouseTranslateDto>> GetAllLanguagesForGuildsTranslate();
}