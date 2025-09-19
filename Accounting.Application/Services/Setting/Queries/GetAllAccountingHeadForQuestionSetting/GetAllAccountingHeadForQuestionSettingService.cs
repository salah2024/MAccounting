using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Setting.Queries.GetAllAccountingHeadForQuestionSetting;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Setting.Queries.GetAllAccountingHeadForQuestionSetting;

public class GetAllAccountingHeadForQuestionSettingService: IGetAllAccountingHeadForQuestionSettingService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllAccountingHeadForQuestionSettingService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllAccountingHeadForQuestionSettingDto>> GetAllAccountingHeadForQuestionSetting()
    {
        try
        {
            List<ResultGetAllAccountingHeadForQuestionSettingDto> lstAccountingHead = _context.AccountingHeads
                .Select(p => new ResultGetAllAccountingHeadForQuestionSettingDto
                {
                    Id = p.ID,
                    ParentId = p.ParentId,
                    Code = p.Code,
                    Name = p.Name,
                    IsPerson = p.IsPerson,
                    IsNode = !(_context.AccountingHeads.Any(x => x.ParentId == p.ID) || p.ParentId == null),//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
                }).ToList();
            List<ResultGetAllAccountingHeadForQuestionSettingDto> lstAllBaseInfoes = new List<ResultGetAllAccountingHeadForQuestionSettingDto>();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllAccountingHeadForQuestionSettingDto>>()
            {
                Data = lstAccountingHead,
                IsSuccess = true,
                Message = strMessage,
                ListCount = lstAccountingHead.Count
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

            return new ResultDto<List<ResultGetAllAccountingHeadForQuestionSettingDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}