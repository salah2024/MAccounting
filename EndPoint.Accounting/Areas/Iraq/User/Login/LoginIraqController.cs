using Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;
using Accounting.Application.Services.IraqSection.UserSection.LoginUser;
using Accounting.Application.Services.UserSection.User.Commands.LoginUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Iraq.User.Login
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginIraqController(IUserIraqFacad userIraqFacad) : ControllerBase
    {
        private readonly IUserIraqFacad _userIraqFacad = userIraqFacad;
        [HttpPost]
        [Route("LoginUserIraq")]
        [AllowAnonymous]
        public async Task<ResultDto<ResultLoginUserIraqDto>> LoginUserIraq([FromBody] UserLoginIraqFrm userLoginIraqFrm)
        {
            var result = await _userIraqFacad.loginUserIraqService.CheckUserLoginIraq(userLoginIraqFrm);
            return result;
        }
    }
}
