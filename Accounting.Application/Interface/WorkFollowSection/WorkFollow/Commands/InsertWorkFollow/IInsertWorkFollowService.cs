using Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.InsertWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.InsertWorkFollow;

public interface IInsertWorkFollowService
{
    ResultDto<ResultInsertNewWorkFollowDto> InsertWorkFollow(WorkFollowForInsertFrm reqFrm);
}