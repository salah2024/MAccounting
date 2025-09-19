using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetAllMenuTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetAllMenuTranslate;

public interface IGetAllMenuTranslateService
{
    ResultDto<List<ResultGetAllMenuTranslateDto>> GetAllMenuTranslate(RequestGetAllMenuTranslateDto Request);
}