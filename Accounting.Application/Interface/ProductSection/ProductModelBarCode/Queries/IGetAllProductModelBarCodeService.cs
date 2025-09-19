using Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetAllProductModelBarCode;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelBarCode.Queries;

public interface IGetAllProductModelBarCodeService
{
    ResultDto<List<ResultGetAllProductModelBarCodeDto>> GetAllProductModelBarCode(RequestGetAllProductModelBarCodeDto Request);
}