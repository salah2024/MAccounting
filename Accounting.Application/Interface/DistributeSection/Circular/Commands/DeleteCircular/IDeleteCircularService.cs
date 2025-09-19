using Accounting.Application.Services.DistributeSection.Circular.Commands.DeleteCircular;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.Circular.Commands.DeleteCircular;

public interface IDeleteCircularService
{
    Task<ResultDto> ActiveDeactiveCircular(RequestDeleteCircularDto Request);
}
