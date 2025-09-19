using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithId;



public class GetLanguageAndLanguageKeyValueEqualWithIdService : IGetLanguageAndLanguageKeyValueEqualWithIdService
{
    private IDataBaseContext _context;

    public GetLanguageAndLanguageKeyValueEqualWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetLanguageAndLanguageKeyValueEqualWithIdDto> GetLanguageAndLanguageKeyValueEqualWithId(RequestGetLanguageAndLanguageKeyValueEqualWithIdDto request)
    {
        try
        {
            var result =
                _context.Language_LanguageKeyValues.Where(l => l.ID == request.Language_LanguageKeyValueId).Select(x=>new ResultGetLanguageAndLanguageKeyValueEqualWithIdDto()
                {
                    LanguageKeyValueId = x.LanguageKeyValueId,
                    LanguageId = x.LanguageId,
                    Equal = x.Equal
                }).FirstOrDefault();
            return new ResultDto<ResultGetLanguageAndLanguageKeyValueEqualWithIdDto>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result
            };
        }
        catch (Exception e)
        {
            return new ResultDto<ResultGetLanguageAndLanguageKeyValueEqualWithIdDto>()
            {
                IsSuccess = false,
                Message = "Error In system",
                Data = new ResultGetLanguageAndLanguageKeyValueEqualWithIdDto()
            };
        }
    }
}