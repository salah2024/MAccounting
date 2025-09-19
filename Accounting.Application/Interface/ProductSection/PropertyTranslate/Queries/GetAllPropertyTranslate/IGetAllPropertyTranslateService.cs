using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;

public interface IGetAllPropertyTranslateService
{
    ResultDto<List<ResultGetAllPropertyTranslateDto>> GetAllPropertyTranslate(RequestGetAllPropertyTranslateDto Request);
}