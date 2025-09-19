using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Setting.Queries.GetAllSettingValues;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Setting.Queries.GetAllSettingValues;

public class GetAllSettingValuesService: IGetAllSettingValuesService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllSettingValuesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto> GetAllSettingValues()
    {
        try
        {
            List<ResultGetAllSettingValuesBoolDto> SettingValuesBool = _context.Settings.Where(x => x.IsActive == true 
                    && x.QuestionSetting.ObjectShowTypeName=="bool")
                .Select(item=>new ResultGetAllSettingValuesBoolDto
                {
                    AnswerBool = item.AnswerBool,
                    ObjectShowTypeName = item.QuestionSetting.ObjectShowTypeName,
                    QuestionId = item.QuestionId
                }).ToList();
            //////////
            List<ResultGetAllSettingValuesSelectDto> SettingValuesSelect = _context.Settings.Where(x => x.IsActive == true
                    && x.QuestionSetting.ObjectShowTypeName == "select")
                .Select(item => new ResultGetAllSettingValuesSelectDto
                {
                    AnswerInBaseInfoId = item.AnswerInBaseInfoId,
                    ObjectShowTypeName = item.QuestionSetting.ObjectShowTypeName,
                    QuestionId = item.QuestionId
                }).ToList();
            ////////////////
            List<ResultGetAllSettingValuesNumberDto> SettingValuesNumber = _context.Settings.Where(x => x.IsActive == true
                    && x.QuestionSetting.ObjectShowTypeName == "number")
                .Select(item => new ResultGetAllSettingValuesNumberDto
                {
                    AnswerValue = item.AnswerValue,
                    AnswerValueTypeId = item.AnswerValueTypeId,
                    ObjectShowTypeName = item.QuestionSetting.ObjectShowTypeName,
                    QuestionId = item.QuestionId
                }).ToList();
            ////////////////
            List<ResultGetAllSettingValuesTextDto> SettingValuesText = _context.Settings.Where(x => x.IsActive == true
                    && x.QuestionSetting.ObjectShowTypeName == "text")
                .Select(item => new ResultGetAllSettingValuesTextDto
                {
                    AnswerValueText = item.AnswerValueText,
                    AnswerValueTypeId = item.AnswerValueTypeId,
                    ObjectShowTypeName = item.QuestionSetting.ObjectShowTypeName,
                    QuestionId = item.QuestionId
                }).ToList();
            //////////////////
            List<ResultGetAllAccountingHeadDefaultForRecieptsDto> AllAccountingHeadDefaultForReciepts = _context.AccountingHeadDefaultForRecieptses
                .Where(x => x.IsActive == true)
                .Select(p => new ResultGetAllAccountingHeadDefaultForRecieptsDto()
                {
                    QuestionId = p.QuestionSettingId,
                    AccountingHeadId=p.AccountingHeadId,
                    ObjectShowTypeName= p.QuestionSetting.ObjectShowTypeName,
                }).ToList();
            ///////////////////
            ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto AllSettingValuesAndAccountingHeadDefaultForReciepts
                = new ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto()
                {
                    lstAccountingHeadDefaultForReciepts = AllAccountingHeadDefaultForReciepts,
                    lstSettingValuesBool = SettingValuesBool,
                    lstSettingValuesNumber = SettingValuesNumber,
                    lstSettingValuesText= SettingValuesText,
                    lstSettingValuesSelect = SettingValuesSelect,
                };

            string strMessage = "The list was returned correctly";
            return new ResultDto<ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto>()
            {
                Data = AllSettingValuesAndAccountingHeadDefaultForReciepts,
                IsSuccess = true,
                Message = strMessage,
                ListCount = SettingValuesBool.Count + AllAccountingHeadDefaultForReciepts.Count 
                                                    + SettingValuesSelect.Count + SettingValuesNumber.Count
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

            return new ResultDto<ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}

public class ResultGetAllSettingValuesBoolDto
{
    public Guid QuestionId { get; set; }
    public bool? AnswerBool { get; set; }
    public string ObjectShowTypeName { get; set; }
}

public class ResultGetAllSettingValuesSelectDto
{
    public Guid QuestionId { get; set; }
    public Guid? AnswerInBaseInfoId { get; set; }
    public string ObjectShowTypeName { get; set; }
}
public class ResultGetAllSettingValuesNumberDto
{
    public Guid QuestionId { get; set; }
    public decimal? AnswerValue { get; set; }
    public Guid? AnswerValueTypeId { get; set; }
    public string ObjectShowTypeName { get; set; }
}

public class ResultGetAllSettingValuesTextDto
{
    public Guid QuestionId { get; set; }
    public string AnswerValueText { get; set; }
    public Guid? AnswerValueTypeId { get; set; }
    public string ObjectShowTypeName { get; set; }
}