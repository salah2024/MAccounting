using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Application.Services.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using AutoMapper;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;

public class ProductModelStockSellFactorFacad(
    IDataBaseContext context,
    IMapper mapper,
    IHttpContextAccessor httpContextAccessor) : IProductModelStockSellFactorFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    private IGetSellFactorItemsForOutgoingRemittanceService? _getSellFactorItemsForOutgoingRemittanceService;
    public IGetSellFactorItemsForOutgoingRemittanceService GetSellFactorItemsForOutgoingRemittanceService => _getSellFactorItemsForOutgoingRemittanceService ??= new GetSellFactorItemsForOutgoingRemittanceService(_context, _mapper, _httpContextAccessor);
}