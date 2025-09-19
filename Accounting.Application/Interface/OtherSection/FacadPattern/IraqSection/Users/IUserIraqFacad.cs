using Accounting.Application.Interface.UserSection.User.Commands.LoginUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;

public interface IUserIraqFacad
{
    ILoginUserIraqService loginUserIraqService { get; }
}
