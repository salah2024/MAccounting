using Accounting.Application.Services.ProductSection.ProductModelBarCode.Commands;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelBarCode.Cammands;

public interface IDeleteProductModelBarCodeService
{
    ResultDto DeleteProductModelBarCode(RequestDeleteProductModelBarcodeDto request);
}