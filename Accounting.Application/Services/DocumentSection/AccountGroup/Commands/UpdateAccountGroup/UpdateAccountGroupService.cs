using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.UpdateAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using Accounting.Domain.Entities.AccountingHead;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Commands.UpdateAccountGroup;

public class UpdateAccountGroupService : IUpdateAccountGroupService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateAccountGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateAccountGroup(UpdateAccountGroupFrm reqFrm)
    {
        try
        {
            clsAccountingHead currentAccountGroup = _context.AccountingHeads.Where(a => a.ID == reqFrm.AccountGroupId).FirstOrDefault();
            if (currentAccountGroup != null)
            {
                if (currentAccountGroup.Code == reqFrm.Code)
                {
                    currentAccountGroup.Name = reqFrm.Name;
                    currentAccountGroup.Nature = reqFrm.Nature;
                    currentAccountGroup.Description = reqFrm.Description;
                    currentAccountGroup.Color = reqFrm.Color;
                    currentAccountGroup.IsAlways = reqFrm.IsAlways;
                    currentAccountGroup.UpdateDateTime = DateTime.Now;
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
                    var CheckIsHasChild = _context.AccountingHeads.Any(a => a.ParentId == reqFrm.AccountGroupId);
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
                        var checkExistCode = _context.AccountingHeads.Any(a => a.Code == reqFrm.Code && a.ParentId == null);
                        if (!checkExistCode)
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
                            currentAccountGroup.Name = reqFrm.Name;
                            currentAccountGroup.Nature = reqFrm.Nature;
                            currentAccountGroup.Description = reqFrm.Description;
                            currentAccountGroup.Code = reqFrm.Code;
                            currentAccountGroup.Color = reqFrm.Color;
                            currentAccountGroup.IsAlways = reqFrm.IsAlways;
                            currentAccountGroup.UpdateDateTime = DateTime.Now;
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