using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;


namespace Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;

public class GetAllTaskTranslateService: IGetAllTaskTranslateService
{
    private IDataBaseContext _context;

    public GetAllTaskTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllTaskTranslateDto>> GetAllTaskTranslates(RequestGetAllTaskTranslateDto reqFrm)
    {
        List<ResultGetAllTaskTranslateDto> lstGetAllTaskTranslate = _context.GuildsTranslates
            .Where(g => g.GuildId == reqFrm.TaskId)
            .Select(item => new ResultGetAllTaskTranslateDto()
            {
                Id = item.ID,
                Description = item.Description,
                Name = item.Name,
                LanguageName = item.Language.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllTaskTranslateDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstGetAllTaskTranslate,
            ListCount = lstGetAllTaskTranslate.Count
        };
    }
}