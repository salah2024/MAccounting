using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;

public class DeleteProductTranslateService: IDeleteProductTranslateService
{
    private IDataBaseContext _context;

    public DeleteProductTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteProductTranslate(RequestDeleteProductTranslateDto request)
    {
        var ProductTranslate = _context.ProductTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (ProductTranslate != null)
        {
            ProductTranslate.IsDeleted = true;
            ProductTranslate.RemoveDateTime = DateTime.Now;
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