using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;
using Accounting.Application.Services.Common.GenerateCodeForProduct;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;

public class GetGenerateCodeForProductInsertService(IDataBaseContext context) : IGetGenerateCodeForProductInsertService
{
    private readonly IDataBaseContext _context = context;
    public ResultDto<ResultGetGenerateCodeForProductInsertDto> GetGenerateCodeForProductInsert(RequestGetGenerateCodeForProductInsertDto request)
    {
        return clsGenerateCodeForProductService.GetnerateCode(_context, request);
    }
}
