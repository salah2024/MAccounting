using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductGuild;
using Accounting.Application.Interface.ProductSection.ProductGuild.Commands.InsertProductGuild;
using Accounting.Application.Interface.ProductSection.ProductGuild.Commands.UpdateProductGuild;
using Accounting.Application.Interface.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;
using Accounting.Application.Interface.ProductSection.ProductGuild.Queries.GetAllProductGuildForProduct;
using Accounting.Application.Services.ProductSection.ProductGuild.Commands.InsertProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Commands.UpdateProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllProductGuildForProduct;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductGuild;

public class ProductGuildFacad: IProductGuildFacad
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IAppLogService _appLogService;
    public ProductGuildFacad(
        IDataBaseContext context,
        IAppLogService appLogService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
    }
    private IGetAllGuildsForInsertProductGuildService _getAllGuildsForInsertProductGuildService;
    public IGetAllGuildsForInsertProductGuildService getAllGuildsForInsertProductGuildService
    {
        get
        {
            return _getAllGuildsForInsertProductGuildService = _getAllGuildsForInsertProductGuildService ?? new GetAllGuildsForInsertProductGuildService(_context, _appLogService);
        }
    }
    private IInsertProductGuildService _insertProductGuildService;
    public IInsertProductGuildService insertProductGuildService
    {
        get
        {
            return _insertProductGuildService = _insertProductGuildService ?? new InsertProductGuildService(_context);
        }
    }
    private IUpdateProductGuildService? _updateProductGuildService;
    public IUpdateProductGuildService updateProductGuildService
    {
        get
        {
            return _updateProductGuildService ??= new UpdateProductGuildService(_context, _httpContextAccessor);
        }
    }
    private IGetAllProductGuildForProductService _getAllProductGuildForProductService;
    public IGetAllProductGuildForProductService getAllProductGuildForProductService
    {
        get
        {
            return _getAllProductGuildForProductService = _getAllProductGuildForProductService ?? new GetAllProductGuildForProductService(_context, _appLogService);
        }
    }
}