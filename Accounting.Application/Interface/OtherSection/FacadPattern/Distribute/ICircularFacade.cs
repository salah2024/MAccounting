using Accounting.Application.Interface.DistributeSection.Circular.Commands.ActiveDeactiveCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Commands.DeleteCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Commands.InsertCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetAllCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;

public interface ICircularFacade
{
    IInsertCircularService InsertCircularService { get; }
    IGetAllCircularService GetAllCircularService { get; }
    IGetCircularWithIdService GetCircularWithIdService { get; }
    IActiveDeactiveCircularService ActiveDeactiveCircularService { get; }
    IDeleteCircularService DeleteCircularService { get; }
}