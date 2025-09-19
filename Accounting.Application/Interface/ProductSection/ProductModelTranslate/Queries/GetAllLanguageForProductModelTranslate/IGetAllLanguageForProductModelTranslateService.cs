using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetAllLanguageForProductModelTranslate;



public interface IGetAllLanguageForProductModelTranslateService
{
    ResultDto<List<ResultGetAllLanguageForProductModelTranslateDto>> GetAllLanguageForProductModelTranslate();
}