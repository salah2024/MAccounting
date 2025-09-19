using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Setting.Commands;
using Accounting.Application.Services.Initialization;
using Accounting.Application.Services.Setting.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Application.Services.Setting.Commands.InsertNewSetting;

public class InsertNewSettingService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor, IServiceScopeFactory serviceScopeFactory) : IInsertNewSettingService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext?.GetLoggedInUserId() ?? new Guid();
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

    public ResultDto InsertNewSetting(List<NewSettingFrm> lstReqFrm)
    {
        string strErrors = "";
        foreach (var item in lstReqFrm)
        {
            string strObjectShowTypeName = "";
            var acurrentSetting = _context.QuestionSettings.Where(x => x.ID == item.QuestionId).Select(item => new
            {
                strObjectShowTypeName = item.ObjectShowTypeName,
            }).FirstOrDefault();
            if (acurrentSetting != null)
                strObjectShowTypeName = acurrentSetting.strObjectShowTypeName.ToLower();
            else
                strObjectShowTypeName = "selectaccountinghead";
            clsSetting setting = new clsSetting()
            {
                QuestionId = item.QuestionId,
                IsActive = true,
                FromDate = _now,
            };

            switch (strObjectShowTypeName)
            {
                case "bool":
                    {
                        var qrycurrentSetting = _context.Settings.Where(x => x.QuestionId == item.QuestionId)
                            .Where(x => x.IsActive == true);
                        //    .Select(item => new clsSetting
                        //{
                        //    ID=item.ID,
                        //    QuestionId=item.QuestionId,
                        //    AnswerBool = item.AnswerBool,
                        //    FromDate=item.FromDate,
                        //    UpdateDateTime=item.UpdateDateTime,
                        //    RemoveDateTime=item.RemoveDateTime,
                        //    CreatorId=item.CreatorId,
                        //    UpdaterId=item.UpdaterId,
                        //    DeleterId=item.DeleterId,
                        //})
                        //.FirstOrDefault();
                        if (qrycurrentSetting.Count() != 0)
                        {
                            clsSetting currentSetting = qrycurrentSetting.FirstOrDefault();
                            if (currentSetting.AnswerBool != item.AnswerBool)
                            {
                                currentSetting.IsActive = false;
                                currentSetting.ToDate = _now;
                                currentSetting.UpdaterId = _userId;
                                currentSetting.UpdateDateTime = _now;

                                _context.Settings.Update(currentSetting);
                                setting.AnswerBool = item.AnswerBool;
                                setting.CreatorId = _userId;
                                setting.InsertDateTime = _now;
                                _context.Settings.Add(setting);
                            }
                        }
                        else
                        {
                            setting.AnswerBool = item.AnswerBool;
                            setting.CreatorId = _userId;
                            _context.Settings.Add(setting);
                        }
                        break;
                    }
                case "number":
                    {
                        var qrycurrentSetting =
                            _context.Settings.Where(x => x.QuestionId == item.QuestionId && x.IsActive == true);
                        //    .Select(item => new clsSetting
                        //{
                        //    ID = item.ID,
                        //    QuestionId = item.QuestionId,
                        //    FromDate = item.FromDate,
                        //    UpdateDateTime = item.UpdateDateTime,
                        //    RemoveDateTime = item.RemoveDateTime,
                        //    CreatorId = item.CreatorId,
                        //    UpdaterId = item.UpdaterId,
                        //    DeleterId = item.DeleterId,
                        //    AnswerValue = item.AnswerValue,
                        //    AnswerValueTypeId = item.AnswerValueTypeId,
                        //})
                        //.FirstOrDefault();
                        if (qrycurrentSetting.Count() != 0)
                        {
                            clsSetting currentSetting = qrycurrentSetting.FirstOrDefault();
                            if (currentSetting.AnswerValue != item.AnswerValue ||
                                currentSetting.AnswerValueTypeId != item.AnswerValueTypeId)
                            {
                                currentSetting.IsActive = false;
                                currentSetting.ToDate = _now;
                                currentSetting.UpdateDateTime = _now;
                                currentSetting.UpdaterId = _userId;
                                _context.Settings.Update(currentSetting);
                                setting.AnswerValue = item.AnswerValue;
                                setting.AnswerValueTypeId = item.AnswerValueTypeId;
                                setting.CreatorId = _userId;
                                setting.InsertDateTime = _now;

                                _context.Settings.Add(setting);
                            }
                        }
                        else
                        {
                            setting.AnswerValue = item.AnswerValue;
                            setting.AnswerValueTypeId = item.AnswerValueTypeId;
                            setting.CreatorId = _userId;
                            setting.InsertDateTime = _now;

                            _context.Settings.Add(setting);
                        }
                        break;
                    }
                case "text":
                    {
                        var qrycurrentSetting =
                            _context.Settings.Where(x => x.QuestionId == item.QuestionId && x.IsActive == true);

                        if (qrycurrentSetting.Count() != 0)
                        {
                            clsSetting currentSetting = qrycurrentSetting.FirstOrDefault();
                            if (currentSetting.AnswerValueText != item.AnswerValueText ||
                                currentSetting.AnswerValueTypeId != item.AnswerValueTypeId)
                            {
                                currentSetting.IsActive = false;
                                currentSetting.ToDate = _now;
                                currentSetting.UpdateDateTime = _now;
                                currentSetting.UpdaterId = _userId;

                                _context.Settings.Update(currentSetting);
                                setting.AnswerValueText = item.AnswerValueText;
                                setting.AnswerValueTypeId = item.AnswerValueTypeId;
                                setting.CreatorId = _userId;
                                setting.InsertDateTime = _now;

                                _context.Settings.Add(setting);
                            }
                        }
                        else
                        {
                            setting.AnswerValueText = item.AnswerValueText;
                            setting.AnswerValueTypeId = item.AnswerValueTypeId;
                            setting.CreatorId = _userId;
                            setting.InsertDateTime = _now;

                            _context.Settings.Add(setting);
                        }
                        break;
                    }
                case "select":
                    {
                        var qrycurrentSetting =
                            _context.Settings.Where(x => x.QuestionId == item.QuestionId && x.IsActive == true);
                        //    .Select(item => new clsSetting
                        //{
                        //    ID = item.ID,
                        //    QuestionId = item.QuestionId,
                        //    FromDate = item.FromDate,
                        //    UpdateDateTime = item.UpdateDateTime,
                        //    RemoveDateTime = item.RemoveDateTime,
                        //    CreatorId = item.CreatorId,
                        //    UpdaterId = item.UpdaterId,
                        //    DeleterId = item.DeleterId,
                        //    AnswerInBaseInfoId = item.AnswerInBaseInfoId,
                        //})
                        //.FirstOrDefault();
                        if (qrycurrentSetting.Count() != 0)
                        {
                            clsSetting currentSetting = qrycurrentSetting.FirstOrDefault();
                            if (currentSetting.AnswerInBaseInfoId != item.AnswerId)
                            {
                                currentSetting.IsActive = false;
                                currentSetting.ToDate = _now;
                                currentSetting.UpdateDateTime = _now;
                                currentSetting.UpdaterId = _userId;

                                _context.Settings.Update(currentSetting);
                                setting.AnswerInBaseInfoId = item.AnswerId;
                                setting.CreatorId = _userId;
                                setting.InsertDateTime = _now;

                                _context.Settings.Add(setting);
                            }
                        }
                        else
                        {
                            setting.AnswerInBaseInfoId = item.AnswerId;
                            setting.CreatorId = _userId;
                            setting.InsertDateTime = _now;

                            _context.Settings.Add(setting);
                        }
                        break;
                    }
                case "selectaccountinghead":
                    {
                        bool boolHasChild = _context.AccountingHeads.Any(x => x.ParentId == item.AccountingHeadId);
                        if (!boolHasChild)
                        {
                            var qrycurrentAccountingHeadDefaultForReciepts =
                                _context.AccountingHeadDefaultForRecieptses.Where(x => x.QuestionSettingId == item.QuestionId && x.IsActive == true);
                            if (qrycurrentAccountingHeadDefaultForReciepts.Count() != 0)
                            {
                                clsAccountingHeadDefaultForReciepts currentAccountingHeadDefaultForReciepts =
                                    qrycurrentAccountingHeadDefaultForReciepts.FirstOrDefault();
                                if (currentAccountingHeadDefaultForReciepts.AccountingHeadId != item.AccountingHeadId)
                                {
                                    currentAccountingHeadDefaultForReciepts.IsActive = false;
                                    currentAccountingHeadDefaultForReciepts.ToDate = _now;
                                    clsAccountingHeadDefaultForReciepts accountingHeadDefaultForReciepts = new clsAccountingHeadDefaultForReciepts()
                                    {
                                        AccountingHeadId = item.AccountingHeadId,
                                        QuestionSettingId = item.QuestionId,
                                        FromDate = _now,
                                        CreatorId = _userId,
                                        InsertDateTime = _now
                                    };
                                    _context.AccountingHeadDefaultForRecieptses.Add(accountingHeadDefaultForReciepts);
                                }
                            }
                            else
                            {
                                clsAccountingHeadDefaultForReciepts accountingHeadDefaultForReciepts = new clsAccountingHeadDefaultForReciepts()
                                {
                                    AccountingHeadId = item.AccountingHeadId,
                                    QuestionSettingId = item.QuestionId,
                                    FromDate = _now,
                                    CreatorId = _userId,
                                    InsertDateTime = _now
                                };
                                _context.AccountingHeadDefaultForRecieptses.Add(accountingHeadDefaultForReciepts);
                            }
                        }
                        else
                        {
                            var qryaccountingHead = _context.AccountingHeads.Where(x => x.ID == item.AccountingHeadId);
                            if (qryaccountingHead.Count() != 0)
                            {
                                clsAccountingHead accountingHead = qryaccountingHead.FirstOrDefault();
                                strErrors += " the selected " + accountingHead.Name + " not be node , ";
                            }
                            else
                            {
                                clsAccountingHead accountingHead = qryaccountingHead.FirstOrDefault();
                                strErrors += " the selected " + accountingHead.Name + " not found , ";
                            }
                        }
                        break;
                    }
                case "selectaccountingheadall":
                    {
                        var qrycurrentAccountingHeadDefaultForReciepts =
                            _context.AccountingHeadDefaultForRecieptses.Where(x => x.QuestionSettingId == item.QuestionId && x.IsActive == true);
                        if (qrycurrentAccountingHeadDefaultForReciepts.Count() != 0)
                        {
                            clsAccountingHeadDefaultForReciepts currentAccountingHeadDefaultForReciepts =
                                qrycurrentAccountingHeadDefaultForReciepts.FirstOrDefault();
                            if (currentAccountingHeadDefaultForReciepts.AccountingHeadId != item.AccountingHeadId)
                            {
                                currentAccountingHeadDefaultForReciepts.IsActive = false;
                                currentAccountingHeadDefaultForReciepts.ToDate = _now;
                                clsAccountingHeadDefaultForReciepts accountingHeadDefaultForReciepts = new clsAccountingHeadDefaultForReciepts()
                                {
                                    AccountingHeadId = item.AccountingHeadId,
                                    QuestionSettingId = item.QuestionId,
                                    FromDate = _now,
                                    CreatorId = _userId,
                                    InsertDateTime = _now
                                };
                                _context.AccountingHeadDefaultForRecieptses.Add(accountingHeadDefaultForReciepts);
                            }
                        }
                        else
                        {
                            clsAccountingHeadDefaultForReciepts accountingHeadDefaultForReciepts = new clsAccountingHeadDefaultForReciepts()
                            {
                                AccountingHeadId = item.AccountingHeadId,
                                QuestionSettingId = item.QuestionId,
                                FromDate = _now,
                                CreatorId = _userId,
                                InsertDateTime = _now
                            };
                            _context.AccountingHeadDefaultForRecieptses.Add(accountingHeadDefaultForReciepts);
                        }
                        break;
                    }
                default:
                    break;
            }
        }

        _context.SaveChanges();

        //_serviceProvider.Initialize();
        ConstantKeysInitializer constantKeysInitializer = new ConstantKeysInitializer(_serviceScopeFactory);
        constantKeysInitializer.Initialize();

        string strMessage = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
        if (strErrors == "")
        {
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage + "there is Errors: " + strErrors,
            };
        }

    }
}