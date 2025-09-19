using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.ActiveDeActiveWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.InsertWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.UpdateWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollowTypeForWorkFollowInsert;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFollow;

public interface IWorkFollowFacad
{
    IGetAllWorkFollowTypeForWorkFollowInsertService getAllWorkFollowTypeForWorkFollowInsertService { get; }
    IGetAllWorkFollowService getAllWorkFollowService { get; }
    IGetWorkFollowWithIdService getWorkFollowWithIdService { get; }
    IInsertWorkFollowService inserWorkFollowService { get; }
    IActiveDeActiveWorkFollowService activeDeActiveWorkFollowService { get; }
    IUpdateWorkFollowService updateWorkFollowService { get; }
    IDeleteWorkFollowService deleteWorkFollowService { get; }
    IGetAllRoleForWorkFollowService getAllRoleForWorkFollowService { get; }
    IGetAllUsersWithRoleIdForWorkFollowService getAllUsersWithRoleIdForWorkFollowService { get; }
    IGetWorkFollowReceiverTypeService getWorkFollowReceiverTypeService { get; }
}