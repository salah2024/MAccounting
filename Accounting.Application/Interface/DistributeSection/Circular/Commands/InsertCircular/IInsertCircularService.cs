using Accounting.Application.Services.DistributeSection.Circular.Commands.InsertCircular;
using Accounting.Application.Services.DistributeSection.Circular.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.Circular.Commands.InsertCircular;

public interface IInsertCircularService
{
    Task<ResultDto<ResultInsertCircularDto>> ExecuteAsync(InsertCircularFrm reqFrm);
}