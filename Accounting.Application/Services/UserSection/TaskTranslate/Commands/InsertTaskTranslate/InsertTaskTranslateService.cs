using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.InsertTaskTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.TaskTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.UserManager;


namespace Accounting.Application.Services.UserSection.TaskTranslate.Commands.InsertTaskTranslate;

public class InsertTaskTranslateService: IInsertTaskTranslateService
{
    private IDataBaseContext _context;

    public InsertTaskTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultInsertTaskTranslateDto> InsertTaskTranslate(NewTaskTranslateFrm reqFrm)
    {
        clsTaskTranslate taskTranslate = new clsTaskTranslate()
        {
            TaskId = reqFrm.TaskId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId

        };
        _context.TaskTranslates.Add(taskTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertTaskTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertTaskTranslateDto()
            {
                TaskTranslateId = taskTranslate.ID
            }
        };

    }
}