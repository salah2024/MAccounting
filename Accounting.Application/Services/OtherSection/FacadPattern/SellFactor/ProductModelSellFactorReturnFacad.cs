using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Commands.InsertNewProductModelSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Commands.UpdateProductModelSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Commands.InsertNewProductModelSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Commands.UpdateProductModelSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;

public class ProductModelSellFactorReturnFacad(IDataBaseContext context,IDateTimeService dateTimeService,IHttpContextAccessor httpContextAccessor)
    : IProductModelSellFactorReturnFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;   

    private IInsertNewProductModelSellFactorReturnService _insertProductModelSellFactorReturnService;
    public IInsertNewProductModelSellFactorReturnService insertProductModelSellFactorReturnService
    {
        get
        {
            return _insertProductModelSellFactorReturnService = _insertProductModelSellFactorReturnService ?? 
                new InsertNewProductModelSellFactorReturnService(_context,_httpContextAccessor,_dateTimeService);
        }
    }

    private IUpdateProductModelSellFactorReturnService _updateProductModelSellFactorService;
    public IUpdateProductModelSellFactorReturnService updateProductModelSellFactorService
    {
        get
        {
            return _updateProductModelSellFactorService = _updateProductModelSellFactorService ?? 
                new UpdateProductModelSellFactorReturnService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    
    private IGetAllPMInsertedInSFForSellFactorReturnService _getAllPMInsertedInSFForSellFactorReturnService;
    public IGetAllPMInsertedInSFForSellFactorReturnService getAllPMInsertedInSFForSellFactorReturnService
    {
        get
        {
            return _getAllPMInsertedInSFForSellFactorReturnService = _getAllPMInsertedInSFForSellFactorReturnService ?? 
                new GetAllPMInsertedInSFForSellFactorReturnService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllPMInsertedInSellFactorReturnService _getAllPMInsertedInSellFactorReturnService;
    public IGetAllPMInsertedInSellFactorReturnService getAllPMInsertedInSellFactorReturnService
    {
        get
        {
            return _getAllPMInsertedInSellFactorReturnService = _getAllPMInsertedInSellFactorReturnService ?? 
                new GetAllPMInsertedInSellFactorReturnService(_context, _httpContextAccessor);
        }
    }
}
