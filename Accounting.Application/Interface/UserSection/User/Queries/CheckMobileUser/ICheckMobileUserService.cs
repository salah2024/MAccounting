using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.CheckMobileUser;

public interface ICheckMobileUserService
{
    ResultDto CheckMobileUser(UserCheckMobileFrm frmInputMobile);
}