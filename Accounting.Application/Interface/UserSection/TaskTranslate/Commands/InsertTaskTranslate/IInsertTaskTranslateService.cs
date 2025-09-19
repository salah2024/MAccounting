using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.TaskTranslate.Commands.InsertTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Forms;


namespace Accounting.Application.Interface.UserSection.TaskTranslate.Commands.InsertTaskTranslate;

public interface IInsertTaskTranslateService
{
    ResultDto<ResultInsertTaskTranslateDto> InsertTaskTranslate(NewTaskTranslateFrm reqFrm);
}