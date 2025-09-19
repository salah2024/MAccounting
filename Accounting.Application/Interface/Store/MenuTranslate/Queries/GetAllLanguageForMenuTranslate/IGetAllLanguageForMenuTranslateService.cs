using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetAllLanguageForMenuTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.MenuTranslate.Queries.GetAllLanguageForMenuTranslate;

public interface IGetAllLanguageForMenuTranslateService
{
    ResultDto<List<ResultGetAllLanguageForMenuTranslateDto>> GetAllLanguageForMenuTranslate();
}