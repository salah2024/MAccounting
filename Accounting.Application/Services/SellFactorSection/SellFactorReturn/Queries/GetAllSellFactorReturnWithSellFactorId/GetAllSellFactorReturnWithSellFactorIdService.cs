using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;

public class GetAllSellFactorReturnWithSellFactorIdService(IDataBaseContext context) : IGetAllSellFactorReturnWithSellFactorIdService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllSellFactorReturnWithSellFactorIdDto>>> GetAllSellFactorReturnWithSellFactorId(RequestGetAllSellFactorReturnWithSellFactorIdDto Request)
    {
        List<ResultGetAllSellFactorReturnWithSellFactorIdDto> SellFactorReturn =
            await _context.SellFactorReturns.Include(x => x.sellFactor).ThenInclude(x => x.UserBuyer).Where(x=>x.SellFactorId==Request.SellFactorId)
            .Select(x => new ResultGetAllSellFactorReturnWithSellFactorIdDto
        {
            Id = x.ID,
            SellFactorCode = x.sellFactor.Code,
            BuyerName = x.sellFactor.UserBuyer != null ? x.sellFactor.UserBuyer.FirstName + " - " + x.sellFactor.UserBuyer.LastName : "",
            SellFactorDate = x.sellFactor.RecieptDate,
            Confirm = x.Confirm,
        }).ToListAsync();

        string strMessage = ConstantKeys.ListMessageCorrectly; 
        return new ResultDto<List<ResultGetAllSellFactorReturnWithSellFactorIdDto>>()
        {
            Data = SellFactorReturn,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}
