using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.InsertNewAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.UpdateAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupWithIdService;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAllNatureAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetGenerateCodeForAccountGroupInsert;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;

public interface IAccountGroupFacad
{
    IGetAllAccountGroupService getAllAccountGroupService { get; }
    IGetAllNatureAccountGroupService GetAllNatureAccountGroupService { get; }
    IGetAccountGroupWithIdService getAccountGroupWithIdService { get; }
    IGetAccountGroupForDetailsService getAccountGroupForDetailsService { get; }
    IInsertNewAccountGroupService insertNewAccountGroupService { get; }
    IGetGenerateCodeForAccountGroupInsertService getGenerateCodeForAccountGroupInsert { get; }
    IDeleteAccountGroupService deleteAccountGroupService { get; }
    //IGetAccountGroupForUpdateService getAccountGroupForUpdateService { get; }
    IUpdateAccountGroupService updateAccountGroupService { get; }

}