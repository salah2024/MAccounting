using Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularWithId;

public interface IGetCircularWithIdService
{
    Task<ResultDto<ResultGetCircularWithIdDto>> GetCircularWithId(RequestGetCircularWithIdDto Request);
}
