using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Language.Queries.StoreGetAllLanguages;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.Language.Queries.StoreGetAllLanguages;

public class StoreGetAllLanguagesService : IStoreGetAllLanguagesService
{
    private IDataBaseContext _context;
    public StoreGetAllLanguagesService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguagesForStoreDto>> StoreGetAllLanguages()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "language").OrderBy(x => x.Order)
            .Select(x => new ResultGetAllLanguagesForStoreDto()
            {
                Name = x.Name,
            }).ToList();

        return new ResultDto<List<ResultGetAllLanguagesForStoreDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}