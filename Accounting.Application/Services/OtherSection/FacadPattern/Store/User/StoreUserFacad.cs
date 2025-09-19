using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.User;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.User.RegisterUser.Commands;
using Accounting.Application.Services.Store.User.LoginUser.Commands;
using Accounting.Application.Services.Store.User.RegisterUser.Commands;
using AutoMapper;
using Accounting.Common.Dto.Settings;
using Microsoft.Extensions.Options;
using Accounting.Application.Interface.Store.User.Queries.GetUserAddressWithUserId;
using Accounting.Application.Services.Store.User.Queries.GetUserAddressWithUserId;
using Accounting.Application.Interface.Store.User.Queries.StoreGetAllCountryProvinceCityAreaRoute;
using Accounting.Application.Services.Store.User.Queries.StoreGetAllCountryProvinceCityAreaRoute;
using Accounting.Application.Interface.Store.User.Commands.StoreInsertUserAddress;
using Accounting.Application.Services.Store.User.Commands.StoreInsertUserAddress;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.User;

public class StoreUserFacad: IStoreUserFacad
{
    private readonly IApplicationUserManager _userManager;
    private readonly IOptionsSnapshot<SiteSettings> _siteOptions;
    private readonly IApplicationSignInManager _signInManager;
    private readonly IDataBaseContext _context;
    private readonly IMapper _mapper;

    public StoreUserFacad(IApplicationUserManager userManager, IDataBaseContext context, IMapper mapper, IApplicationSignInManager signInManager, IOptionsSnapshot<SiteSettings> siteOptions)
    {
        _userManager = userManager;
        _context = context;
        _mapper = mapper;
        _signInManager = signInManager;
        _siteOptions = siteOptions;
            
    }

    private IRegisterUserServices _registerUserServices;

    public IRegisterUserServices RegisterUserServices
    {
        get
        {
            return _registerUserServices = _registerUserServices ?? new RegisterUserServices(_userManager, _mapper,_context);
        }
    }

    private LoginUserStoreService _loginUserStoreService;

    public LoginUserStoreService LoginUserStoreService
    {
        get
        {
            return _loginUserStoreService = _loginUserStoreService ??
                                            new LoginUserStoreService(_signInManager, _userManager, _siteOptions,
                                                _context);
        }

    }

    private IGetUserAddressWithUserIdService _getUserAddressWithUserIdService;
    public IGetUserAddressWithUserIdService getUserAddressWithUserIdService
    {
        get
        {
            return _getUserAddressWithUserIdService = _getUserAddressWithUserIdService ?? new GetUserAddressWithUserIdService(_context);
        }
    }

    private IStoreGetAllCountryProvinceCityAreaRouteService _storeGetAllCountryProvinceCityAreaRouteService;
    public IStoreGetAllCountryProvinceCityAreaRouteService storeGetAllCountryProvinceCityAreaRouteService
    {
        get
        {
            return _storeGetAllCountryProvinceCityAreaRouteService = _storeGetAllCountryProvinceCityAreaRouteService ?? new StoreGetAllCountryProvinceCityAreaRouteService(_context);
        }
    }
    private IStoreInsertUserAddressService _storeInsertUserAddressService;
    public IStoreInsertUserAddressService storeInsertUserAddressService
    {
        get
        {
            return _storeInsertUserAddressService = _storeInsertUserAddressService ?? new StoreInsertUserAddressService(_context);
        }
    }
}