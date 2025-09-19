using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;
using Accounting.Application.Interface.UserSection.User.Commands.LoginUser;
using Accounting.Application.Services.UserSection.User.Commands.LoginUser;
using Accounting.Common.Dto.Settings;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.OtherSection.FacadPattern.IraqSection.Users;

public class UserIraqFacad(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService, IApplicationUserManager userManager,
    IOptionsSnapshot<SiteSettings> siteOptions, IApplicationSignInManager signInManager) : IUserIraqFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IApplicationUserManager _userManager = userManager;
    private readonly IOptionsSnapshot<SiteSettings> _siteOptions = siteOptions;
    private readonly IApplicationSignInManager _signInManager = signInManager;

    private ILoginUserIraqService _loginUserIraqService;
    public ILoginUserIraqService loginUserIraqService
    {
        get
        {
            return _loginUserIraqService ?? new LoginUserIraqService(_signInManager, _userManager, _siteOptions, _context);
        }
    }
}
