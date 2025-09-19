using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllStorehouseReceiptChequePaper;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllStorehouseReceiptChequePaper;



public class GetAllStorehouseReceiptChequePaperService : IGetAllStorehouseReceiptChequePaperService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllStorehouseReceiptChequePaperService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllStorehouseReceiptChequePaperDto>> GetAllStorehouseReceiptChequePaper(RequestGetAllStorehouseReceiptChequePaperDto Request)
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllChequeBook = _context.StorehouseReceiptChequePapers.Where(x => x.StorehouseReceiptId == Request.StorehouseReceiptId)
                .Select(x => new ResultGetAllStorehouseReceiptChequePaperDto()
                {
                    Id = x.ID,
                    IssuanceDate = x.IssuanceDate,
                    DueDate = x.DueDate,
                    SerialNumber = x.ChequePaper.SerialNumber,
                    ShenaseSayadi = x.ChequePaper.ShenaseSayadi,
                    Value = x.Value,
                    IsChequeOfDay = x.IsChequeOfDay,
                }).AsQueryable();

            var result = qurGetAllChequeBook.ToList();
            return new ResultDto<List<ResultGetAllStorehouseReceiptChequePaperDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result,
                ListCount = rowsCount
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultGetAllStorehouseReceiptChequePaperDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllStorehouseReceiptChequePaperDto>(),
                ListCount = 0
            };
        }
    }
}