using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.DeleteBaseInfoTypeTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Commands.DeleteBaseInfoTypeTranslate;

public class DeleteBaseInfoTypeTranslateService: IDeleteBaseInfoTypeTranslateService
{
    private IDataBaseContext _context;

    public DeleteBaseInfoTypeTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteBaseInfoTypeTranslate(RequestDeleteBaseInfoTypeTranslateDto request)
    {
        var BaseInfoTypeTranslate = _context.BaseInfoTypeTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (BaseInfoTypeTranslate != null)
        {
            BaseInfoTypeTranslate.IsDeleted = true;
            BaseInfoTypeTranslate.RemoveDateTime = DateTime.Now;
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