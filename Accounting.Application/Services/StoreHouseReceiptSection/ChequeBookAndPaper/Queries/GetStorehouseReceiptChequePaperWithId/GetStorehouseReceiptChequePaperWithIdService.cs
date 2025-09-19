using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetStorehouseReceiptChequePaperWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetStorehouseReceiptChequePaperWithId;



public class GetStorehouseReceiptChequePaperWithIdService: IGetStorehouseReceiptChequePaperWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetStorehouseReceiptChequePaperWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultStorehouseReceiptChequePaperDto> GetStorehouseReceiptChequePaperWithId(RequestStorehouseReceiptChequePaperDto Request)
    {
        try
        {
            var qryStorehouseReceiptChequePaper = _context.StorehouseReceiptChequePapers.Where(x => x.ID == Request.StorehouseReceiptChequePaperId)
                .Select(x => new ResultStorehouseReceiptChequePaperDto()
                {
                    ChequePaperId = x.ChequePaperId,
                    ChequeBookId = x.ChequePaper.ChequeBookId,
                    DueDate = x.DueDate,
                    IsChequeOfDay = x.IsChequeOfDay,
                    IssuanceDate = x.IssuanceDate,
                    Value = x.Value,
                }).AsQueryable();
            if (qryStorehouseReceiptChequePaper.Count() != 0)
            {
                ResultStorehouseReceiptChequePaperDto ResultStorehouseReceiptChequePaper = qryStorehouseReceiptChequePaper.FirstOrDefault();
                return new ResultDto<ResultStorehouseReceiptChequePaperDto>()
                {
                    Data = ResultStorehouseReceiptChequePaper,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultStorehouseReceiptChequePaperDto>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = "The record was not found",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting record info";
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

            return new ResultDto<ResultStorehouseReceiptChequePaperDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}