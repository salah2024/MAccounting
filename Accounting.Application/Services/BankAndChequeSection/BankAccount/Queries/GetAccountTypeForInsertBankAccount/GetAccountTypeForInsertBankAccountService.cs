using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAccountTypeForInsertBankAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAccountTypeForInsertBankAccount;

public class GetAccountTypeForInsertBankAccountService:IGetAccountTypeForInsertBankAccountService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAccountTypeForInsertBankAccountService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAccountTypeForInsertBankAccountDto>> GetAccountTypeForInsertBankAccount()
    {
        try
        {
            var getAccountType = _context.BaseInfos.Include(b => b.BaseInfoType)
                .Where(c => c.BaseInfoType.Name.ToLower() == "accounttype").Select(item =>
                    new ResultGetAccountTypeForInsertBankAccountDto()
                    {
                        AccountTypeId = item.ID,
                        AccountTypeName = item.Name
                    }).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAccountTypeForInsertBankAccountDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = getAccountType
            };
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
            return new ResultDto<List<ResultGetAccountTypeForInsertBankAccountDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAccountTypeForInsertBankAccountDto>()
            };
        }
    }
}