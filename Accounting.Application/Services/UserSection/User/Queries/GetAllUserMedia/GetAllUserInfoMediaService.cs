using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserInfoMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUserMedia;

public class GetAllUserInfoMediaService: IGetAllUserInfoMediaService
{
    private readonly IDataBaseContext _context;

    public GetAllUserInfoMediaService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllUserInfoMediaDto>> GetAllUserInfoMedia(RequestGetAllUserInfoMediaDto request)
    {
        List<ResultGetAllUserInfoMediaDto> result = _context.UserInfoMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.UserInfoId == request.UserInfoId).Select(
                x => new ResultGetAllUserInfoMediaDto()
                {
                    UserInfoId = request.UserInfoId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.MediaType.Name,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllUserInfoMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}