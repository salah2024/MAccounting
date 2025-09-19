using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BaseInfoTranslate.Queries.GetAllLanguageForBaseInfoTranslate;

public interface IGetAllLanguageForBaseInfoTranslateService
{
    ResultDto<List<ResultGetAllLanguageForBaseInfoTranslateDto>> GetAllLanguageForBaseInfoTranslate();
}