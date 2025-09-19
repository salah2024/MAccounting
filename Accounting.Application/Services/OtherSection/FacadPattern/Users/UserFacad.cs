using Accounting.Application.Interface.Application.Users.Commands;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.GetCurrentLanguage;
using Accounting.Application.Interface.UserSection.User.Commands;
using Accounting.Application.Interface.UserSection.User.Commands.ActiveDeActiveUser;
using Accounting.Application.Interface.UserSection.User.Commands.ChangePasswordUserByAdmin;
using Accounting.Application.Interface.UserSection.User.Commands.DeleteMultipleUsersByAdmin;
using Accounting.Application.Interface.UserSection.User.Commands.DeleteUserByAdmin;
using Accounting.Application.Interface.UserSection.User.Commands.DeleteUserMedia;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUser;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUserInfoUserGroup;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUserMedia;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUserRoles;
using Accounting.Application.Interface.UserSection.User.Commands.LoginUser;
using Accounting.Application.Interface.UserSection.User.Commands.LoginUserWithVerificationCode;
using Accounting.Application.Interface.UserSection.User.Commands.RefreshToken;
using Accounting.Application.Interface.UserSection.User.Commands.RegisterByMobile;
using Accounting.Application.Interface.UserSection.User.Commands.RegisterUserAdminMoreInfo;
using Accounting.Application.Interface.UserSection.User.Commands.RegisterUserByAdminMobile;
using Accounting.Application.Interface.UserSection.User.Commands.UpdateCurrentLanguage;
using Accounting.Application.Interface.UserSection.User.Commands.UpdateUser;
using Accounting.Application.Interface.UserSection.User.Commands.VerifyCodeInRegistration;
using Accounting.Application.Interface.UserSection.User.Queries.CheckForDuplicateMobile;
using Accounting.Application.Interface.UserSection.User.Queries.CheckMobileUser;
using Accounting.Application.Interface.UserSection.User.Queries.CheckUserRegisterRemainStep;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllRolesForUser;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserGroupForUser;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserInfo;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserInfoMedia;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserWithRoles;
using Accounting.Application.Interface.UserSection.User.Queries.GetCountryForUserInsert;
using Accounting.Application.Interface.UserSection.User.Queries.GetDistributorsInDictionary;
using Accounting.Application.Interface.UserSection.User.Queries.GetDriversInDictionary;
using Accounting.Application.Interface.UserSection.User.Queries.GetMediaTypeForUserMedia;
using Accounting.Application.Interface.UserSection.User.Queries.GetSocialNumberTypeForUpdateUser;
using Accounting.Application.Interface.UserSection.User.Queries.GetSocialTypeForInsertUser;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserAllDetails;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoGuilds;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoRoles;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoUserGroups;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserMediaWithId;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserWithId;
using Accounting.Application.Interface.UserSection.User.Queries.GetVisitorRegistrationStatisticsByPreviousDays;
using Accounting.Application.Interface.UserSection.User.Queries.GetWorkFollowForUser;
using Accounting.Application.Interface.UserSection.User.Queries.SearchOnUsers;
using Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;
using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Accounting.Application.Services.UserSection.User.Commands.ChangePasswordUserByAdmin;
using Accounting.Application.Services.UserSection.User.Commands.DeleteMultipleUsersByAdmin;
using Accounting.Application.Services.UserSection.User.Commands.DeleteUserByAdmin;
using Accounting.Application.Services.UserSection.User.Commands.DeleteUserMedia;
using Accounting.Application.Services.UserSection.User.Commands.InsertUser;
using Accounting.Application.Services.UserSection.User.Commands.InsertUserInfoUserGroup;
using Accounting.Application.Services.UserSection.User.Commands.InsertUserMedia;
using Accounting.Application.Services.UserSection.User.Commands.InsertUserRole;
using Accounting.Application.Services.UserSection.User.Commands.LoginUser;
using Accounting.Application.Services.UserSection.User.Commands.LoginUserWithVerificationCode;
using Accounting.Application.Services.UserSection.User.Commands.RefreshToken;
using Accounting.Application.Services.UserSection.User.Commands.RegisterByMobile;
using Accounting.Application.Services.UserSection.User.Commands.RegisterUser;
using Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;
using Accounting.Application.Services.UserSection.User.Commands.RegisterUserByAdminMobile;
using Accounting.Application.Services.UserSection.User.Commands.UpdateCurrentLanguage;
using Accounting.Application.Services.UserSection.User.Commands.UpdateUser;
using Accounting.Application.Services.UserSection.User.Commands.VerifyCodeInRegistration;
using Accounting.Application.Services.UserSection.User.Queries.CheckForDuplicateMobile;
using Accounting.Application.Services.UserSection.User.Queries.CheckMobileUser;
using Accounting.Application.Services.UserSection.User.Queries.CheckUserRegisterRemainStep;
using Accounting.Application.Services.UserSection.User.Queries.CheckUserRegisterStepNum;
using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Application.Services.UserSection.User.Queries.GetAllRolesForUser;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUserGroupForUser;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUserInfo;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUserMedia;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUsersWithRoles;
using Accounting.Application.Services.UserSection.User.Queries.GetCountryForUserInsert;
using Accounting.Application.Services.UserSection.User.Queries.GetCurrentLanguage;
using Accounting.Application.Services.UserSection.User.Queries.GetDistributorsInDictionary;
using Accounting.Application.Services.UserSection.User.Queries.GetDriversInDictionary;
using Accounting.Application.Services.UserSection.User.Queries.GetMediaTypeForUserMedia;
using Accounting.Application.Services.UserSection.User.Queries.GetSocialNumberTypeForUpdateUser;
using Accounting.Application.Services.UserSection.User.Queries.GetSocialTypeForInsertUser;
using Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetails;
using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoGuilds;
using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoRoles;
using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoUserGroups;
using Accounting.Application.Services.UserSection.User.Queries.GetUserMediaWithId;
using Accounting.Application.Services.UserSection.User.Queries.GetUserWithId;
using Accounting.Application.Services.UserSection.User.Queries.GetVisitorRegistrationStatisticsByPreviousDays;
using Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;
using Accounting.Application.Services.UserSection.User.Queries.SearchOnUsers;
using Accounting.Common.Dto.Settings;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Stimulsoft.Blockly.Model;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class UserFacad : IUserFacad
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    private readonly IApplicationSignInManager _signInManager;
    private readonly IOptionsSnapshot<SiteSettings> _siteOptions;
    private readonly IApplicationUserManager _userManager;

    public UserFacad(
        IDataBaseContext context,
        IApplicationSignInManager signInManager,
        IApplicationUserManager userManager,
        IOptionsSnapshot<SiteSettings> siteOptions,
        IHttpContextAccessor httpContextAccessor,
        IDateTimeService dateTimeService)
    {
        _context = context;
        _signInManager = signInManager;
        _userManager = userManager;
        _siteOptions = siteOptions;
        _siteOptions = siteOptions;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private IRegisterUserService _registerUserService;
    public IRegisterUserService registerUserService
    {
        get
        {
            return _registerUserService = _registerUserService ?? new RegisterUserService(_context);
        }
    }

    private IGetAllUserWithRolesService _getAllUserWithRolesService;
    public IGetAllUserWithRolesService getAllUserWithRolesService
    {
        get
        {
            return _getAllUserWithRolesService =
                _getAllUserWithRolesService ?? new GetAllUserWithRolesService(_context,_httpContextAccessor);
        }
    }

    private IRegisterUserAdminMoreInfoService _registerUserAdminMoreInfoService;
    public IRegisterUserAdminMoreInfoService registerUserAdminMoreInfoService
    {
        get
        {
            return _registerUserAdminMoreInfoService =
                _registerUserAdminMoreInfoService ?? new RegisterUserAdminMoreInfoService(_context);
        }
    }
    private IInsertUserService _insertUserService;
    public IInsertUserService insertUserService
    {
        get
        {
            return _insertUserService =
                _insertUserService ?? new InsertUserService(_context);
        }
    }

    private readonly ILoginUserService _loginUserService;

    public ILoginUserService loginUserService
    {
        get { return _loginUserService ?? new LoginUserService(_signInManager,_userManager,_siteOptions,_context); }
    }

    private ILoginUserWithVerificationCodeService _loginUserWithVerificationCodeService;

    public ILoginUserWithVerificationCodeService loginUserWithVerificationCodeService
    {
        get { return _loginUserWithVerificationCodeService ?? new LoginUserWithVerificationCodeService(_context); }
    }

    private ICheckMobileUserService _checkMobileUserService;

    public ICheckMobileUserService checkMobileUserService
    {
        get { return _checkMobileUserService ?? new CheckMobileUserService(_context); }
    }

    private IGetUserAllDetailsService _getUserAllDetailsService;

    public IGetUserAllDetailsService getUserAllDetailsService
    {
        get { return _getUserAllDetailsService ?? new GetUserAllDetailsService(_context); }
    }

    //private IGetUserAllDetailsForEditService _getUserAllDetailsForEditService;

    //public IGetUserAllDetailsForEditService getUserAllDetailsForEditService
    //{
    //    get { return _getUserAllDetailsForEditService ?? new GetUserAllDetailsForEditService(_context); }
    //}
    private IGetUserWithIdService _getUserWithIdService;
    public IGetUserWithIdService getUserWithIdService
    {
        get { return _getUserWithIdService ?? new GetUserWithIdService(_context); }
    }

    private IGetUserInfoGuildsService _getUserInfoGuildsService;
    public IGetUserInfoGuildsService getUserInfoGuildsService
    {
        get { return _getUserInfoGuildsService ?? new GetUserInfoGuildsService(_context); }
    }

    private IGetUserInfoRolesService _getUserInfoRolesService;

    public IGetUserInfoRolesService getUserInfoRolesService
    {
        get { return _getUserInfoRolesService ?? new GetUserInfoRolesService(_context); }
    }

    private IInsertUserRoleService _insertUserRoleService;

    public IInsertUserRoleService insertUserRoleService
    {
        get { return _insertUserRoleService ?? new InsertUserRoleService(_context); }
    }

    //private IUpdateUserByAdminService _updateUserByAdminService;
    //public IUpdateUserByAdminService updateUserByAdminService
    //{
    //    get { return _updateUserByAdminService ?? new UpdateUserByAdminService(_context,_appLogService); }
    //}

    private ICheckUserRegisterRemainStepService _checkUserRegisterRemainStepService;
    public ICheckUserRegisterRemainStepService checkUserRegisterRemainStepService
    {
        get { return _checkUserRegisterRemainStepService ?? new CheckUserRegisterRemainStepService(_context); }
    }

    private IDeleteUserByAdminService _deleteUserByAdminService;
    public IDeleteUserByAdminService deleteUserByAdminService
    {
        get { return _deleteUserByAdminService ?? new DeleteUserByAdminService(_context,_httpContextAccessor,_dateTimeService); }
    }

    private IRegisterUserByAdminMobileService _registerUserByAdminMobileService;
    public IRegisterUserByAdminMobileService registerUserByAdminMobileService
    {
        get { return _registerUserByAdminMobileService ?? new RegisterUserByAdminMobileService(_context); }
    }

    //private IRegisterUserByAdminNationalCodeService _registerUserByAdminNationalCodeService;
    //public IRegisterUserByAdminNationalCodeService registerUserByAdminNationalCodeService
    //{
    //    get { return _registerUserByAdminNationalCodeService ?? new RegisterUserByAdminNationalCodeService(_context); }
    //}

    private IInsertUserInfoUserGroupsService _insertUserInfoUserGroupsService;
    public IInsertUserInfoUserGroupsService insertUserInfoUserGroupsService
    {
        get { return _insertUserInfoUserGroupsService ?? new InsertUserInfoUserGroupsService(_context); }
    }

    private IGetUserInfoUserGroupsService _getUserInfoUserGroupsService;
    public IGetUserInfoUserGroupsService getUserInfoUserGroupsService
    {
        get { return _getUserInfoUserGroupsService ?? new GetUserInfoUserGroupsService(_context); }
    }

    private IGetCountryForUserInsertService _getCountryForUserInsertService;
    public IGetCountryForUserInsertService getCountryForUserInsertService
    {
        get { return _getCountryForUserInsertService ?? new GetCountryForUserInsertService(_context); }
    }

    private IGetAllRolesForUserService _getAllRolesForUserService;
    public IGetAllRolesForUserService getAllRolesForUserService
    {
        get { return _getAllRolesForUserService ?? new GetAllRolesForUserService(_context); }
    }
    private IGetAllUserGroupForUserService _getAllUserGroupForUserService;
    public IGetAllUserGroupForUserService getAllUserGroupForUserService
    {
        get
        {
            return _getAllUserGroupForUserService = _getAllUserGroupForUserService ?? new GetAllUserGroupForUserService(_context);
        }
    }
    private IActiveDeActiveUserService _activeDeActiveUserService;
    public IActiveDeActiveUserService activeDeActiveUserService
    {
        get
        {
            return _activeDeActiveUserService = _activeDeActiveUserService ?? new ActiveDeActiveUserService(_context);
        }
    }
    private IGetAllLanguageForUserInsertService _getAllLanguageForUserInsertService;
    public IGetAllLanguageForUserInsertService getAllLanguageForUserInsertService
    {
        get
        {
            return _getAllLanguageForUserInsertService = _getAllLanguageForUserInsertService ?? new GetAllLanguageForUserInsertService(_context);
        }
    }

    private IUpdateUserService _updateUserService;
    public IUpdateUserService updateUserService
    {
        get
        {
            return _updateUserService = _updateUserService ?? new UpdateUserService(_context);
        }
    }

    private IDeleteUserMediaService _deleteUserMediaService;
    public IDeleteUserMediaService deleteUserMediaService
    {
        get
        {
            return _deleteUserMediaService = _deleteUserMediaService ?? new DeleteUserMediaService(_context);
        }
    }
    private IInsertUserMediaService _insertUserMediaService;
    public IInsertUserMediaService insertUserMediaService
    {
        get
        {
            return _insertUserMediaService = _insertUserMediaService ?? new InsertUserMediaService(_context);
        }
    }
    private IGetAllUserInfoMediaService _getAllUserInfoMediaService;
    public IGetAllUserInfoMediaService getAllUserInfoMediaService
    {
        get
        {
            return _getAllUserInfoMediaService = _getAllUserInfoMediaService ?? new GetAllUserInfoMediaService(_context);
        }
    }

    private IGetWorkFollowForUserService _getWorkFollowForUserService;
    public IGetWorkFollowForUserService getWorkFollowForUserService
    {
        get
        {
            return _getWorkFollowForUserService = _getWorkFollowForUserService ?? new GetWorkFollowForUserService(_context);
        }
    }
    private IGetMediaTypeForUserMediaService _getMediaTypeForUserMediaService;
    public IGetMediaTypeForUserMediaService getMediaTypeForUserMediaService
    {
        get
        {
            return _getMediaTypeForUserMediaService = _getMediaTypeForUserMediaService ?? new GetMediaTypeForUserMediaService(_context);
        }
    }

    private IGetAllUserInfoService _getAllUserInfoService;
    public IGetAllUserInfoService getAllUserInfoService
    {
        get
        {
            return _getAllUserInfoService =
                _getAllUserInfoService ?? new GetAllUserInfoService(_context);
        }
    }
    private IGetUserMediaWithIdService _getUserMediaWithIdService;
    public IGetUserMediaWithIdService getUserMediaWithIdService
    {
        get
        {
            return _getUserMediaWithIdService = _getUserMediaWithIdService ?? new GetUserMediaWithIdService(_context);
        }
    }

    private IGetCurrentLanguageService _getCurrentLanguageService;
    public IGetCurrentLanguageService getCurrentLanguageService
    {
        get
        {
            return _getCurrentLanguageService = _getCurrentLanguageService ?? new GetCurrentLanguageService(_context);
        }
    }

    private IUpdateCurrentLanguageService _updateCurrentLanguageService;
    public IUpdateCurrentLanguageService updateCurrentLanguageService
    {
        get
        {
            return _updateCurrentLanguageService = _updateCurrentLanguageService ?? new UpdateCurrentLanguageService(_context);
        }
    }

    private IGetSocialTypeForInsertUserService _getSocialTypeForInsertUserService;
    public IGetSocialTypeForInsertUserService getSocialTypeForInsertUserService
    {
        get
        {
            return _getSocialTypeForInsertUserService = _getSocialTypeForInsertUserService ?? new GetSocialTypeForInsertUserService(_context);
        }
    }

    private IGetSocialNumberTypeForUpdateUserService _getSocialNumberTypeForUpdateUserService;

    public IGetSocialNumberTypeForUpdateUserService getSocialNumberTypeForUpdateUserService
    {
        get
        {
            return _getSocialNumberTypeForUpdateUserService = _getSocialNumberTypeForUpdateUserService ??
                                                              new GetSocialNumberTypeForUpdateUserService(_context);
        }
    }

    private IDeleteMultipleUsersByAdminService _deleteMultipleUsersByAdminService;
    public IDeleteMultipleUsersByAdminService deleteMultipleUsersByAdminService
    {
        get
        {
            return _deleteMultipleUsersByAdminService = _deleteMultipleUsersByAdminService ??
                                                        new DeleteMultipleUsersByAdminService(_context,_httpContextAccessor,_dateTimeService);
        }
    }

    private IRefreshTokenService _refreshTokenService;
    public IRefreshTokenService refreshTokenService
    {
        get
        {
            return _refreshTokenService = _refreshTokenService ?? new RefreshTokenService(_context);
        }
    }

    private ICheckForDuplicateMobileService? _checkForDuplicateMobileService;
    public ICheckForDuplicateMobileService CheckForDuplicateMobileService => _checkForDuplicateMobileService ??= new CheckForDuplicateMobileService(_context, _httpContextAccessor);

    private IGetDriversInDictionaryService? _getDriversInDictionaryService;
    public IGetDriversInDictionaryService GetDriversInDictionaryService => _getDriversInDictionaryService ??= new GetDriversInDictionaryService(_context);

    private IGetDistributorsInDictionaryService? _getDistributorsInDictionaryService;
    public IGetDistributorsInDictionaryService GetDistributorsInDictionaryService => _getDistributorsInDictionaryService ??= new GetDistributorsInDictionaryService(_context);

    private IGetVisitorRegistrationStatisticsByPreviousDaysService? _getVisitorRegistrationStatisticsByPreviousDaysService;
    public IGetVisitorRegistrationStatisticsByPreviousDaysService GetVisitorRegistrationStatisticsByPreviousDaysService => _getVisitorRegistrationStatisticsByPreviousDaysService ??= new GetVisitorRegistrationStatisticsByPreviousDaysService(_context, _httpContextAccessor, _dateTimeService);

    private IRegisterByMobileService? _registerByMobileService;
    public IRegisterByMobileService RegistrationByMobileService => _registerByMobileService ??= new RegisterByMobileService(_context, _httpContextAccessor, _dateTimeService, _userManager);

    private IVerifyCodeInRegistrationService? _verifyCodeInRegistrationService;
    public IVerifyCodeInRegistrationService VerifyCodeInRegistrationService => _verifyCodeInRegistrationService ??= new VerifyCodeInRegistrationService(_context, _dateTimeService, _userManager);

    private ISearchOnUsersService? _searchOnUsersService;
    public ISearchOnUsersService SearchOnUsersService => _searchOnUsersService ??= new SearchOnUsersService(_context);

    private IAddPhoneNumberToUserByVisitorService? _addPhoneNumberToUserByVisitorService;
    public IAddPhoneNumberToUserByVisitorService AddPhoneNumberToUserByVisitorService => _addPhoneNumberToUserByVisitorService ??= new AddPhoneNumberToUserByVisitorService(_context, _httpContextAccessor);

    private IChangePasswordUserByAdminService _ChangePasswordUserByAdminService;

    public IChangePasswordUserByAdminService ChangePasswordUserByAdminService => _ChangePasswordUserByAdminService ??=
        new ChangePasswordUserByAdminService(_userManager, _signInManager,_context);
}