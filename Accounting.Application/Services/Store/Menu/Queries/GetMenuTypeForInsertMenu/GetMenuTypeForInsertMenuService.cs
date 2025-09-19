using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetMenuTypeForInsertMenu;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.Menu.Queries.GetMenuTypeForInsertMenu;

public class GetMenuTypeForInsertMenuService: IGetMenuTypeForInsertMenuService
{
    private IDataBaseContext _context;
    public GetMenuTypeForInsertMenuService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultMenuTypeForMenuDto>> GetMenuTypeForInsertMenu(ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "menuusetype").Select(x => new ResultMenuTypeForMenuDto()
        {
            Id = x.ID,
            Name = x.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                x.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name : x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultMenuTypeForMenuDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };

    }
}
public class ResultMenuTypeForMenuDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Order { get; set; }
}