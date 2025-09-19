using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetAllBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Accounting.Common.Constants;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetAllBank;

public class GetAllBankService : IGetAllBankService
{
    private IDataBaseContext _context;
    private Guid languageId;

    public GetAllBankService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
    }
    public ResultDto<List<ResultGetAllBankDto>> GetAllBanks(RequestGetAllBankDto request)
    {
        //var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        int rowsCount = 0;
        var qryGetAllBank = _context.Banks.Select(item => new ResultGetAllBankDto()
        {
            Id = item.ID,
            BankName = item.BankTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                item.BankTranslates.FirstOrDefault(x => x.LanguageId == languageId).Name : item.BankName,
            Address = item.Address,
            Description = item.Description
        }).AsQueryable();
        //var qryGetAllBank = _context.Banks.AsQueryable();
        List<ResultGetAllBankDto> result = new List<ResultGetAllBankDto>();
        string[] strParameter = request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = request.parameterAndSearchValue.SearchValue;
        if (strParameter.Contains("All") || strParameter[0] == "")
        {
            qryGetAllBank = qryGetAllBank.Where(b => b.BankName.Contains(strSearchValue));
            result = qryGetAllBank.ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
        }
        else
        {
            foreach (var item in strParameter)
            {
                switch (item.ToLower())
                {
                    case "BankName":
                    {
                        qryGetAllBank = qryGetAllBank.Where(b => b.BankName.Contains(strSearchValue));
                        break;
                    }
                    default:
                        break;
                }
            }
            result = qryGetAllBank.ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
        }

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        //var result = _mapper.ProjectTo<ResultGetAllBankDto>(
        //    qryGetAllBank
        //).ToList();
        return new ResultDto<List<ResultGetAllBankDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
            ListCount = rowsCount
        };
    }
}