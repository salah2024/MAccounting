using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowReceiverType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries;

public interface IGetWorkFollowReceiverTypeService
{
    ResultDto<List<ResultGetWorkFollowReceiverTypeDto>> GetWorkFollowReceiverType();
}