using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Language.Queries.StoreGetTranslateKeyWithLanguageName;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.Language.Queries.StoreGetTranslateKeyWithLanguageName;

public class StoreGetTranslateKeyWithLanguageNameService : IStoreGetTranslateKeyWithLanguageNameService
{
    private IDataBaseContext _context;

    public StoreGetTranslateKeyWithLanguageNameService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetTranslateKeyWithLanguageNameDto>> StoreGetTranslateKeyWithLanguageName(RequestGetTranslateKeyWithLanguageNameDto Request)
    {
        List<ResultGetTranslateKeyWithLanguageNameDto> lstTranlates = new List<ResultGetTranslateKeyWithLanguageNameDto>();
        var QryTranlates = _context.Language_LanguageKeyValues
            .Where(x => x.language.Name.ToLower() == Request.ToLang.ToLower()
                        && Request.lstKeys.Contains(x.languageKeyValue.Name))
            .Select(item => new ResultGetTranslateKeyWithLanguageNameDto
            {
                LanguageKeyName = item.languageKeyValue.Name,
                Equal = item.Equal
            }).AsQueryable();
        if (lstTranlates.Count != 0)
        {
            lstTranlates = QryTranlates.ToList();
        }
        return new ResultDto<List<ResultGetTranslateKeyWithLanguageNameDto>>
        {
            IsSuccess = true,
            Data = lstTranlates,
            Message = "",
            ListCount = lstTranlates.Count
        };
    }
}