using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.Document.Queries.GetDocumentCurrencyType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.Document.Queries.GetDocumentCurrencyType;



public class GetDocumentCurrencyTypeService : IGetDocumentCurrencyTypeService
{
    private IDataBaseContext _context;

    public GetDocumentCurrencyTypeService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetDocumentCurrencyTypeDto>> GetDocumentCurrencyType(ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        Guid? gCurrencyTypeId = null;
        var QuestionSetting = _context.QuestionSettings
            .Where(x => x.Abbreviation.ToUpper() == "CCCS")
            .Select(QS => new QuestionSettingCurrentCurrencyForGetDocumentDto
            {
                CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
            }).FirstOrDefault();
        List<ResultGetDocumentCurrencyTypeDto> BaseInfo = new List<ResultGetDocumentCurrencyTypeDto>();
        if (QuestionSetting.CurrencyTypeId != null)
        {
            gCurrencyTypeId = QuestionSetting.CurrencyTypeId;
            BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetDocumentCurrencyTypeDto()
            {
                Id = x.ID,
                Name = x.Name,
                ShowName= x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                Selected = x.ID == gCurrencyTypeId,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToList();
        }
        else
        {
            BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencytype").Select(x => new ResultGetDocumentCurrencyTypeDto()
            {
                Id = x.ID,
                Name = x.Name,
                ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                Selected = false,
                Order = x.Order,
            }).OrderBy(x => x.Order).ToList();
        }

        return new ResultDto<List<ResultGetDocumentCurrencyTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}