using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.UpdateTaskTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.TaskTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.TaskTranslate.Commands.UpdateTaskTranslate;

public class UpdateTaskTranslateService: IUpdateTaskTranslateService
{
    private IDataBaseContext _context;

    public UpdateTaskTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateTaskTranslate(UpdateTaskTranslateFrm reqFrm)
    {
        var result = _context.TaskTranslates.FirstOrDefault(t => t.ID == reqFrm.TaskTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
            result.LanguageId = reqFrm.LanguageId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}