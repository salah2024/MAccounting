using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankForComboInBankAccount;
using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankForComboInBankAccount;

public class GetAllBankForComboInBankAccountService: IGetAllBankForComboInBankAccountService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllBankForComboInBankAccountService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBankForComboInBankAccountService>> GetAllBankForComboInBankAccount()
    {

        try
        {
            var getAllBank = _context.Banks.Select(item => new ResultGetAllBankForComboInBankAccountService()
            {
                BankId = item.ID,
                BankName = item.BankName,

            }).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllBankForComboInBankAccountService>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = getAllBank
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
            return new ResultDto<List<ResultGetAllBankForComboInBankAccountService>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllBankForComboInBankAccountService>()
            };
        }
    }
}