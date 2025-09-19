using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.UpdateBankAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Forms;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Commands.UpdateBankAccount;

public class UpdateBankAccountService: IUpdateBankAccountService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateBankAccountService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateBankAccount(UpdateBankAccountFrm request)
    {
        try
        {
            var getInfoBankAccount = _context.BankAccounts.FirstOrDefault(b => b.ID == request.BankAccountId);
            if (getInfoBankAccount != null)
            {
					
                getInfoBankAccount.AccountNum = request.AccountNumber;
                getInfoBankAccount.AccountTypeId = request.AccountTypeId;
                getInfoBankAccount.Benefit = request.Benefit;
                getInfoBankAccount.BranchBankId = request.BranchBankId;
                getInfoBankAccount.StartDate = request.StartDate;
                getInfoBankAccount.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();
                string strMessage = "Update was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}