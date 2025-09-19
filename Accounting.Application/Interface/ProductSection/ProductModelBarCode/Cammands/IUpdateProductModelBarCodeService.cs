using Accounting.Application.Services.ProductSection.ProductModelBarCode.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelBarCode.Cammands;

public interface IUpdateProductModelBarCodeService
{
    ResultDto UpdateProductModelBarCode(UpdateProductModelBarCodeFrm reqFrm);
}