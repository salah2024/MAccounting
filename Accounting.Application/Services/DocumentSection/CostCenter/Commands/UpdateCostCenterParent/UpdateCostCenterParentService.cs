using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;
using Accounting.Application.Services.DocumentSection.CostCenter.Forms;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;

public class UpdateCostCenterParentService: IUpdateCostCenterParentService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateCostCenterParentService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateCostCenterParent(UpdateCostCenterParentFrm reqFrm)
    {
        try
        {
            RequestCheckValidParentIdForUpdateCostCenter request = new RequestCheckValidParentIdForUpdateCostCenter()
            {
                CostCenterId = reqFrm.CostCenterId,
                ParentId = reqFrm.ParentId,
            };
            CheckValidParentIdForUpdateCostCenter checkValidParentIdForUpdate = new CheckValidParentIdForUpdateCostCenter(_context,_appLogService);
            bool check = checkValidParentIdForUpdate.CheckIsParentInChildren(request);
            if (!check)
            {
                var result = _context.CostCenters.FirstOrDefault(c => c.ID == reqFrm.CostCenterId);
                if (result != null)
                {
                    result.ParentId = reqFrm.ParentId;
                    _context.SaveChanges();
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = "the parent update was successful"
                    };
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "The record was not found"
                    };
                }
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "It is not possible to move, the sent parent is one of the children of the item"//امکان جابجایی وجود ندارد، والد ارسالی جزو فرزندان آیتم میباشد
                };
            }
        }
        catch(Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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