using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelUnit;
using Accounting.Application.Interface.ProductSection.ProductModelUnit.Queries.GetUnitsByProductModelId;
using Accounting.Application.Services.ProductSection.ProductModelUnit.Queries.GetUnitsByProductModelId;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductModelUnit;

public class ProductModelUnitFacade : IProductModelUnitFacade
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ProductModelUnitFacade(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private IGetUnitsByProductModelIdService? _getUnitsByProductModelIdService;
    public IGetUnitsByProductModelIdService GetUnitsByProductModelIdService
    {
        get
        {
            return _getUnitsByProductModelIdService ??= new GetUnitsByProductModelIdService(_context, _httpContextAccessor);
        }
    }
}