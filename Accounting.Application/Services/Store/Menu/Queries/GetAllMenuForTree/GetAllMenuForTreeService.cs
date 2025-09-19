using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllMenuForTree;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.Store.Menu.Queries.GetAllMenuForTree;

public class GetAllMenuForTreeService : IGetAllMenuForTreeService
{
    private readonly IDataBaseContext _context;
    public GetAllMenuForTreeService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllMenuForTreeDto>> GetAllMenuForTree(ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        List<ResultGetAllMenuForTreeDto> Menu = _context.Menus.OrderBy(x => x.Order)
            .Select(p => new ResultGetAllMenuForTreeDto()
            {
                Id = p.ID,
                Name = p.MenuTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                    p.MenuTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name : p.MenuName,
                ParentId = p.ParentId
            }).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllMenuForTreeDto>>()
        {
            Data = Menu,
            IsSuccess = true,
            Message = strMessage,
            ListCount = Menu.Count
        };
    }
}
public class ResultGetAllMenuForTreeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
}