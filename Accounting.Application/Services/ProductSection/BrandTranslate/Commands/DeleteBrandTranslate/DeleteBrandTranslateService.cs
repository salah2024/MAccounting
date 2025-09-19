using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;

public class DeleteBrandTranslateService: IDeleteBrandTranslateService
{
    private IDataBaseContext _context;

    public DeleteBrandTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteBrandTranslate(RequestDeleteBrandTranslateDto request)
    {
        var BrandTranslate = _context.BrandTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (BrandTranslate != null)
        {
            BrandTranslate.IsDeleted = true;
            BrandTranslate.RemoveDateTime = DateTime.Now;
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