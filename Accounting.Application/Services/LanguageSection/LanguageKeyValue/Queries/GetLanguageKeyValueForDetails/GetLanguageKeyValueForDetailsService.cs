using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueForDetails;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForDetails;

public class GetLanguageKeyValueForDetailsService: IGetLanguageKeyValueForDetailsService
{
    private readonly IDataBaseContext _context;
    public GetLanguageKeyValueForDetailsService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultLanguageKeyValueForDetailsDto> GetLanguageKeyValueForDetails(RequestLanguageKeyValueForDetailsDto request)
    {
        try
        {
            ResultLanguageKeyValueForDetailsDto LanguageKeyValue =
                _context.LanguageKeyValues.Where(x=>x.ID == request.LanguageKeyValueId)
                    .Select(p => new ResultLanguageKeyValueForDetailsDto
                    {
                        LanguageKeyValueName = p.Name,
                        LanguageKeyValueDescription = p.Description
                    }).FirstOrDefault();
            return new ResultDto<ResultLanguageKeyValueForDetailsDto>
            {
                Data = LanguageKeyValue,
                IsSuccess = true,
                Message = "آیتم بدرستی گرفته شد",
            };

        }
        catch (Exception)
        {
            return new ResultDto<ResultLanguageKeyValueForDetailsDto>
            {
                Data = new ResultLanguageKeyValueForDetailsDto(),
                IsSuccess = false,
                Message = "مشکل در دریافت آیتم",
            };
        }
    }

}