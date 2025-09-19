using Accounting.Application.Services.UserSection.User.Commands.RefreshToken;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.RefreshToken;

public interface IRefreshTokenService
{
    ResultDto<ResultRefreshTokenDto> RefreshToken(RequestRefreshTokenDto request);
}