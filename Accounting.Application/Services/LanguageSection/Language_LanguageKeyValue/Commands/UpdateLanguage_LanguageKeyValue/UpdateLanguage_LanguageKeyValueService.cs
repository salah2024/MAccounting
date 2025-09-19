using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Commands.UpdateLanguage_LanguageKeyValue;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Commands.UpdateLanguage_LanguageKeyValue;



public class UpdateLanguage_LanguageKeyValueService : IUpdateLanguage_LanguageKeyValueService
{
    private readonly IDataBaseContext _context;

    public UpdateLanguage_LanguageKeyValueService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateLanguage_LanguageKeyValue(RequestUpdateLanguage_LanguageKeyValueServiceDto request)
    {
        try
        {
            var result = _context.Language_LanguageKeyValues.FirstOrDefault(l=>l.ID==request.Language_LanguageKeyValueId);
            if (result != null)
            {
                result.Equal = request.Equal;
                result.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "عملیات با موفقیت انجام شد"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "زبان مورد نظر در سیستم یافت نشد"
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "خطای ناشناخته ! مجددا تلاش نمایید"
            };
        }
    }
}