using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetMediaTypeForGuildMedia;
using Accounting.Application.Services.UserSection.Guild.Queries.GetMediaTypeForGuildMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetMediaTypeForGuildMedia;

public class GetMediaTypeForGuildMediaService: IGetMediaTypeForGuildMediaService
{
    private IDataBaseContext _context;

    public GetMediaTypeForGuildMediaService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultMediaTypeForGuildMediaDto>> GetMediaTypeForGuildMedia()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "mediatype").Select(x => new ResultMediaTypeForGuildMediaDto()
        {
            Id = x.ID,
            Name = x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultMediaTypeForGuildMediaDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
           
    }
}