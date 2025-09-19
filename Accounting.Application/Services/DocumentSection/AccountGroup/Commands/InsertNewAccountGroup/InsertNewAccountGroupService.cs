using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.InsertNewAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.AccountingHead;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Commands.InsertNewAccountGroup;

public class InsertNewAccountGroupService: IInsertNewAccountGroupService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewAccountGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAddNewAccountGroupDto> InsertNewAccountGroup(NewAccountGroupFrm reqFrm)
    {
        try
        {
            var CheckExistCode = _context.AccountingHeads.Any(a => a.Code == reqFrm.Code);
            if (!CheckExistCode)
            {
                clsAccountingHead AccountingHead = new clsAccountingHead()
                {
                    ParentId = null,
                    Name = reqFrm.Name,
                    Code = reqFrm.Code,
                    Description = reqFrm.Description,
                    Nature = reqFrm.Nature,
                    Color = reqFrm.Color,
                    IsAlways = reqFrm.IsAlways,
                    IsHasChild=true
                };
                _context.AccountingHeads.Add(AccountingHead);
                _context.SaveChanges();
                string strMessage = "insert was done correctly";
                return new ResultDto<ResultAddNewAccountGroupDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = new ResultAddNewAccountGroupDto()
                    {
                        AccountHeadId = AccountingHead.ID
                    }
                };
            }
            else
            {
                return new ResultDto<ResultAddNewAccountGroupDto>()
                {
                    IsSuccess = false,
                    Message = "The Item Entered Is Duplicate",
                    Data = new ResultAddNewAccountGroupDto()
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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
            return new ResultDto<ResultAddNewAccountGroupDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultAddNewAccountGroupDto()
            };
        }
    }
}