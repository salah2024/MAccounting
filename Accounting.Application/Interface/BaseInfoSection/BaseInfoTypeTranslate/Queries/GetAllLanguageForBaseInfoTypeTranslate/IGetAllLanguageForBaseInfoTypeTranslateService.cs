using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForBaseInfoTypeTranslate;



public interface IGetAllLanguageForBaseInfoTypeTranslateService
{
    ResultDto<List<ResultGetAllLanguageForBaseInfoTypeTranslateDto>> GetAllLanguageForBaseInfoTypeTranslate();
}