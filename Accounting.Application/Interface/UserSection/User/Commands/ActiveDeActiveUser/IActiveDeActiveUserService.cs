using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.ActiveDeActiveUser;

public interface IActiveDeActiveUserService
{
    ResultDto ActiveDeActiveUser(ActiveDeActiveUserFrm request);
}