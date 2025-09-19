using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.UpdateWorkFollow;

public interface IUpdateWorkFollowService
{
    ResultDto UpdateWorkFollow(WorkFollowForUpdateFrm reqFrm);
}