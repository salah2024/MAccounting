using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentDetailsSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentDetailsSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;

public class GetDocumentDetailsCurrencyTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetDocumentDetailsCurrencyTypeService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : null;

    public async Task<ResultDto<List<ResultGetDocumentDetailsCurrencyTypeDto>>> GetDocumentDetailsCurrencyType()
    {
        Guid? gCurrencyTypeId = null;
        QuestionSettingCurrentCurrencyForGetDocumentDetailsDto? QuestionSetting = await _context.QuestionSettings
            .Where(x => x.Abbreviation.ToUpper() == "CCCS")
            .Select(QS => new QuestionSettingCurrentCurrencyForGetDocumentDetailsDto
            {
                CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
            }).FirstOrDefaultAsync();
        List<ResultGetDocumentDetailsCurrencyTypeDto> BaseInfo = new List<ResultGetDocumentDetailsCurrencyTypeDto>();
        if (QuestionSetting.CurrencyTypeId != null)
        {
            gCurrencyTypeId = QuestionSetting.CurrencyTypeId;
            BaseInfo = await _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetDocumentDetailsCurrencyTypeDto()
            {
                Id = x.ID,
                Name = x.Name,
                ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : x.Name,
                Selected = x.ID == gCurrencyTypeId,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToListAsync();
        }
        else
        {
            BaseInfo = await _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetDocumentDetailsCurrencyTypeDto()
            {
                Id = x.ID,
                Name = x.Name,
                ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : x.Name,
                Selected = false,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToListAsync();
        }

        return new ResultDto<List<ResultGetDocumentDetailsCurrencyTypeDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}