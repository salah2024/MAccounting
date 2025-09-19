using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.GetAccountingHeadForComboInReportsAllBook;
using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;
using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.ReportGetAllBooksWithAccountingheadId;
using Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;
using Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;
using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;
using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;
using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Reports.ReportSellFactor;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Document;
public interface IReportsFacad
{
    IGetAllBooksWithAccountingheadIdService getAllBooksWithAccountingheadIdService { get; }
    IGetAccountingHeadForComboInReportsAllBookService getAccountingHeadForComboInReportsAllBookService { get; }
    IGetDailyBooksService dailyBooksService { get; }
    IGetAllPersonsAccountService getAllPersonsAccountService { get; }
    IGetAllUsersWithUserGroupForAllPersonsAccountService getAllUsersWithUserGroupForAllPersonsAccountService { get; }
    IReportGetAllBooksWithAccountingheadIdService reportGetAllBooksWithAccountingheadIdService { get; }
    IReportDailyBooksService reportDailyBooksService { get; }
    IReportGetAllPersonsAccountService reportGetAllPersonsAccountService { get; }
    IReportSellFactorService reportSellFactorService { get; }
    IReportStoreHouseReceiptService reportStoreHouseReceiptService { get; }
}
