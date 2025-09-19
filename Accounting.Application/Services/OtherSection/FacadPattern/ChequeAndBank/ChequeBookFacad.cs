using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Commands.InsertNewChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankForComboInChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetChequeTypeForInsertChequeBook;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Commands.InsertNewChequeBook;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBankForComboInChequeBook;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetChequeTypeForInsertChequeBook;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ChequeAndBank;

public class ChequeBookFacad: IChequeBookFacad
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public ChequeBookFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IGetChequeTypeForInsertChequeBookService _GetChequeTypeForInsertChequeBookService;

    public IGetChequeTypeForInsertChequeBookService GetChequeTypeForInsertChequeBookService
    {
        get
        {
            return _GetChequeTypeForInsertChequeBookService = _GetChequeTypeForInsertChequeBookService ??
                                                              new GetChequeTypeForInsertChequeBookService(_context,
                                                                  _appLogService);
        }

    }

    private IInsertNewChequeBookService _InsertNewChequeBookService;
    public IInsertNewChequeBookService InsertNewChequeBookService
    {
        get
        {
            return _InsertNewChequeBookService = _InsertNewChequeBookService ??
                                                 new InsertNewChequeBookService(_context, _appLogService);
        }
    }

    private IGetAllBankForComboInChequeBookService _getAllBankForComboInChequeBookService;
    public IGetAllBankForComboInChequeBookService getAllBankForComboInChequeBookService
    {
        get
        {
            return _getAllBankForComboInChequeBookService = _getAllBankForComboInChequeBookService ??
                                                            new GetAllBankForComboInChequeBookService(_context,
                                                                _appLogService);
        }
    }

    private IGetAllBranchBankForComboInChequeBookService _getAllBranchBankForComboInChequeBookService;
    public IGetAllBranchBankForComboInChequeBookService getAllBranchBankForComboInChequeBookService
    {
        get
        {
            return _getAllBranchBankForComboInChequeBookService = _getAllBranchBankForComboInChequeBookService ??
                                                                  new GetAllBranchBankForComboInChequeBookService(
                                                                      _context, _appLogService);
        }
    }

    private IGetAllBankAccountForComboInChequeBookService _getAllAccountForComboInChequeBookService;
    public IGetAllBankAccountForComboInChequeBookService getAllAccountForComboInChequeBookService
    {
        get
        {
            return _getAllAccountForComboInChequeBookService = _getAllAccountForComboInChequeBookService ??
                                                               new GetAllBankAccountForComboInChequeBookService(
                                                                   _context, _appLogService);
        }
    }

    private IGetAllChequeBookWithBankAccountIdService _getAllChequeBookWithBankAccountIdService;
    public IGetAllChequeBookWithBankAccountIdService getAllChequeBookWithBankAccountIdService
    {
        get
        {
            return _getAllChequeBookWithBankAccountIdService = _getAllChequeBookWithBankAccountIdService ??
                                                               new GetAllChequeBookWithBankAccountIdService(
                                                                   _context, _appLogService);
        }
    }
}