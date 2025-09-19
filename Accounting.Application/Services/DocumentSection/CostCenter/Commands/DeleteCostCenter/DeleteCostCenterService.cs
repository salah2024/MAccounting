using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.DeleteCostCenter;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.DeleteCostCenter;

internal class DeleteCostCenterService : IDeleteCostCenterService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteCostCenterService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteCostCenter(RequestDeleteCostCenterDto request)
    {
        try
        {
            var costCenter = _context.CostCenters.FirstOrDefault(c => c.ID == request.Id);
            if (costCenter != null)
            {
                var checkHasChild = _context.CostCenters.Any(c => c.ParentId == costCenter.ID);
                if (!checkHasChild)
                {
                    var checkCostCenterInAccountingHeadCostCenter =
                        _context.AccountingHeadCostCenters.Any(a => a.CostCenterId == request.Id);

                    if (!checkCostCenterInAccountingHeadCostCenter)
                    {

                        var checkCostCenterIdInAccountingHeadCostCenterSelectedCostCenterGroup =
                            _context.AccountingHeadCostCenterSelectedCostCenterGroups.Any(a => a.CostCenterId == request.Id);

                        if (!checkCostCenterIdInAccountingHeadCostCenterSelectedCostCenterGroup)
                        {

                            var checkCostCenterIdInDocumentDetailsCostCenter =
                                _context.DocumentDetailsCostCenters.Any(a => a.CostCenterId == request.Id);

                            if (!checkCostCenterIdInDocumentDetailsCostCenter)
                            {
                                costCenter.IsDeleted = true;
                                costCenter.RemoveDateTime = DateTime.Now;
                                _context.SaveChanges();
                                return new ResultDto()
                                {
                                    IsSuccess = true,
                                    Message = "Delete was successful"
                                };
                            }
                            else
                            {

                                return new ResultDto()
                                {
                                    IsSuccess = false,
                                    Message = "cost center Used In DocumentDetailsCostCenter deletion is not possible"
                                };

                            }
                        }
                        else
                        {

                            return new ResultDto()
                            {
                                IsSuccess = false,
                                Message = "cost center Used In AccountingHeadCostCenterSelectedCostCenterGroup deletion is not possible"
                            };

                        }

                    }
                    else
                    {

                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = "cost center Used In AccountingHeadCostCenter deletion is not possible"
                        };

                    }
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "cost center has child deletion is not possible"
                    };
                }
                   

            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "No record found"
                };
            }

        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = ex.Message;
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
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