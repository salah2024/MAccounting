using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.ActiveDeActiveWorkFollow;

public interface IActiveDeActiveWorkFollowService
{
    ResultDto WorkFollowActiveDeActiveDate(WorkFollowForActiveDeActiveFrm reqFrm);
}