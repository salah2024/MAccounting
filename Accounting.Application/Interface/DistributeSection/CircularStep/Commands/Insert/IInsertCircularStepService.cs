using Accounting.Application.Services.DistributeSection.CircularStep.Commands.Insert;
using Accounting.Application.Services.DistributeSection.CircularStep.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Insert;

/// <summary>
/// ایجاد پله بخشنامه
/// </summary>
public interface IInsertCircularStepService
{
    Task<ResultDto<ResultInsertCircularStepDto>> ExecuteAsync(MainInsertCircularStepDto reqFrm);
}