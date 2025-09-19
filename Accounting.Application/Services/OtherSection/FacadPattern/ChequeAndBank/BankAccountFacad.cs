using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.InsertNewBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.UpdateBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAccountTypeForInsertBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankForComboInBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Commands.InsertNewBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Commands.UpdateBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAccountTypeForInsertBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankForComboInBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ChequeAndBank;

public class BankAccountFacad: IBankAccountFacad
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public BankAccountFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IGetAccountTypeForInsertBankAccountService _getAccountTypeForInsertBankAccountService;
    public IGetAccountTypeForInsertBankAccountService getAccountTypeForInsertBankAccountService
    {
        get
        {
            return _getAccountTypeForInsertBankAccountService = _getAccountTypeForInsertBankAccountService ??
                                                                new GetAccountTypeForInsertBankAccountService(
                                                                    _context, _appLogService);
        }
    }

    private IInsertNewBankAccountService _insertNewBankAccountService;
    public IInsertNewBankAccountService insertNewBankAccountService
    {
        get
        {
            return _insertNewBankAccountService = _insertNewBankAccountService ??
                                                  new InsertNewBankAccountService(_context, _appLogService);
        }
    }

    private IGetBankBranchesWithBankIdService _getBankBranchesWithBankIdService;
    public IGetBankBranchesWithBankIdService getBankBranchesWithBankIdService
    {
        get
        {
            return _getBankBranchesWithBankIdService = _getBankBranchesWithBankIdService ??
                                                       new GetBankBranchesWithBankIdService(_context,
                                                           _appLogService);
        }

    }

    private IUpdateBankAccountService _updateBankAccountService;
    public IUpdateBankAccountService updateBankAccountService
    {
        get
        {
            return _updateBankAccountService =
                _updateBankAccountService ?? new UpdateBankAccountService(_context, _appLogService);
        }
    }

    private IGetAllBankAccountService _getAllBankAccountService;
    public IGetAllBankAccountService getAllBankAccountService
    {
        get
        {
            return _getAllBankAccountService =
                _getAllBankAccountService ?? new GetAllBankAccountService(_context, _appLogService);
        }
    }

    private IGetBankAccountWithIdService _getBankAccountWithIdService;
    public IGetBankAccountWithIdService getBankAccountWithIdService
    {
        get
        {
            return _getBankAccountWithIdService = _getBankAccountWithIdService ??
                                                  new GetBankAccountWithIdService(_context, _appLogService);
        }
    }

    private IGetAllBankForComboInBankAccountService _getAllBankForComboInBankAccountService;
    public IGetAllBankForComboInBankAccountService getAllBankForComboInBankAccountService
    {
        get
        {
            return _getAllBankForComboInBankAccountService = _getAllBankForComboInBankAccountService ??
                                                             new GetAllBankForComboInBankAccountService(_context,
                                                                 _appLogService);
        }
    }

    private IGetAllBranchBankWithBankIdForComboInBankAccountService
        _getAllBranchBankWithBankIdForComboInBankAccountService;
    public IGetAllBranchBankWithBankIdForComboInBankAccountService getAllBranchBankWithBankIdForComboInBankAccountService
    {
        get
        {
            return _getAllBranchBankWithBankIdForComboInBankAccountService =
                _getAllBranchBankWithBankIdForComboInBankAccountService ??
                new GetAllBranchBankWithBankIdForComboInBankAccountService(_context, _appLogService);
        }
    }
}