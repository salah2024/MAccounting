using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.CheckNationalCodeUser
{
    public interface ICheckNationalCodeUserService
    {
        ResultDto CheckNationalCodeUser(UserCheckNationalCodeFrm frmInputNationalCode);
    }
}
