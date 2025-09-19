using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildMedia;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Guild.Queries.GetAllGuildMedia;

public class GetAllGuildMediaService : IGetAllGuildMediaService
{
    private readonly IDataBaseContext _context;

    public GetAllGuildMediaService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllGuildMediaDto>> GetAllGuildMedia(RequestGetAllGuildMediaDto request)
    {
        List<ResultGetAllGuildMediaDto> result = _context.GuildMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.GuildId == request.GuildId).Select(
                x => new ResultGetAllGuildMediaDto()
                {
                    GuildMediaId = x.ID,
                    GuildId = request.GuildId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.ContentType,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToList();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllGuildMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}