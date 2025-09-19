using Accounting.Application.Interface.DistributeSection.Circular.Commands.InsertCircular;
using Accounting.Application.Interface.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;

public interface IOutgoingRemittanceFacad
{
    IInsertOutgoingRemittanceService InsertOutgoingRemittanceService { get; }
}