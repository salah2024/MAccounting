using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.DeleteBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.InsertNewBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.UpdateBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetAllBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.Bank.Commands.DeleteBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Commands.InsertNewBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Commands.UpdateBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetAllBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;
using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankWithId;
using AutoMapper;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ChequeAndBank;

public class BankFacad: IBankFacad
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;
    private IHttpContextAccessor _httpContextAccessor;
    private IMapper _mapper;

    public BankFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IMapper mapper)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _mapper = mapper;
    }
    private IInsertNewBankService _insertNewBankService;
    public IInsertNewBankService insertNewBankService
    {
        get
        {
            return _insertNewBankService = _insertNewBankService ?? new InsertNewBankService(_context, _appLogService);
        }

    }

    private IGetAllBankService _getAllBanksService;
    public IGetAllBankService getAllBanksService
    {
        get
        {
            return _getAllBanksService = _getAllBanksService ?? new GetAllBankService(_context, _httpContextAccessor);
        }
    }

    private IUpdateBankService _updateBankService;
    public IUpdateBankService updateBankService
    {
        get
        {
            return _updateBankService = _updateBankService ?? new UpdateBankService(_context, _appLogService);
        }
    }

    private IDeleteBankService _deleteBankService;
    public IDeleteBankService deleteBankService
    {
        get
        {
            return _deleteBankService = _deleteBankService ?? new DeleteBankService(_context, _appLogService);
        }
    }

    private IGetBankWithIdService _getBankWithIdService;
    public IGetBankWithIdService getBankWithIdService
    {
        get
        {
            return _getBankWithIdService = _getBankWithIdService ?? new GetBankWithIdService(_context, _appLogService);
        }
    }

    private IGetBankBranchesWithIdService _getBankBranchesWithIdService;
    public IGetBankBranchesWithIdService getBankBranchesWithIdService
    {
        get
        {
            return _getBankBranchesWithIdService = _getBankBranchesWithIdService ??
                                                   new GetBankBranchesWithIdService(_context, _appLogService);
        }

    }
}