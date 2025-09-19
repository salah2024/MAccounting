using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.InsertNewBankAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BankAndCheque;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Commands.InsertNewBankAccount;

public class InsertNewBankAccountService: IInsertNewBankAccountService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewBankAccountService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultInsertNewBankAccountDto> InsertNewBankAccount(NewBankAccountFrm request)
    {
        try
        {
            clsBankAccount bankAccount = new clsBankAccount()
            {
                AccountNum = request.AccountNumber,
                AccountTypeId = request.AccountTypeId,
                Benefit = request.Benefit,
                BranchBankId = request.BranchBankId,
                StartDate = request.StartDate
            };
            _context.BankAccounts.Add(bankAccount);
            _context.SaveChanges();
            string strMessage = "insert was done correctly";
            return new ResultDto<ResultInsertNewBankAccountDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewBankAccountDto()
                {
                    BankAccountId = bankAccount.ID
                }
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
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
            return new ResultDto<ResultInsertNewBankAccountDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewBankAccountDto()
				
            };
        }
    }
}