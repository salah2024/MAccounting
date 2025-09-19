using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;

public class DeletePropertyTranslateService: IDeletePropertyTranslateService
{
    private IDataBaseContext _context;

    public DeletePropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeletePropertyTranslate(RequestDeletePropertyTranslateDto request)
    {
        var PropertyTranslate = _context.PropertyTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (PropertyTranslate != null)
        {
            PropertyTranslate.IsDeleted = true;
            PropertyTranslate.RemoveDateTime = DateTime.Now;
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