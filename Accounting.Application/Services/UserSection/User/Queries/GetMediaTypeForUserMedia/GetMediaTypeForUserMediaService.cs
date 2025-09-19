using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetMediaTypeForUserMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Queries.GetMediaTypeForUserMedia;

public class GetMediaTypeForUserMediaService: IGetMediaTypeForUserMediaService
{
    private IDataBaseContext _context;

    public GetMediaTypeForUserMediaService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultMediaTypeForUserMediaDto>> GetMediaTypeForUserMedia()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "mediatype").Select(x => new ResultMediaTypeForUserMediaDto()
        {
            Id = x.ID,
            Name = x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultMediaTypeForUserMediaDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}