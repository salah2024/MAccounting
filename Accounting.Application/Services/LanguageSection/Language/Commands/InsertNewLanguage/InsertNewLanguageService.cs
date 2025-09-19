using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Commands.InsertNewLanguage;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BaseInfo;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.LanguageSection.Language.Commands.InsertNewLanguage;

public class InsertNewLanguageService : IInsertNewLanguageService
{
    private readonly IDataBaseContext _context;

    public InsertNewLanguageService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultLanguageDto> InsertNewLanguage(RequestLanguageDto request)
    {
        clsBaseInfo baseInfo = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "language").OrderByDescending(x => x.Order).FirstOrDefault();

        int order = baseInfo != null ? baseInfo.Order + 1 : 1;
        clsBaseInfo Language = new clsBaseInfo
        {
            Name = request.Name,
            Description = request.Description,
            Order = order,
        };
        _context.BaseInfos.Add(Language);
        _context.SaveChanges();
        Guid LanguageId = Language.ID;
        return new ResultDto<ResultLanguageDto>
        {
            IsSuccess = true,
            Message = "ثبت بدرستی صورت گرفت",
            Data = new ResultLanguageDto
            {
                LanguageId = LanguageId,
            }
        };
    }
}