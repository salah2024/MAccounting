using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.LanguageManager;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;

public class InsertNewLanguageKeyValueService : IInsertNewLanguageKeyValueService
{
    private readonly IDataBaseContext _context;
    public InsertNewLanguageKeyValueService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultLanguageKeyValueDto> InsertNewLanguageKeyValue(RequestLanguageKeyValueDto request)
    {
        bool CheckIsExistName = _context.LanguageKeyValues.Any(a => a.Name == request.Name);
        if (!CheckIsExistName)
        {
            clsLanguageKeyValue LanguageKeyValue = new clsLanguageKeyValue()
            {
                Name = request.Name,
                Description = request.Description,
            };
            _context.LanguageKeyValues.Add(LanguageKeyValue);
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            Guid LanguageKeyId = LanguageKeyValue.ID;
            return new ResultDto<ResultLanguageKeyValueDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultLanguageKeyValueDto
                {
                    LanguageKeyId = LanguageKeyId,
                }
            };
        }
        else
        {
            string strMessage1 = "The item entered is duplicate";
            return new ResultDto<ResultLanguageKeyValueDto>()
            {
                IsSuccess = false,
                Message = strMessage1,
                Data = new ResultLanguageKeyValueDto()
            };
        }
    }
}