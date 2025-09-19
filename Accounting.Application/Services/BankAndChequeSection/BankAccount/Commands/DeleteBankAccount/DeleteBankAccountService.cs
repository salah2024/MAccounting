using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.DeleteBankAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Commands.DeleteBankAccount;

public class DeleteBankAccountService: IDeleteBankAccountService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteBankAccountService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteBankAccount(RequestDeleteBankAccountDto request)
    {
        var getInfoBankAccount = _context.BankAccounts.FirstOrDefault(b => b.ID == request.BankAccountId);
        if (getInfoBankAccount != null)
        {
            getInfoBankAccount.IsDeleted = true;
            getInfoBankAccount.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
        }
        else
        {
            return null;
        }

        return null;
    }
}