using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Application.Services.Initialization;

public class ConstantKeysInitializer(IServiceScopeFactory scopeFactory)
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    public void Initialize()
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IDataBaseContext>();

        var now = DateTime.Now;

        var iran = dbContext.ProvinceCities.SingleOrDefault(x => x.Name == "Iran");
        if (iran != null)
        {
            ConstantKeys.IranId = iran.ID;
        }

        // Visitor role id

        var roles = dbContext.Roles.AsNoTracking().Where(r => r.NormalizedName != null).ToList();
        if (!roles.Any())
        {
            throw new Exception("هیچ نقشی در پایگاه داده یافت نشد. لطفاً اطلاعات اولیه را مقداردهی کنید.");
        }
        var rolesDict = roles.ToDictionary(r => r.NormalizedName, r => r.Id);

        rolesDict.TryGetValue("VISITOR", out ConstantKeys.VisitorRoleId);
        rolesDict.TryGetValue("DISTRIBUTOR", out ConstantKeys.DistributorRoleId);
        rolesDict.TryGetValue("DRIVER", out ConstantKeys.DriverRoleId);
        rolesDict.TryGetValue("CUSTOMER", out ConstantKeys.CustomerRoleId);

        // English language id
        var languageDict = dbContext.BaseInfos
                    .Where(x => x.BaseInfoType.Name == "Language")
                    .AsNoTracking()
                    .ToDictionary(x => x.Name, x => x.ID);
        languageDict.TryGetValue("en-US", out ConstantKeys.EnglishLanguageId);
        languageDict.TryGetValue("fa-IR", out ConstantKeys.PersianLanguageId);


        var valueType = dbContext.BaseInfoTypes
                   .Include(x => x.BaseInfos)
                   .AsNoTracking()
                   .SingleOrDefault(x => x.Name == "ValueType");
        if (valueType != null)
        {
            ConstantKeys.BaseInfoCurrentSystemCurrencyId = valueType.BaseInfos.SingleOrDefault(x => x.Name == "Currency")?.ID ?? new Guid();
            ConstantKeys.BaseInfoPercentId = valueType.BaseInfos.SingleOrDefault(x => x.Name == "%")?.ID ?? new Guid();
        }


        var currencySetting = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation == "CCCS");
        ConstantKeys.CurrentSystemCurrency = currencySetting?.AnswerInBaseInfoId ??
                                             dbContext.BaseInfos.FirstOrDefault(x => x.BaseInfoType.Name == "CurrencyType")?.ID ?? new Guid();


        clsSetting? SettingCTATType = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper());
        if (SettingCTATType != null)
        {
            clsBaseInfo? SettingCTATTypeAnswer = SettingCTATType.Answer;
            if (SettingCTATTypeAnswer != null)
                ConstantKeys.SystemTollAndTaxTypeName = SettingCTATTypeAnswer.Name;
        }

        clsSetting? SettingEToll = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper());
        if (SettingEToll != null)
            ConstantKeys.SystemToll = SettingEToll.AnswerValue;

        clsSetting? SettingETax = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper());
        if (SettingETax != null)
        {
            ConstantKeys.SystemTax = SettingETax.AnswerValue;
        }

        ConstantKeys.CurrentSystemCurrencyHasDecimal = dbContext.Settings
                                                           .Where(x => x.ToDate == null)
                                                           .Single(x => x.QuestionSetting.Abbreviation == "CCHD").AnswerBool
                                                       ?? throw new Exception("Current currency has decimal doesn't have a data in database!");

        var currentSystemCurrencyDecimalCount = dbContext.Settings
            .Where(x => x.ToDate == null)
            .Where(x => x.QuestionSetting.Abbreviation == "CCDC")
            .Select(x => x.AnswerValue)
            .SingleOrDefault();
        if (currentSystemCurrencyDecimalCount != null)
        {
            ConstantKeys.CurrentSystemCurrencyDecimalCount = Convert.ToByte(currentSystemCurrencyDecimalCount.Value);//.ToString(CultureInfo.InvariantCulture));
        }

        // Current financial year
        ConstantKeys.CurrentFinancialYear = dbContext.FinancialYears
            .SingleOrDefault(x => x.IsOpen && x.ToDate >= now);

        ConstantKeys.DefaultSystemCalendarName = dbContext.Settings
            .Single(x => x.QuestionSetting.Abbreviation == "DSCN")
            .AnswerValueText;

        ConstantKeys.DefaultSystemStartDayOfWeek = dbContext.Settings
            .Single(x => x.QuestionSetting.Abbreviation == "DSSDOW")
            .AnswerValueText;
    }
}
