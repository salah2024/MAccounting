using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllLanguageFotStorehouseTranslate;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetAllLanguageFotStorehouseTranslate;



public class GetAllLanguageFotStorehouseTranslateService: IGetAllLanguageFotStorehouseTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageFotStorehouseTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageFotStorehouseTranslateDto>> GetAllLanguagesForGuildsTranslate()
    {
        List<ResultGetAllLanguageFotStorehouseTranslateDto> lstAllLanguageFotStorehouse = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageFotStorehouseTranslateDto()
            {
                LanguageName = p.Name,
                LanguageId = p.ID,
            }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageFotStorehouseTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstAllLanguageFotStorehouse
        };
    }
}