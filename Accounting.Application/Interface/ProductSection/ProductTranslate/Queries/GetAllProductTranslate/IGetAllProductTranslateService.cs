using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;

public interface IGetAllProductTranslateService
{
    ResultDto<List<ResultGetAllProductTranslateDto>> GetAllProductTranslate(RequestGetAllProductTranslateDto Request);
}