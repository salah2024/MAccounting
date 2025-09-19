using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.UpdateStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Forms.UpdateStorehouseArrangement;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.StoreHouse;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.UpdateStorehouseArrangement;

public class UpdateStorehouseArrangementService: IUpdateStorehouseArrangementService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateStorehouseArrangementService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateStorehouseArrangement(UpdateStorehouseArrangementFrm reqFrm)
    {
        try
        {
            clsStorehouse currentStorehouse = _context.Storehouses.Where(a => a.ID == reqFrm.StorehouseArrangementId).FirstOrDefault();
            if (currentStorehouse != null)
            {
                if (currentStorehouse.Code == reqFrm.Code)
                {
                    currentStorehouse.Name = reqFrm.Name;
                    currentStorehouse.Description = reqFrm.Description;
                    currentStorehouse.UpdateDateTime = DateTime.Now;
                    _context.SaveChanges();
                    string strMessage = "Update was successful";
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = strMessage
                    };
                }
                else
                {
                    var CheckIsHasChild = _context.Storehouses.Any(a => a.ParentId == reqFrm.StorehouseArrangementId);
                    if (CheckIsHasChild)
                    {
                        string strMessage = "can not change code, the record has child in AccountingHead";
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = strMessage
                        };
                    }
                    else
                    {
                        var checkExistCode = _context.Storehouses.Any(a => a.Code == reqFrm.Code && a.ParentId == currentStorehouse.ParentId);
                        if (checkExistCode)
                        {
                            string strMessage = "The Item Code Entered Is Duplicate";
                            return new ResultDto()
                            {
                                IsSuccess = false,
                                Message = strMessage
                            };
                        }
                        else
                        {
                            currentStorehouse.Name = reqFrm.Name;
                            currentStorehouse.Description = reqFrm.Description;
                            currentStorehouse.Code = reqFrm.Code;
                            currentStorehouse.UpdateDateTime = DateTime.Now;
                            _context.SaveChanges();
                            string strMessage = "Update was successful";
                            return new ResultDto()
                            {
                                IsSuccess = true,
                                Message = strMessage
                            };
                        }
                    }
                }
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch (Exception ex)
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