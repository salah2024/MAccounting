using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Commands.InsertNewBrand;
using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.Brand.Commands.InsertNewBrand;

public class InsertNewBrandService : IInsertNewBrandService
{
    private IDataBaseContext _context;

    public InsertNewBrandService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertNewBrandDto> InsertNewBrand(NewBrandFrm reqFrm)
    {
        clsBrand Brand = new clsBrand()
        {
            Name = reqFrm.Name,
            Des = reqFrm.Description,
            Order = 1,
        };
        _context.Brands.Add(Brand);
        _context.SaveChanges();

        return new ResultDto<ResultInsertNewBrandDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertNewBrandDto()
            {
                BrandId = Brand.ID
            }
        };
    }
}
public class ResultInsertNewBrandDto
{
    public Guid BrandId { get; set; }
}