using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.DeleteBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Commands.DeleteBank;

public class DeleteBankService: IDeleteBankService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteBankService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteBank(RequestDeleteBankDto request)
    {
        try
        {
            var getBank = _context.Banks.FirstOrDefault(b => b.ID == request.BankId);
            if (getBank != null)
            {
                var isBranch = _context.BranchBanks.Any(b => b.BankId == getBank.ID);
                if (!isBranch)
                {
                    getBank.IsDeleted = true;
                    getBank.RemoveDateTime= DateTime.Now;
                    _context.SaveChanges();
                    string strMessage = "Delete was successful";
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = strMessage
                    };
                }
                else
                {
                    string strMessage = "Bank Used In BranchBank deletion is not possible";
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = strMessage
                    };
                }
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
            string strMessage = "An error occurred while deleting";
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