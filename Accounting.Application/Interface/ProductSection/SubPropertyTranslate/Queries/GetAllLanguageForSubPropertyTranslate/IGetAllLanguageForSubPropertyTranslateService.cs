using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForSubPropertyTranslate;



public interface IGetAllLanguageForSubPropertyTranslateService
{
    ResultDto<List<ResultGetAllLanguageForSubPropertyTranslateDto>> GetAllLanguageForSubPropertyTranslate();
}