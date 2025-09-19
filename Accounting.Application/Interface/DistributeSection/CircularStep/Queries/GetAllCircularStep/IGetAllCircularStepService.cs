using Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetAllCircularStep;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetAllCircularStep;

public interface IGetAllCircularStepService
{
    Task<ResultDto<List<ResultGetAllCircularStepDto>>> GetAllCircularStep(RequestGetAllCircularStepDto Request);
}
