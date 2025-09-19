using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.UpdateAccountingHeadParent;
using Accounting.Application.Services.DocumentSection.AccountingHead.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Commands.UpdateAccountingHeadParent;

public class UpdateAccountingHeadParentService: IUpdateAccountingHeadParentService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateAccountingHeadParentService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateAccountingHeadParent(UpdateAccountingHeadParentFrm reqFrm)
    {
        try
        {
            RequestCheckValidParentIdForUpdateAccountingHead request = new RequestCheckValidParentIdForUpdateAccountingHead()
            {
                AccountingHeadId = reqFrm.AccountingHeadId,
                ParentId = reqFrm.ParentId,
            };
            CheckValidParentIdForUpdateAccountingHead checkValidParentIdForUpdate = new CheckValidParentIdForUpdateAccountingHead(_context);
            bool check = checkValidParentIdForUpdate.CheckIsParentInChildren(request);
            if (!check)
            {
                var result = _context.AccountingHeads.FirstOrDefault(c => c.ID == reqFrm.AccountingHeadId);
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