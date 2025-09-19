using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;

public class DeleteBranchBankService: IDeleteBranchBankService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteBranchBankService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteBranchBank(RequestDeleteBranchBankDto request)
    {
        try
        {
            var getBranchBank = _context.BranchBanks.FirstOrDefault(b => b.ID == request.BranchBankId);
            if (getBranchBank != null)
            {
                var isAccount = _context.BankAccounts.Any(b => b.BranchBankId == getBranchBank.ID);
                if (!isAccount)
                {
                    getBranchBank.IsDeleted = true;
                    getBranchBank.RemoveDateTime = DateTime.Now;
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
                    string strMessage = "BranchBank has a account deletion is not possible";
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
                    IsSuccess = true,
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
                IsSuccess = true,
                Message = strMessage
            };
        }
    }
}