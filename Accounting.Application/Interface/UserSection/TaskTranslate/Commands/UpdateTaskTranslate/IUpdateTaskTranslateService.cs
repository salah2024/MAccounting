using Accounting.Application.Services.UserSection.TaskTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.TaskTranslate.Commands.UpdateTaskTranslate;

public interface IUpdateTaskTranslateService
{
    ResultDto UpdateTaskTranslate(UpdateTaskTranslateFrm reqFrm);
}