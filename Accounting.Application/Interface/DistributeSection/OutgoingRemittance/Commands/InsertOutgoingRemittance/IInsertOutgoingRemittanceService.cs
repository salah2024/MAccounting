using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Forms;

namespace Accounting.Application.Interface.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;

public interface IInsertOutgoingRemittanceService
{
    /// <summary>
    /// ایجاد حواله خروج
    /// </summary>
    /// <returns></returns>
    Task<ResultInsertOutgoingRemittanceDto> ExecuteAsync(InsertOutgoingRemittanceFrm request);
}