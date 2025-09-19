using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;

public class DeleteTaskTranslateService: IDeleteTaskTranslateService
{
    private IDataBaseContext _context;

    public DeleteTaskTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteTaskTranslate(RequestDeleteTaskTranslateDto reqFrm)
    {
        var taskTranslate = _context.TaskTranslates.FirstOrDefault(g => g.ID == reqFrm.Id);
        if (taskTranslate != null)
        {
            taskTranslate.IsDeleted = true;
            taskTranslate.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}