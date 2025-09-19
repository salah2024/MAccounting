using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;

public class DeleteProductModelTranslateService: IDeleteProductModelTranslateService
{
    private IDataBaseContext _context;

    public DeleteProductModelTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteProductModelTranslate(RequestDeleteProductModelTranslateDto request)
    {
        var ProductModelTranslate = _context.ProductModelTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (ProductModelTranslate != null)
        {
            ProductModelTranslate.IsDeleted = true;
            ProductModelTranslate.RemoveDateTime = DateTime.Now;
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