using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.GetAccountingHeadForComboInReportsAllBook;
using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;
using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.ReportGetAllBooksWithAccountingheadId;
using Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;
using Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;
using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;
using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;
using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Reports.ReportSellFactor;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;
using Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAccountingHeadForComboInReportsAllBook;
using Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;
using Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.ReportGetAllBooksWithAccountingheadId;
using Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;
using Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;
using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;
using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;
using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;
using Accounting.Application.Services.SellFactorSection.SellFactor.Reports.ReportSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Document;

public class ReportsFacad : IReportsFacad
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ReportsFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private IGetAllBooksWithAccountingheadIdService _getAllBooksWithAccountingheadIdService;
    public IGetAllBooksWithAccountingheadIdService getAllBooksWithAccountingheadIdService
    {
        get
        {
            return _getAllBooksWithAccountingheadIdService = _getAllBooksWithAccountingheadIdService ?? new GetAllBooksWithAccountingheadIdService(_context,_httpContextAccessor);
        }
    }

    private IGetAccountingHeadForComboInReportsAllBookService _getAccountingHeadForComboInReportsAllBookService;
    public IGetAccountingHeadForComboInReportsAllBookService getAccountingHeadForComboInReportsAllBookService
    {
        get
        {
            return _getAccountingHeadForComboInReportsAllBookService = _getAccountingHeadForComboInReportsAllBookService ?? new GetAccountingHeadForComboInReportsAllBookService(_context,_httpContextAccessor);
        }
    }

    private IGetDailyBooksService _dailyBooksService;
    public IGetDailyBooksService dailyBooksService
    {
        get
        {
            return _dailyBooksService = _dailyBooksService ?? new GetDailyBooksService(_context,_httpContextAccessor);
        }
    }

    private IGetAllPersonsAccountService _getAllPersonsAccountService;
    public IGetAllPersonsAccountService getAllPersonsAccountService
    {
        get
        {
            return _getAllPersonsAccountService = _getAllPersonsAccountService ?? new GetAllPersonsAccountService(_context,_httpContextAccessor);
        }
    }

    private IGetAllUsersWithUserGroupForAllPersonsAccountService _getAllUsersWithUserGroupForAllPersonsAccountService;
    public IGetAllUsersWithUserGroupForAllPersonsAccountService getAllUsersWithUserGroupForAllPersonsAccountService
    {
        get
        {
            return _getAllUsersWithUserGroupForAllPersonsAccountService = _getAllUsersWithUserGroupForAllPersonsAccountService 
                ?? new GetAllUsersWithUserGroupForAllPersonsAccountService(_context);
        }
    }

    private IReportGetAllBooksWithAccountingheadIdService _reportGetAllBooksWithAccountingheadIdService;
    public IReportGetAllBooksWithAccountingheadIdService reportGetAllBooksWithAccountingheadIdService
    {
        get
        {
            return _reportGetAllBooksWithAccountingheadIdService = _reportGetAllBooksWithAccountingheadIdService
                ?? new ReportGetAllBooksWithAccountingheadIdService(_context,_httpContextAccessor);
        }
    }

    private IReportDailyBooksService _reportDailyBooksService;
    public IReportDailyBooksService reportDailyBooksService
    {
        get
        {
            return _reportDailyBooksService = _reportDailyBooksService ?? new ReportDailyBooksService(_context,_httpContextAccessor);
        }
    }

    private IReportGetAllPersonsAccountService _reportGetAllPersonsAccountService;
    public IReportGetAllPersonsAccountService reportGetAllPersonsAccountService
    {
        get
        {
            return _reportGetAllPersonsAccountService = _reportGetAllPersonsAccountService ?? new ReportGetAllPersonsAccountService(_context,_httpContextAccessor);
        }
    }

    private IReportSellFactorService _reportSellFactorService;
    public IReportSellFactorService reportSellFactorService
    {
        get
        {
            return _reportSellFactorService = _reportSellFactorService ?? new ReportSellFactorService(_context,_httpContextAccessor);
        }
    }

    private IReportStoreHouseReceiptService _reportStoreHouseReceiptService;
    public IReportStoreHouseReceiptService reportStoreHouseReceiptService
    {
        get
        {
            return _reportStoreHouseReceiptService = _reportStoreHouseReceiptService ?? new ReportStoreHouseReceiptService(_context,_httpContextAccessor);
        }
    }
}
