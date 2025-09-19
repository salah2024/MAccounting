using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Commands.UpdateChequePaper;
using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Commands.UpdateChequePaper;
using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ChequeAndBank;

public class ChequePaperFacad: IChequePaperFacad
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public ChequePaperFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    private IGetAllChequePaperWithChequeBookIdService _getAllChequePaperWithChequeBookIdService;
    public IGetAllChequePaperWithChequeBookIdService getAllChequePaperWithChequeBookIdService
    {
        get
        {
            return _getAllChequePaperWithChequeBookIdService = _getAllChequePaperWithChequeBookIdService ??
                                                               new GetAllChequePaperWithChequeBookIdService(
                                                                   _context, _appLogService);
        }
    }

    private IUpdateChequePaperService _updateChequePaperService;
    public IUpdateChequePaperService updateChequePaperService
    {
        get
        {
            return _updateChequePaperService =
                _updateChequePaperService ?? new UpdateChequePaperService(_context, _appLogService);
        }
    }

    private IGetAllStatusChequeForUpdateChequePaperService _getAllStatusChequeForUpdateChequePaperService;

    public IGetAllStatusChequeForUpdateChequePaperService getAllStatusChequeForUpdateChequePaperService
    {
        get
        {
            return _getAllStatusChequeForUpdateChequePaperService =
                _getAllStatusChequeForUpdateChequePaperService ??
                new GetAllStatusChequeForUpdateChequePaperService(_context, _appLogService);
        }
    }
}