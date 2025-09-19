using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForCombo;

public class GetAllLanguageKeyValueForComboService : IGetAllLanguageKeyValueForComboService
{
    private IDataBaseContext _context;

    public GetAllLanguageKeyValueForComboService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageKeyValueForComboDto>> GetAllLanguageKeyValueForCombo()
    {
        try
        {
            var result = _context.LanguageKeyValues.Select(x =>
                new ResultGetAllLanguageKeyValueForComboDto()
                {
                    Name = x.Name,
                    Description = x.Description
                }).ToList();
            return new ResultDto<List<ResultGetAllLanguageKeyValueForComboDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result
            };
        }
        catch (Exception e)
        {
            return new ResultDto<List<ResultGetAllLanguageKeyValueForComboDto>>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new List<ResultGetAllLanguageKeyValueForComboDto>()
            };
        }
    }
}