using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.DeleteAccountingHead;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Commands.DeleteAccountingHead;

public class DeleteAccountingHeadService: IDeleteAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService= appLogService;
    }
    public ResultDto DeleteAccountingHead(RequestDeleteAccountingHeadDto request)
    {
        try
        {
            var result = _context.AccountingHeads.FirstOrDefault(c => c.ID == request.AccountingHeadId);
            if (result != null)
            {
                Guid AccountingHeadId = result.ID;
                result.IsDeleted = true;
                result.RemoveDateTime = DateTime.Now;

                List<clsAccountingHeadUserGroup> currentAccountingHeadUserGroups =
                    _context.AccountingHeadUserGroups.Where(x => x.AccountingHeadId == AccountingHeadId).ToList();
                foreach (var item in currentAccountingHeadUserGroups)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = DateTime.Now;
                }
                List<clsAccountingHeadCostCenter> currentAccountingHeadCostCenters =
                    _context.AccountingHeadCostCenters.Where(x => x.AccountingHeadId == AccountingHeadId).ToList();
                foreach (var item in currentAccountingHeadCostCenters)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = DateTime.Now;
                    List<clsAccountingHeadCostCenterSelectedCostCenterGroup> currentAccountingHeadCostCenterSelectedCostCenterGroups =
                        _context.AccountingHeadCostCenterSelectedCostCenterGroups.Where(x => x.AccountingHeadCostCenterId == item.ID).ToList();
                    foreach (var item1 in currentAccountingHeadCostCenterSelectedCostCenterGroups)
                    {
                        item1.IsDeleted = true;
                        item1.RemoveDateTime = DateTime.Now;
                    }
                }

                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Delete was successful"//حذف با موفقیت انجام شد
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "The record was not found"//رکورد یافت نشد
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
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

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}