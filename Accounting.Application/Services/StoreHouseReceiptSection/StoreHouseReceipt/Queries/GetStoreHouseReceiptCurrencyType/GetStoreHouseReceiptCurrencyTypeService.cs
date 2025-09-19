using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;
public class GetStoreHouseReceiptCurrencyTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetStoreHouseReceiptCurrencyTypeService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public ResultDto<List<ResultGetStorehouseReceiptCurrencyTypeDto>> GetStoreHouseReceiptCurrencyType()
    {
        Guid? gCurrencyTypeId = null;
        var QuestionSetting = _context.QuestionSettings
            .Where(x => x.Abbreviation.ToUpper() == "CCCS")
            .Select(QS => new QuestionSettingCurrentCurrencyForInsertStoreHouseReceiptDto
            {
                CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
            }).FirstOrDefault();
        List<ResultGetStorehouseReceiptCurrencyTypeDto> BaseInfo = new List<ResultGetStorehouseReceiptCurrencyTypeDto>();
        if (QuestionSetting.CurrencyTypeId != null)
        {
            gCurrencyTypeId = QuestionSetting.CurrencyTypeId;
            BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetStorehouseReceiptCurrencyTypeDto()
            {
                Id = x.ID,
                Name = x.Name,
                ShowName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                       x.BaseInfoTranslates.First(x => x.LanguageId == LanguageId).Name : x.Name,
                Selected = x.ID == gCurrencyTypeId,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToList();
        }
        else
        {
            BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetStorehouseReceiptCurrencyTypeDto()
            {
                Id = x.ID,
                Name = x.Name,
                ShowName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                       x.BaseInfoTranslates.First(x => x.LanguageId == LanguageId).Name : x.Name,
                Selected = false,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToList();
        }

        return new ResultDto<List<ResultGetStorehouseReceiptCurrencyTypeDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}