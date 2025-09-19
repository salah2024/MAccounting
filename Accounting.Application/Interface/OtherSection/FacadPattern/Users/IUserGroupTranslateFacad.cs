using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.InsertUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.UpdateUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllLanguageFotUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IUserGroupTranslateFacad
{
    IInsertUserGroupTranslateService insertUserGroupTranslateService { get; }
    IUpdateUserGroupTranslateService updateUserGroupTranslateService { get; }
    IDeleteUserGroupTranslateService deleteUserGroupTranslateService { get; }
    IGetAllLanguageFotUserGroupTranslateService getAllLanguageFotUserGroupTranslateService { get;}
    IGetAllUserGroupTranslateService getAllUserGroupTranslateService { get; }
    IGetUserGroupTranslateWithIdService getUserGroupTranslateWithIdService { get; }
}