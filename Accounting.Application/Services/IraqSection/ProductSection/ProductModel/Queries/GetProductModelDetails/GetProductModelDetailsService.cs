using Accounting.Application.Interface.IraqSection.ProductSection.ProductModel.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetProductModelDetails;

public class GetProductModelDetailsService(IDataBaseContext context) : IGetProductModelDetailsService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<ResultGetProductModelDetailsDto>> ExecuteAsync(RequestGetProductModelDetailsDto request)
    {
        var result = await _context.ProductModels.Where(x => x.ID == request.Id)
            .Select(x => new ResultGetProductModelDetailsDto
            {
                Description = x.ProductModelTranslates.Where(pmt=>pmt.LanguageId == request.LanguageId)
                    .Select(pmt=>pmt.Description)
                    .FirstOrDefault() ?? x.Description
            }).FirstOrDefaultAsync();

        return new ResultDto<ResultGetProductModelDetailsDto>()
        {
            IsSuccess = result != null,
            Data = result
        };
    }
}