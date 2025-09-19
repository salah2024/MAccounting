using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Commands.CreateVisitorTarget;
using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.CreateVisitorTarget;

public interface ICreateVisitorTargetService
{
    /// <summary>
    /// ایجاد تارگت ویزیتور
    /// </summary>
    Task<ResultDto<ResultCreateVisitorTargetDto>> ExecuteAsync(CreateVisitorTargetFrm reqFrm);
}