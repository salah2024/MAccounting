using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;

public class DeleteSubPropertyTranslateService: IDeleteSubPropertyTranslateService
{
    private IDataBaseContext _context;

    public DeleteSubPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteSubPropertyTranslate(RequestDeleteSubPropertyTranslateDto request)
    {
        var SubPropertyTranslate = _context.SubPropertyTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (SubPropertyTranslate != null)
        {
            SubPropertyTranslate.IsDeleted = true;
            SubPropertyTranslate.RemoveDateTime = DateTime.Now;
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