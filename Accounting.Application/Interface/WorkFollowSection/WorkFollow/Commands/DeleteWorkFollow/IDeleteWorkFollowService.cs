using Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;

public interface IDeleteWorkFollowService
{
    ResultDto DeleteWorkFollow(RequestDeleteWorkFollowDto request);
}