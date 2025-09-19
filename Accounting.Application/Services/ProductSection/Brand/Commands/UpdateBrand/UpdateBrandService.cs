using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Commands.UpdateBrand;
using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Brand.Commands.UpdateBrand;

public class UpdateBrandService: IUpdateBrandService
{
    private IDataBaseContext _context;
    public UpdateBrandService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateBrand(UpdateBrandFrm reqFrm)
    {
        var result = _context.Brands.FirstOrDefault(c => c.ID == reqFrm.Id);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Des = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}