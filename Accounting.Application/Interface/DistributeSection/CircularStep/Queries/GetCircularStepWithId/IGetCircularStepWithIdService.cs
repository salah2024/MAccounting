using Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetCircularStepWithId;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetCircularStepWithId;

public interface IGetCircularStepWithIdService
{
    Task<ResultDto<ResultGetCircularStepWithIdDto>> GetCircularStepWithId(RequestGetCircularStepWithIdDto Request);
}
