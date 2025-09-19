using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Setting.Queries.GetValueTypeForGetAllQuestionSetting;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Setting.Queries.GetValueTypeForGetAllQuestionSetting;

public class GetValueTypeForGetAllQuestionSettingService: IGetValueTypeForGetAllQuestionSettingService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetValueTypeForGetAllQuestionSettingService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultValueTypeGetAllQuestionSettingForSettingDto>> GetValueTypeForGetAllQuestionSetting()
    {
        try
        {
            List<ResultValueTypeGetAllQuestionSettingForSettingDto> QuestionSetting = 
                _context.BaseInfos.Where(x=>x.BaseInfoType.Name.ToLower() == "valuetype" && 
                                            (x.Name=="%" || x.Name.ToLower()== "num"))
                    .Select(p => new ResultValueTypeGetAllQuestionSettingForSettingDto()
                    {
                        Id = p.ID,
                        Name = p.Name,
                        Order = p.Order
                    }).OrderBy(x=>x.Order).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultValueTypeGetAllQuestionSettingForSettingDto>>()
            {
                Data = QuestionSetting,
                IsSuccess = true,
                Message = strMessage,
                ListCount = QuestionSetting.Count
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

            return new ResultDto<List<ResultValueTypeGetAllQuestionSettingForSettingDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }

}