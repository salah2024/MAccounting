using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetBanksForSellFactorCheques;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetBanksForSellFactorCheques;

public class GetBanksForSellFactorChequesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetBanksForSellFactorChequesService
{
    private IDataBaseContext _context = context;
    private Guid? languageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : null;

    public async Task<ResultDto<List<ResultGetAllBankForSellFactorChequesDto>>> GetBanksForSellFactorCheques()
    {
        //var result = _mapper.ProjectTo<ResultGetAllBankForSellFactorChequesDto>(_context.Banks).ToList();
        var result = await _context.Banks.Select(item => new ResultGetAllBankForSellFactorChequesDto()
        {
            Id = item.ID,
            BankName = item.BankTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                item.BankTranslates.First(x => x.LanguageId == languageId).Name : item.BankName,
            Address = item.Address,
        }).ToListAsync();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllBankForSellFactorChequesDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
            ListCount = result.Count
        };
    }
}