
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetAllCircular;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.Circular.Queries.GetAllCircular;

public interface IGetAllCircularService
{
    Task<ResultDto<List<ResultGetAllCircularDto>>> GetAllCircular(RequestGetAllCircularDto Request);
}
