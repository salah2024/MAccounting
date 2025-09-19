using Accounting.Application.Services.DistributeSection.CircularStep.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Update;

public interface IUpdateCircularStepService
{
    /// <summary>
    /// به روز رسانی پله بخشنامه
    /// </summary>
    /// <returns></returns>
    Task<ResultDto> ExecuteAsync(MainUpdateCircularStepDto reqFrm);
}
