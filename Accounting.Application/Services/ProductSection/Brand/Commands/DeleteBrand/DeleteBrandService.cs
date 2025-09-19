using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrand;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrand;

public class DeleteBrandService : IDeleteBrandService
{
    private IDataBaseContext _context;

    public DeleteBrandService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteBrand(RequestDeleteBrandDto request)
    {
        bool blnCheck = _context.Products.Any(x => x.BrandId == request.Id);
        if (blnCheck)
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "can not delete, this brand used in product"
            };
        }
        var Brand = _context.Brands.FirstOrDefault(c => c.ID == request.Id);
        if (Brand != null)
        {
            Brand.IsDeleted = true;
            Brand.RemoveDateTime = DateTime.Now;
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