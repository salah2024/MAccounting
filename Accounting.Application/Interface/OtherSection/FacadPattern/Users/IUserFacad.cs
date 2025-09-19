using Accounting.Application.Interface.Application.Users.Commands;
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

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IUserFacad
{
    IRegisterUserService registerUserService { get; }
    IGetAllUserWithRolesService getAllUserWithRolesService { get; }
    IGetUserInfoUserGroupsService getUserInfoUserGroupsService { get; }
    IGetCountryForUserInsertService getCountryForUserInsertService { get; }
    IUpdateUserService updateUserService { get; }
    IRegisterUserAdminMoreInfoService registerUserAdminMoreInfoService { get; }
    ILoginUserService loginUserService { get; }
    ILoginUserWithVerificationCodeService loginUserWithVerificationCodeService { get; }
    ICheckMobileUserService checkMobileUserService { get; }
    IGetUserAllDetailsService getUserAllDetailsService { get; }
    IGetAllLanguageForUserInsertService getAllLanguageForUserInsertService { get; }
    IInsertUserService insertUserService { get; }
    //IGetUserAllDetailsForEditService getUserAllDetailsForEditService { get; }
    IGetUserWithIdService getUserWithIdService { get; }
    IGetUserInfoGuildsService getUserInfoGuildsService { get; }
    IGetUserInfoRolesService getUserInfoRolesService { get; }
    IInsertUserRoleService insertUserRoleService { get; }
    ICheckUserRegisterRemainStepService checkUserRegisterRemainStepService { get; }
    IDeleteUserByAdminService deleteUserByAdminService { get; }
    IRegisterUserByAdminMobileService registerUserByAdminMobileService { get; }
    //IRegisterUserByAdminNationalCodeService registerUserByAdminNationalCodeService { get; }
    IInsertUserInfoUserGroupsService insertUserInfoUserGroupsService { get; }
    IGetAllRolesForUserService getAllRolesForUserService { get; }
    IGetAllUserGroupForUserService getAllUserGroupForUserService { get; }
    IActiveDeActiveUserService activeDeActiveUserService { get; }
    IDeleteUserMediaService deleteUserMediaService { get; }
    IInsertUserMediaService insertUserMediaService { get; }
    IGetAllUserInfoMediaService getAllUserInfoMediaService { get; }
    IGetWorkFollowForUserService getWorkFollowForUserService { get; }
    IGetMediaTypeForUserMediaService getMediaTypeForUserMediaService { get; }
    IGetAllUserInfoService getAllUserInfoService { get; }
    IGetUserMediaWithIdService getUserMediaWithIdService { get; }
    IGetCurrentLanguageService getCurrentLanguageService { get; }
    IUpdateCurrentLanguageService updateCurrentLanguageService { get; }
    IGetSocialTypeForInsertUserService getSocialTypeForInsertUserService { get; }
    IGetSocialNumberTypeForUpdateUserService getSocialNumberTypeForUpdateUserService { get; }
    IDeleteMultipleUsersByAdminService deleteMultipleUsersByAdminService { get; }
    IRefreshTokenService refreshTokenService { get; }
    ICheckForDuplicateMobileService CheckForDuplicateMobileService { get; }
    IGetDriversInDictionaryService GetDriversInDictionaryService { get; }
    IGetDistributorsInDictionaryService GetDistributorsInDictionaryService { get; }
    IGetVisitorRegistrationStatisticsByPreviousDaysService GetVisitorRegistrationStatisticsByPreviousDaysService { get; }
    IRegisterByMobileService RegistrationByMobileService { get; }
    IVerifyCodeInRegistrationService VerifyCodeInRegistrationService { get; }
    ISearchOnUsersService SearchOnUsersService { get; }
    IAddPhoneNumberToUserByVisitorService AddPhoneNumberToUserByVisitorService { get; }
    IChangePasswordUserByAdminService ChangePasswordUserByAdminService { get; }
}