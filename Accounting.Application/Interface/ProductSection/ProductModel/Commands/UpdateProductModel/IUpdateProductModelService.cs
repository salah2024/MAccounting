using Accounting.Application.Services.ProductSection.ProductModel.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Commands.UpdateProductModel;

public interface IUpdateProductModelService
{
    ResultDto UpdateProductModel(UpdateProductModelFrm request);

}