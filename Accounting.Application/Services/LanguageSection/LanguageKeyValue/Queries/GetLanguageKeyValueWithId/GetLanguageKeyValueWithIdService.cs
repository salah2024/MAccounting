using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;

public class GetLanguageKeyValueWithIdService: IGetLanguageKeyValueWithIdService
{
    private readonly IDataBaseContext _context;
    public GetLanguageKeyValueWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultLanguageKeyValueWithIdDto> GetLanguageKeyValueWithId(RequestLanguageKeyValueWithIdDto request)
    {
        try
        {
            ResultLanguageKeyValueWithIdDto LanguageKeyValue =
                _context.LanguageKeyValues.Where(x=>x.ID==request.LanguageKeyValueId)
                    .Select(p => new ResultLanguageKeyValueWithIdDto
                    {
                        LanguageKeyValueName = p.Name,
                        LanguageKeyValueDescription = p.Description
                    }).FirstOrDefault();
            return new ResultDto<ResultLanguageKeyValueWithIdDto>
            {
                Data = LanguageKeyValue,
                IsSuccess = true,
                Message = "آیتم بدرستی گرفته شد",
            };

        }
        catch (Exception e)
        {
            return new ResultDto<ResultLanguageKeyValueWithIdDto>
            {
                Data = new ResultLanguageKeyValueWithIdDto(),
                IsSuccess = false,
                Message = "مشکل در دریافت آیتم",
            };
        }
    }


}