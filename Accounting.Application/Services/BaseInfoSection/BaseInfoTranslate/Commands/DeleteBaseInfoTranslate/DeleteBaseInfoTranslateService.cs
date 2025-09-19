using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;

public class DeleteBaseInfoTranslateService: IDeleteBaseInfoTranslateService
{
    private IDataBaseContext _context;

    public DeleteBaseInfoTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteBaseInfoTranslate(RequestDeleteBaseInfoTranslateDto request)
    {
        var BaseInfoTranslate = _context.BaseInfoTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (BaseInfoTranslate != null)
        {
            BaseInfoTranslate.IsDeleted = true;
            BaseInfoTranslate.RemoveDateTime = DateTime.Now;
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