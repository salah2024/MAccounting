using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllChequeBookForPayingTypeMixed;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllChequeBookForPayingTypeMixed;



public class GetAllChequeBookForPayingTypeMixedService : IGetAllChequeBookForPayingTypeMixedService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllChequeBookForPayingTypeMixedService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllChequeBookForPayingTypeMixedDto>> GetAllChequeBookForPayingTypeMixed()
    {
        int rowsCount = 0;
        var qurGetAllChequeBook = _context.ChequeBooks.Select(x => new ResultGetAllChequeBookForPayingTypeMixedDto()
        {
            Id = x.ID,
            ChequeTypeName = x.ChequeType.Name,
            BankName = x.BankAccount.BranchBank.Bank.BankName + " - " + x.BankAccount.BranchBank.BranchName,
            AccountNumber = x.BankAccount.AccountNum,
        }).AsQueryable();

        var result = qurGetAllChequeBook.ToList();
        return new ResultDto<List<ResultGetAllChequeBookForPayingTypeMixedDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = result,
            ListCount = rowsCount
        };
    }
}