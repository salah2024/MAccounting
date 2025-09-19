using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.InsertFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.UpdateFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureTypeForFunctionRelated;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllToolsOnFormForFunctionRelated;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskForDetails;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedWithTaskId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

public interface IFunctionRelatedToTaskFacad
{
    IGetAllFunctionsRelatedToTaskService GetAllFunctionsRelatedToTaskService { get; }
    IAddNewFunctionRelatedToTaskService AddNewFunctionRelatedToTaskService { get; }
    IUpdateFunctionsRelatedToTaskService UpdateFunctionsRelatedToTaskService { get; }
    IDeleteFunctionsRelatedToTaskService DeleteFunctionsRelatedToTaskService { get; }
    IGetFunctionsRelatedToTaskForDetailsService GetFunctionsRelatedToTaskForDetailsService { get; }
    IGetFunctionsRelatedToTaskWithIdService GetFunctionsRelatedToTaskWithIdService { get; }
    IGetAllNatureTypeForFunctionRelatedService GetAllNatureTypeForFunctionRelatedService { get; }
    IGetAllTasksForFunctionRelatedService GetAllTasksForFunctionRelatedService { get; }
    IGetAllToolsOnFormForFunctionRelatedService GetAllToolsOnFormForFunctionRelatedService { get; }
    IGetFunctionsRelatedWithTaskIdService GetFunctionsRelatedWithTaskIdService { get; }
}