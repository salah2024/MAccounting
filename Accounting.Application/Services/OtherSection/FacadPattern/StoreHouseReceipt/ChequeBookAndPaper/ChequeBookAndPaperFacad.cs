using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.ChequeBookAndPaper;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.DeleteStorehouseReceiptChequePaper;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.InsertStorehouseReceiptChequePaper;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.UpdateStorehouseReceiptChequePaper;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetActiveChequePaperWithChequeBookId;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllStorehouseReceiptChequePaper;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetStorehouseReceiptChequePaperWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.DeleteStorehouseReceiptChequePaper;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.InsertStorehouseReceiptChequePaper;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.UpdateStorehouseReceiptChequePaper;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetActiveChequePaperWithChequeBookId;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllStorehouseReceiptChequePaper;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetStorehouseReceiptChequePaperWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.StoreHouseReceipt.ChequeBookAndPaper;

public class ChequeBookAndPaperFacad : IChequeBookAndPaperFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public ChequeBookAndPaperFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    private IGetAllChequeBookService _getAllChequeBookService;
    public IGetAllChequeBookService getAllChequeBookService
    {
        get
        {
            return _getAllChequeBookService = _getAllChequeBookService ?? new GetAllChequeBookService(_context, _appLogService);
        }
    }
    private IGetAllChequePaperWithChequeBookIdService _getAllChequePaperWithChequeBookIdService;
    public IGetAllChequePaperWithChequeBookIdService getAllChequePaperWithChequeBookIdService
    {
        get
        {
            return _getAllChequePaperWithChequeBookIdService = _getAllChequePaperWithChequeBookIdService ?? new GetAllChequePaperWithChequeBookIdService(_context);
        }
    }
    private IGetActiveChequePaperWithChequeBookIdService _getActiveChequePaperWithChequeBookIdService;
    public IGetActiveChequePaperWithChequeBookIdService getActiveChequePaperWithChequeBookIdService
    {
        get
        {
            return _getActiveChequePaperWithChequeBookIdService = _getActiveChequePaperWithChequeBookIdService ?? new GetActiveChequePaperWithChequeBookIdService(_context);
        }
    }
    private IGetStorehouseReceiptChequePaperWithIdService _getStorehouseReceiptChequePaperWithIdService;
    public IGetStorehouseReceiptChequePaperWithIdService getStorehouseReceiptChequePaperWithIdService
    {
        get
        {
            return _getStorehouseReceiptChequePaperWithIdService = _getStorehouseReceiptChequePaperWithIdService ?? new GetStorehouseReceiptChequePaperWithIdService(_context, _appLogService);
        }
    }

    private IInsertStorehouseReceiptChequePaperService _insertStorehouseReceiptChequePaperService;
    public IInsertStorehouseReceiptChequePaperService insertStorehouseReceiptChequePaperService
    {
        get
        {
            return _insertStorehouseReceiptChequePaperService = _insertStorehouseReceiptChequePaperService ?? new InsertStorehouseReceiptChequePaperService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllStorehouseReceiptChequePaperService _getAllStorehouseReceiptChequePaperService;
    public IGetAllStorehouseReceiptChequePaperService getAllStorehouseReceiptChequePaperService
    {
        get
        {
            return _getAllStorehouseReceiptChequePaperService = _getAllStorehouseReceiptChequePaperService ?? new GetAllStorehouseReceiptChequePaperService(_context, _appLogService);
        }
    }
    private IUpdateStorehouseReceiptChequePaperService _updateStorehouseReceiptChequePaperService;
    public IUpdateStorehouseReceiptChequePaperService updateStorehouseReceiptChequePaperService
    {
        get
        {
            return _updateStorehouseReceiptChequePaperService = _updateStorehouseReceiptChequePaperService ?? new UpdateStorehouseReceiptChequePaperService(_context);
        }
    }

    private IDeleteStorehouseReceiptChequePaperService _deleteStorehouseReceiptChequePaperService;
    public IDeleteStorehouseReceiptChequePaperService deleteStorehouseReceiptChequePaperService
    {
        get
        {
            return _deleteStorehouseReceiptChequePaperService = _deleteStorehouseReceiptChequePaperService ?? new DeleteStorehouseReceiptChequePaperService(_context);
        }
    }
}