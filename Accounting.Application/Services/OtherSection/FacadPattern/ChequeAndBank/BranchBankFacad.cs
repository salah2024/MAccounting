using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.InsertNewBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.UpdateBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetAllBranchBankWithBankId;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.InsertNewBranchBank;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.UpdateBranchBank;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBranchBankWithBankId;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ChequeAndBank;

public class BranchBankFacad: IBranchBankFacad
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public BranchBankFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IGetAllBankForInsertBranchBankService _getAllBankForInsertBranchBankService;
    public IGetAllBankForInsertBranchBankService getAllBankForInsertBranchBankService
    {
        get
        {
            return _getAllBankForInsertBranchBankService = _getAllBankForInsertBranchBankService ??
                                                           new GetAllBankForInsertBranchBankService(_context,
                                                               _appLogService);
        }
    }

    private IInsertNewBranchBankService _insertNewBranchBankService;
    public IInsertNewBranchBankService insertNewBranchBankService
    {
        get
        {
            return _insertNewBranchBankService = _insertNewBranchBankService ??
                                                 new InsertNewBranchBankService(_context, _appLogService);
        }

    }

    private IUpdateBranchBankService _updateBranchBankService;
    public IUpdateBranchBankService updateBranchBankService
    {
        get
        {
            return _updateBranchBankService =
                _updateBranchBankService ?? new UpdateBranchBankService(_context, _appLogService);
        }

    }

    private IDeleteBranchBankService _deleteBranchBankService;
    public IDeleteBranchBankService deleteBranchBankService
    {
        get
        {
            return _deleteBranchBankService =
                _deleteBranchBankService ?? new DeleteBranchBankService(_context, _appLogService);
        }
    }

    private IGetBranchBankWithIdService _getBranchBankWithIdService;
    public IGetBranchBankWithIdService getBranchBankWithIdService
    {
        get
        {
            return _getBranchBankWithIdService = _getBranchBankWithIdService ??
                                                 new GetBranchBankWithIdService(_context, _appLogService);
        }

    }

    private IGetAllBranchBankWithBankIdService _getAllBranchBankWithBankIdService;
    public IGetAllBranchBankWithBankIdService getAllBranchBankWithBankIdService
    {
        get
        {
            return _getAllBranchBankWithBankIdService = _getAllBranchBankWithBankIdService ??
                                                        new GetAllBranchBankWithBankIdService(_context,
                                                            _appLogService);
        }

    }
}