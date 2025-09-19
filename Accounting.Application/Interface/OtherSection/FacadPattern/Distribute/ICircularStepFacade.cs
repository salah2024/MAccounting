using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;
using Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Insert;
using Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Update;
using Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetAllCircularStep;
using Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetCircularStepWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;

public interface ICircularStepFacade
{
    #region Commands

    IInsertCircularStepService InsertCircularStepService { get; }
    IUpdateCircularStepService UpdateCircularStepService { get; }

    #endregion

    #region Queries

    IGetCircularDataForInsertCircularStepService GetCircularDataForInsertCircularStepService { get; }
    IGetAllCircularStepService getAllCircularStepService { get; }
    IGetCircularStepWithIdService getCircularStepWithIdService { get; }
    #endregion
}