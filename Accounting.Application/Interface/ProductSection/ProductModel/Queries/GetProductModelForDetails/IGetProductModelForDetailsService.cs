using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelForDetails;

public interface IGetProductModelForDetailsService
{
    ResultDto<ResultGetProductModelForDetailsDto> GetProductModelForDetails(RequestGetProductModelForDetailsDto request);
}