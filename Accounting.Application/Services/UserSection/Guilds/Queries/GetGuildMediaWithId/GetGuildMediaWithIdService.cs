using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetGuildMediaWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetGuildMediaWithId;

public class GetGuildMediaWithIdService : IGetGuildMediaWithIdService
{
    private readonly IDataBaseContext _context;
    public GetGuildMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGuildMediaWithIdDto> GetGuildMediaWithId(RequestGuildMediaWithIdDto Request)
    {
        clsGuildMedia GuildMedia = _context.GuildMedias.Include(x => x.Media).Where(x => x.ID == Request.GuildMediaId).FirstOrDefault();
        if (GuildMedia == null)
        {
            return new ResultDto<ResultGuildMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound, //"the data not found",
                Data = null
            };
        }
        string FilePath = GuildMedia.Media.FilePath + "/" + GuildMedia.Media.FileName;

        return new ResultDto<ResultGuildMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultGuildMediaWithIdDto
            {
                ContentType = GuildMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}