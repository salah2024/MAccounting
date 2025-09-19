using Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetProductModelBarCodeWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelBarCode.Queries;

public interface IGetProductModelBarCodeWithIdService
{
    ResultDto<ResultGetProductModelBarCodeWithIdDto> GetProductModelBarCodeWithId(RequestGetProductModelBarCodeWithIdDto request);
}