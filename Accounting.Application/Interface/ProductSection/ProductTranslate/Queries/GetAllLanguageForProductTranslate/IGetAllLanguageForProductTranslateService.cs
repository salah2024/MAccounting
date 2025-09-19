using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllLanguageForProductTranslate;

public interface IGetAllLanguageForProductTranslateService
{
    ResultDto<List<ResultGetAllLanguageForProductTranslateDto>> GetAllLanguageForProductTranslate();
}