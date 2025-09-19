using Accounting.Application.Interface.Application.ProductSection.ProductModel.Queries.GetProductModels;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.ProductSection.ProductModel.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModel;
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
using Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetIraqProductModels;
using Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetProductModelDetails;
using Accounting.Application.Services.ProductSection.Model.Queries.GetAllValueTypeForProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModelMedia;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModelPropertySubProperty;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertProductModelMedia;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModelStockToMax;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllCommissionOffTabletShowForProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModelMedia;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductUnitForProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertyForComboInProductProperties;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllSubPropertyForComboInProductModelSubProperties;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllValueTypeForProductModelTabletShow;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetGenerateMainBarCodeForProductModelInsert;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetMediaTypeForProductModelMedia;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelForDetails;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelMediaWithId;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductModel;

public class ProductModelFacad : IProductModelFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public ProductModelFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    private IInsertNewProductModelService _insertNewProductModelService;
    public IInsertNewProductModelService insertNewProductModelService
    {
        get
        {
            return _insertNewProductModelService = _insertNewProductModelService ?? new InsertNewProductModelService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IUpdateProductModelService _updateProductModelService;
    public IUpdateProductModelService updateProductModelService
    {
        get
        {
            return _updateProductModelService = _updateProductModelService ?? new UpdateProductModelService(_context, _dateTimeService, _httpContextAccessor);
        }
    }

    private IGetAllValueTypeForProductModelOffCommissionService _getAllValueTypeForProductModelOffCommissionService;
    public IGetAllValueTypeForProductModelOffCommissionService getAllValueTypeForProductModelOffCommissionService
    {
        get
        {
            return _getAllValueTypeForProductModelOffCommissionService = _getAllValueTypeForProductModelOffCommissionService ?? new GetAllValueTypeForProductModelOffCommissionService(_context, _appLogService);
        }
    }

    private IGetAllValueTypeForProductModelTabletShowService _getAllValueTypeForProductModelTabletShowService;
    public IGetAllValueTypeForProductModelTabletShowService getAllValueTypeForProductModelTabletShowService
    {
        get
        {
            return _getAllValueTypeForProductModelTabletShowService = _getAllValueTypeForProductModelTabletShowService ?? new GetAllValueTypeForProductModelTabletShowService(_context, _appLogService);
        }
    }

    private IGetAllProductUnitForProductModelService _getAllProductUnitForProductModelService;
    public IGetAllProductUnitForProductModelService getAllProductUnitForProductModelService
    {
        get
        {
            return _getAllProductUnitForProductModelService = _getAllProductUnitForProductModelService ?? new GetAllProductUnitForProductModelService(_context);
        }
    }

    private IGetAllCommissionOffTabletShowForProductModelService _getAllCommissionOffTabletShowForProductModelService;
    public IGetAllCommissionOffTabletShowForProductModelService getAllCommissionOffTabletShowForProductModelService
    {
        get
        {
            return _getAllCommissionOffTabletShowForProductModelService = _getAllCommissionOffTabletShowForProductModelService ?? new GetAllCommissionOffTabletShowForProductModelService(_context, _appLogService);
        }
    }

    private IGetProductModelWithIdService _getProductModelWithIdService;
    public IGetProductModelWithIdService getProductModelWithIdService
    {
        get
        {
            return _getProductModelWithIdService = _getProductModelWithIdService ?? new GetProductModelWithIdService(_context);
        }
    }

    private IGetProductModelForDetailsService _getProductModelForDetailsService;
    public IGetProductModelForDetailsService getProductModelForDetailsService
    {
        get
        {
            return _getProductModelForDetailsService = _getProductModelForDetailsService ?? new GetProductModelForDetailsService(_context, _appLogService);
        }
    }

    private IGetAllProductModelService _getAllProductModelService;
    public IGetAllProductModelService getAllProductModelService
    {
        get
        {
            return _getAllProductModelService = _getAllProductModelService ?? new GetAllProductModelService(_context, _httpContextAccessor);
        }
    }

    private IGetGenerateMainBarCodeForProductModelInsertService _getGenerateMainBarCodeForProductModelInsertService;
    public IGetGenerateMainBarCodeForProductModelInsertService getGenerateMainBarCodeForProductModelInsertService
    {
        get
        {
            return _getGenerateMainBarCodeForProductModelInsertService = _getGenerateMainBarCodeForProductModelInsertService ?? new GetGenerateMainBarCodeForProductModelInsertService(_context, _appLogService);
        }
    }

    private IGetAllPropertyForComboInProductModelPropertiesService _getAllPropertyForComboInProductPropertiesService;
    public IGetAllPropertyForComboInProductModelPropertiesService getAllPropertyForComboInProductPropertiesService
    {
        get
        {
            return _getAllPropertyForComboInProductPropertiesService = _getAllPropertyForComboInProductPropertiesService ?? new GetAllPropertyForComboInProductModelPropertiesService(_context, _appLogService);
        }
    }
    private IGetAllSubPropertyForComboInProductModelSubPropertiesService _getAllSubPropertyForComboInProductSubPropertiesService;
    public IGetAllSubPropertyForComboInProductModelSubPropertiesService getAllSubPropertyForComboInProductSubPropertiesService
    {
        get
        {
            return _getAllSubPropertyForComboInProductSubPropertiesService = _getAllSubPropertyForComboInProductSubPropertiesService ?? new GetAllSubPropertyForComboInProductModelSubPropertiesService(_context, _appLogService);
        }
    }


    private IInsertNewProductModelPropertySubPropertyService _insertNewProductModelPropertySubPropertyService;
    public IInsertNewProductModelPropertySubPropertyService insertNewProductModelPropertySubPropertyService
    {
        get
        {
            return _insertNewProductModelPropertySubPropertyService = _insertNewProductModelPropertySubPropertyService ?? new InsertNewProductModelPropertySubPropertyService(_context, _appLogService);
        }
    }

    private IGetAllPropertySubPropertyForProductModelService _getAllPropertySubPropertyForProductModelService;
    public IGetAllPropertySubPropertyForProductModelService getAllPropertySubPropertyForProductModelService
    {
        get
        {
            return _getAllPropertySubPropertyForProductModelService = _getAllPropertySubPropertyForProductModelService ?? new GetAllPropertySubPropertyForProductModelService(_context, _appLogService);
        }
    }

    private IInsertProductModelMediaService _insertProductModelMediaService;
    public IInsertProductModelMediaService insertProductModelMediaService
    {
        get
        {
            return _insertProductModelMediaService = _insertProductModelMediaService ?? new InsertProductModelMediaService(_context, _appLogService);
        }
    }

    private IGetAllProductModelMediaService _getAllProductModelMediaService;
    public IGetAllProductModelMediaService getAllProductModelMediaService
    {
        get
        {
            return _getAllProductModelMediaService = _getAllProductModelMediaService ?? new GetAllProductModelMediaService(_context, _appLogService);
        }
    }

    private IDeleteProductModelMediaService _deleteProductModelMediaService;
    public IDeleteProductModelMediaService deleteProductModelMediaService
    {
        get
        {
            return _deleteProductModelMediaService = _deleteProductModelMediaService ?? new DeleteProductModelMediaService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IDeleteProductModelService _deleteProductModelService;
    public IDeleteProductModelService deleteProductModelService
    {
        get
        {
            return _deleteProductModelService = _deleteProductModelService ?? new DeleteProductModelService(_context, _appLogService);
        }
    }
    private IGetMediaTypeForProductModelMediaService _getMediaTypeForProductModelMediaService;
    public IGetMediaTypeForProductModelMediaService getMediaTypeForProductModelMediaService
    {
        get
        {
            return _getMediaTypeForProductModelMediaService = _getMediaTypeForProductModelMediaService ?? new GetMediaTypeForProductModelMediaService(_context, _appLogService);
        }
    }

    private IGetProductModelMediaWithIdService _getProductModelMediaWithIdService;
    public IGetProductModelMediaWithIdService getProductModelMediaWithIdService
    {
        get
        {
            return _getProductModelMediaWithIdService = _getProductModelMediaWithIdService ?? new GetProductModelMediaWithIdService(_context);
        }
    }

    private IGetProductModelsService? _getProductModelsService;
    public IGetProductModelsService GetProductModelsService => _getProductModelsService ??= new GetProductModelsService(_context, _httpContextAccessor);

    private IUpdateProductModelStockToMaxService? _updateProductModelStockToMaxService;
    public IUpdateProductModelStockToMaxService UpdateProductModelStockToMaxService => _updateProductModelStockToMaxService ??= new UpdateProductModelStockToMaxService(_context, _httpContextAccessor);

    private GetProductModelDetailsService? _getProductModelDetailsService;
    public IGetProductModelDetailsService GetProductModelDetailsService => _getProductModelDetailsService ??= new GetProductModelDetailsService(_context);

    private GetIraqProductModelsService? _getIraqProductModelsService;
    public IGetIraqProductModelsService GetIraqProductModelsService => _getIraqProductModelsService ??= new GetIraqProductModelsService(_context, _httpContextAccessor);
}