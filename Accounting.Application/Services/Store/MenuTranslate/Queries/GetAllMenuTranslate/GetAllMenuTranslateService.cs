using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetAllMenuTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetAllMenuTranslate;

public class GetAllMenuTranslateService : IGetAllMenuTranslateService
{
    private IDataBaseContext _context;

    public GetAllMenuTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllMenuTranslateDto>> GetAllMenuTranslate(RequestGetAllMenuTranslateDto Request)
    {
        List<ResultGetAllMenuTranslateDto> lstPMT =
            _context.MenuTranslates.Where(x => x.MenuId == Request.MenuId)
                .Select(PMT => new ResultGetAllMenuTranslateDto
                {
                    Id = PMT.ID,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllMenuTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}