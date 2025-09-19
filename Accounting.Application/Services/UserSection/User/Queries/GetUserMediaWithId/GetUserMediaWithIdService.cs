using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserMediaWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Media;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserMediaWithId;

public class GetUserMediaWithIdService: IGetUserMediaWithIdService
{
    private readonly IDataBaseContext _context;

    public GetUserMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultUserMediaWithIdDto> GetUserMediaWithId(RequestUserMediaWithIdDto Request)
    {
        clsUserInfoMedia UserMedia = _context.UserInfoMedias.Include(x => x.Media).Where(x => x.ID == Request.UserMediaId).FirstOrDefault();
        string FilePath = UserMedia.Media.FilePath + "/" + UserMedia.Media.FileName;

        return new ResultDto<ResultUserMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultUserMediaWithIdDto
            {
                ContentType = UserMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}