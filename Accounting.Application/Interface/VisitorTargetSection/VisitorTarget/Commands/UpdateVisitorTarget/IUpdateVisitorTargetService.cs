using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.UpdateVisitorTarget;

public interface IUpdateVisitorTargetService
{
    /// <summary>
    /// ویرایش تارگت ویزیتور
    /// </summary>
    Task<ResultDto> ExecuteAsync(UpdateVisitorTargetFrm reqFrm);
}
