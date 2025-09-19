using Accounting.Common.Dto;

namespace Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.DeleteVisitorTarget;

public interface IDeleteVisitorTargetService
{
    /// <summary>
    /// حذف تارگت ویزیتور
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<ResultDto> ExecuteAsync(Guid id);
}