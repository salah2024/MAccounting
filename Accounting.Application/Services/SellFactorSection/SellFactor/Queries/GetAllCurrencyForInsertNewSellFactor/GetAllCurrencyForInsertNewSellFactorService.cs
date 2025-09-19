using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;

public class GetAllCurrencyForInsertNewSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllCurrencyForInsertNewSellFactorService
{
    private IDataBaseContext _context = context;
    private Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();
    public ResultDto<List<ResultGetAllCurrencyForInsertNewSellFactorDto>> GetAllCurrencyForInsertNewSellFactor()
    {
        Guid? gCurrencyTypeId = null;
        var QuestionSetting = _context.QuestionSettings
            .Where(x => x.Question == "Choose the current currency of the system")
            .Select(QS => new QuestionSettingCurrentCurrencyForInsertStoreHouseReceiptDto
            {
                CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
            }).FirstOrDefault();
        List<ResultGetAllCurrencyForInsertNewSellFactorDto> BaseInfo = new List<ResultGetAllCurrencyForInsertNewSellFactorDto>();
        if (QuestionSetting.CurrencyTypeId != null)
        {
            gCurrencyTypeId = QuestionSetting.CurrencyTypeId;
            BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetAllCurrencyForInsertNewSellFactorDto()
            {
                Id = x.ID,
                Name = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? x.Name :
                    x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                Selected = x.ID == gCurrencyTypeId,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToList();
        }
        else
        {
            BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetAllCurrencyForInsertNewSellFactorDto()
            {
                Id = x.ID,
                Name = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? x.Name :
                    x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                Selected = false,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToList();
        }

        return new ResultDto<List<ResultGetAllCurrencyForInsertNewSellFactorDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly,// "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}