using Accounting.Application.Interface.Application.ProductSection.ProductModel.Queries.GetProductModels;
using Accounting.Application.Interface.IraqSection.ProductSection.ProductModel.Queries;
using Accounting.Application.Interface.ProductSection.Model.Queries.GetAllValueTypeForProductModelOffCommission;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.DeleteProductModel;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.DeleteProductModelMedia;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.InsertNewProductModel;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.InsertNewProductModelPropertySubProperty;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.InsertProductModelMedia;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.UpdateProductModel;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.UpdateProductModelStockToMax;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllCommissionOffTabletShowForProductModel;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductModelMedia;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductUnitForProductModel;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllPropertyForComboInProductModelProperties;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllSubPropertyForComboInProductModelSubProperties;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllValueTypeForProductModelTabletShow;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetGenerateMainBarCodeForProductModelInsert;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetMediaTypeForProductModelMedia;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelForDetails;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelMediaWithId;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelWithId;
using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModel;

public interface IProductModelFacad
{
    IInsertNewProductModelService insertNewProductModelService { get; }
    IUpdateProductModelService updateProductModelService { get; }
    IGetAllProductModelService getAllProductModelService { get; }
    IGetAllValueTypeForProductModelOffCommissionService getAllValueTypeForProductModelOffCommissionService { get; }
    IGetAllValueTypeForProductModelTabletShowService getAllValueTypeForProductModelTabletShowService { get; }
    IGetAllProductUnitForProductModelService getAllProductUnitForProductModelService { get; }
    IGetAllCommissionOffTabletShowForProductModelService getAllCommissionOffTabletShowForProductModelService { get; }
    IGetProductModelWithIdService getProductModelWithIdService { get; }
    IGetProductModelForDetailsService getProductModelForDetailsService { get; }
    IGetGenerateMainBarCodeForProductModelInsertService getGenerateMainBarCodeForProductModelInsertService { get; }
    IGetAllPropertyForComboInProductModelPropertiesService getAllPropertyForComboInProductPropertiesService { get; }
    IGetAllSubPropertyForComboInProductModelSubPropertiesService getAllSubPropertyForComboInProductSubPropertiesService { get; }
    IInsertNewProductModelPropertySubPropertyService insertNewProductModelPropertySubPropertyService { get; }
    IGetAllPropertySubPropertyForProductModelService getAllPropertySubPropertyForProductModelService { get; }
    IInsertProductModelMediaService insertProductModelMediaService { get; }
    IGetAllProductModelMediaService getAllProductModelMediaService { get; }
    IDeleteProductModelMediaService deleteProductModelMediaService { get; }
    IDeleteProductModelService deleteProductModelService { get; }
    IGetMediaTypeForProductModelMediaService getMediaTypeForProductModelMediaService { get; }
    IGetProductModelMediaWithIdService getProductModelMediaWithIdService { get; }
    IGetProductModelsService GetProductModelsService { get; }
    IUpdateProductModelStockToMaxService UpdateProductModelStockToMaxService { get; }
    IGetProductModelDetailsService GetProductModelDetailsService { get; }
    IGetIraqProductModelsService GetIraqProductModelsService { get; }
}