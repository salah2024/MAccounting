using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllLanguageForTaskTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetAllLanguageForTaskTranslate;

public class GetAllLanguageForTaskTranslateService: IGetAllLanguageForTaskTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageForTaskTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForTaskTranslateDro>> GetAllLanguageForTaskTranslate()
    {
        List<ResultGetAllLanguageForTaskTranslateDro> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForTaskTranslateDro()
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForTaskTranslateDro>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}