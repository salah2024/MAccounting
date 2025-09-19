using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;

public class GetAllChequeBookWithBankAccountIdService: IGetAllChequeBookWithBankAccountIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllChequeBookWithBankAccountIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllChequeBookWithBankAccountIdDto>> GetAllChequeBookWithBankAccountId(RequestGetAllChequeBookWithBankAccountIdDto request)
    {
        try
        {
            int rowsCount = 0;
            var getChequeBook = _context.ChequeBooks.Where(c => c.BankAccountId == request.BankAccountId).Select(
                item => new ResultGetAllChequeBookWithBankAccountIdDto()
                {
                    PaperCount = item.PaperCount,
                    ProductDate = item.ProductDate,
                    Seri = item.Seri,
                    StartSerial = item.StartSerial

                }).ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
            if (getChequeBook != null)
            {
                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllChequeBookWithBankAccountIdDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = getChequeBook,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "record was not found";
                return new ResultDto<List<ResultGetAllChequeBookWithBankAccountIdDto>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new List<ResultGetAllChequeBookWithBankAccountIdDto>()
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty); return new ResultDto<List<ResultGetAllChequeBookWithBankAccountIdDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllChequeBookWithBankAccountIdDto>()
            };
        }
    }
}