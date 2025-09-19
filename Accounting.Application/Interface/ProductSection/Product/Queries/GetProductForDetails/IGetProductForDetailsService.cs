using Accounting.Application.Services.ProductSection.Product.Queries.GetProductForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetProductForDetails;

public interface IGetProductForDetailsService
{
    ResultDto<ResultGetProductForDetailsDto> GetProductForDetails(RequestGetProductForDetailsDto request);
}