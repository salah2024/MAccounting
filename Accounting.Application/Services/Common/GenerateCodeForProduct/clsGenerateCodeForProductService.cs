using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Common.GenerateCodeForProduct;

public static class clsGenerateCodeForProductService
{
    public static ResultDto<ResultGetGenerateCodeForProductInsertDto> GetnerateCode(IDataBaseContext _context, RequestGetGenerateCodeForProductInsertDto request)
    {
        string getCategoryCode = "";
        clsCategory? Category = _context.Categories.FirstOrDefault(c => c.ID == request.CategoryId);
        getCategoryCode = Category != null ? Category.Code : "";

        var getLastCode1 = _context.Products.Where(c => c.CategoryId == request.CategoryId).Select(item => new ProductsDto
        {
            Code = item.Code,
            dCode = decimal.Parse(item.Code),
        }).ToList();

        var getLastCode = getLastCode1.OrderByDescending(cc => cc.dCode).FirstOrDefault();
        if (getLastCode == null)
        {
            return new ResultDto<ResultGetGenerateCodeForProductInsertDto>()
            {
                IsSuccess = true,
                Message = "the code was return correctly",
                Data = new ResultGetGenerateCodeForProductInsertDto()
                {
                    Code = (getCategoryCode != "0" ? getCategoryCode + "0001" : "0001")
                }
            };
        }
        else
        {
            int intLengthCode = getLastCode.Code.Length - getCategoryCode.Length;
            if (intLengthCode > 0)
            {
                string strZero = "";
                for (int i = 0; i < intLengthCode; i++)
                {
                    strZero += "0";
                }
                string strNewCode = (long.Parse(getLastCode.Code.Substring(getLastCode.Code.Length - intLengthCode, intLengthCode)) + 1).ToString(strZero);
                return new ResultDto<ResultGetGenerateCodeForProductInsertDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForProductInsertDto()
                    {
                        Code = (getCategoryCode != "0" ? getCategoryCode + strNewCode : strNewCode)
                    }
                };
            }
            else
            {
                return new ResultDto<ResultGetGenerateCodeForProductInsertDto>()
                {
                    IsSuccess = false,
                    Message = "The code format is messed up",//فرمت کد بهم ریخته است
                    Data = new ResultGetGenerateCodeForProductInsertDto()
                };
            }
        }
    }
}
