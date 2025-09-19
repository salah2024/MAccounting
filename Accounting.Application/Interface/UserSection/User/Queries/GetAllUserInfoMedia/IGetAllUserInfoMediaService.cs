using Accounting.Application.Services.UserSection.User.Queries.GetAllUserMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetAllUserInfoMedia;

public interface IGetAllUserInfoMediaService
{
    ResultDto<List<ResultGetAllUserInfoMediaDto>> GetAllUserInfoMedia(RequestGetAllUserInfoMediaDto request);
}