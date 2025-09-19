using Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Commands.InsertNewProductModel;

public interface IInsertNewProductModelService
{
    ResultDto<ResultInsertNewProductModelDto> InsertNewProductModel(NewProductModelFrm request);
}