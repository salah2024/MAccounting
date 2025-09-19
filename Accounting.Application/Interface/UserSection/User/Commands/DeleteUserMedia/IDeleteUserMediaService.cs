using Accounting.Application.Services.UserSection.User.Commands.DeleteUserMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.DeleteUserMedia;

public interface IDeleteUserMediaService
{
    ResultDto DeleteUserMedia(RequestDeleteUserInfoMediaDto request);
}