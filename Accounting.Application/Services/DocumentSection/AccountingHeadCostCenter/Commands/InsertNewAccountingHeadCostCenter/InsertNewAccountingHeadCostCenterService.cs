using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Commands.InsertNewAccountingHeadCostCenter;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Commands.InsertNewAccountingHeadCostCenter;



public class InsertNewAccountingHeadCostCenterService: IInsertNewAccountingHeadCostCenterService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewAccountingHeadCostCenterService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultInsertNewAccountingHeadCostCenterService> InsertNewAccountingHeadCostCenter(NewAccountingHeadCostCenterFrm request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            clsAccountingHeadCostCenter accountingHeadCostCenter = new clsAccountingHeadCostCenter()
            {
                AccountingHeadId = request.AccountingHeadId,
                CostCenterId = request.CostCenterId
            };
            _context.AccountingHeadCostCenters.Add(accountingHeadCostCenter);
            _context.SaveChanges();
            string strMessage = "insert was done correctly";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Information,
                ApplicationName = "Information"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultInsertNewAccountingHeadCostCenterService>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewAccountingHeadCostCenterService()
                {
                    AccountingHeadCostCenterId = accountingHeadCostCenter.ID
                }
            };
        }
        catch(Exception ex)
        {
            string strMessage = "An error occurred while inserting";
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
            return new ResultDto<ResultInsertNewAccountingHeadCostCenterService>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewAccountingHeadCostCenterService()
                    
            };
        }
    }
}