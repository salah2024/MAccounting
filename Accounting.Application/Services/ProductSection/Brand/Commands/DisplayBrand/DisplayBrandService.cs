using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DisplayBrand;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Brand.Commands.DisplayBrand;

public class DisplayBrandService : IDisplayBrandService
{
    private readonly IDataBaseContext _context;
    public DisplayBrandService(IDataBaseContext context)
    {
            this._context = context;
        }
    public ResultDto DisplayBrand(RequestDisplayBrandDto request)
    {
            var isDisplay = _context.Brands.Find(request.BrandId).IsDisplay;
            isDisplay = request.Display;
            _context.SaveChanges();
            return new ResultDto
            {
                IsSuccess = true,
                Message = "is"
            };
        }
}