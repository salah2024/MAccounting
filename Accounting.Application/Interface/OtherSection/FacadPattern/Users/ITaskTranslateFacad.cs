using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.InsertTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.UpdateTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllLanguageForTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface ITaskTranslateFacad
{
    IInsertTaskTranslateService insertTaskTranslateService { get; }
    IUpdateTaskTranslateService updateTaskTranslateService { get; }
    IDeleteTaskTranslateService deleteTaskTranslateService { get; }
    IGetAllLanguageForTaskTranslateService getAllLanguageForTaskTranslate { get; }
    IGetAllTaskTranslateService getAllTaskTranslateService { get; }
    IGetTaskTranslateWithIdService getTaskTranslateWithIdService { get; }
}