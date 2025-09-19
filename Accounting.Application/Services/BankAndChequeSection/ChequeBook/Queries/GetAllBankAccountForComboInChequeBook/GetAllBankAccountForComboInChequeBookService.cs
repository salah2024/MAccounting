using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;
using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;

public class GetAllBankAccountForComboInChequeBookService : IGetAllBankAccountForComboInChequeBookService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllBankAccountForComboInChequeBookService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBankAccountForComboInChequeBookDto>> GetAllBankAccountForComboInChequeBook(RequestGetAllBankAccountForComboInChequeBookDto request)
    {
        try
        {
            var getBankAccount = _context.BankAccounts.Where(b => b.BranchBankId == request.BranchBankId).Select(
                item => new ResultGetAllBankAccountForComboInChequeBookDto()
                {
                    BankAccountId = item.ID,
                    AccountNumber = item.AccountNum
                }).ToList();
            if (getBankAccount != null)
            {
                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllBankAccountForComboInChequeBookDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = getBankAccount
                };
            }
            else
            {
                string strMessage = "record was not found";
                return new ResultDto<List<ResultGetAllBankAccountForComboInChequeBookDto>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new List<ResultGetAllBankAccountForComboInChequeBookDto>()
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
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultGetAllBankAccountForComboInChequeBookDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllBankAccountForComboInChequeBookDto>()
            };
        }
    }
}