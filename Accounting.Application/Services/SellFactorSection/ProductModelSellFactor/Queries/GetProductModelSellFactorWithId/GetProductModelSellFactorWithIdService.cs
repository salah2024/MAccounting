using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetProductModelSellFactorWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetProductModelSellFactorWithId;



public class GetProductModelSellFactorWithIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetProductModelSellFactorWithIdService
{
    private readonly IDataBaseContext _context = context;
    //private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<ResultGetProductModelSellFactorWithIdDto> GetProductModelSellFactorWithId(RequestGetProductModelSellFactorWithIdDto Request)
    {
        var qryProductModelSellFactor = _context.ProductModelStockSellFactors.Where(x => x.ID == Request.ProductModelSellFactorId)
            .Select(x => new ResultGetProductModelSellFactorWithIdDto()
            {
                CategoryId = x.ProductModelStock.ProductModel.Product.CategoryId,
                ProductModelStockId = x.ProductModelStockId,
                Count = x.Count,
                Off = x.Off,
                OffTypeId = x.OffTypeId,
                VisitorPoorsant = x.VisitorPoorsant,
                VisitorPoorsantTypeId = x.VisitorPoorsantTypeId,
                SellPrice = x.SellPrice,
                hasTaxAndToll = x.HasTaxAndToll
            }).AsQueryable();
        if (qryProductModelSellFactor.Count() != 0)
        {
            string strMessage = ConstantKeys.RecordFound; //"The record found";
            ResultGetProductModelSellFactorWithIdDto? ResultProductModelSellFactor = qryProductModelSellFactor.FirstOrDefault();
            return new ResultDto<ResultGetProductModelSellFactorWithIdDto>()
            {
                Data = ResultProductModelSellFactor,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;  //"The record was not found";
            return new ResultDto<ResultGetProductModelSellFactorWithIdDto>()
            {
                Data = new ResultGetProductModelSellFactorWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}
