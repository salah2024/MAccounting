using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails;



public class GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService: IGetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto> GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails(RequestSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            decimal totalCreditorAmount = _context.DocumentDetailses.Where(c => c.DocumentId == request.DocumentId && c.AccountingHead.IsActive==true).Sum(c => c.CreditorAmount);
            decimal totalDebtorAmount = _context.DocumentDetailses.Where(c => c.DocumentId == request.DocumentId && c.AccountingHead.IsActive == true).Sum(c => c.DebtorAmount);
            decimal Remaining = (totalDebtorAmount - totalCreditorAmount) * -1;

            ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto result = new ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto()
            {
                SumAllCreditorAmount = totalCreditorAmount,
                SumAllDebtorAmount = totalDebtorAmount,
                Remaining = Remaining
            };

            return new ResultDto<ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto>()
            {
                IsSuccess = true,
                Message = "The Amounts was returned correctly",//لیست بدرستی برگشت داده شد
                Data = result,
                ListCount = 0
            };
        }
        catch (Exception)
        {
            return new ResultDto<ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto>()
            {
                IsSuccess = false,
                Message = "An error occurred while amounts",//خطا در لیست گیری صورت گرفت
                Data = new ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto()
            };
        }
    }
}