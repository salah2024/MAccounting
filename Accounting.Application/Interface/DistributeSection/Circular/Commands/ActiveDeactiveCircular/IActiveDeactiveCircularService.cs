using Accounting.Application.Services.DistributeSection.Circular.Commands.ActiveDeactiveCircular;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.Circular.Commands.ActiveDeactiveCircular;

public interface IActiveDeactiveCircularService
{
    Task<ResultDto> ActiveDeactiveCircular(RequestActiveDeactiveCircularDto Request);
}
