using Accounting.Application.Services.UserSection.User.Commands.RegisterUserByAdminNationalCode;
using Accounting.Application.Services.UserSection.User.Forms.RegisterUserByAdminNationalCode;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.UserSection.User.Commands.RegisterUserByAdminNationalCode
{
    public interface IRegisterUserByAdminNationalCodeService
    {
        ResultDto<ResultRegisterUserByAdminNationalCodeDto> RegisterUserByAdminNationalCode(RegisterUserByAdminNationalCodeFrm request);
    }
}
