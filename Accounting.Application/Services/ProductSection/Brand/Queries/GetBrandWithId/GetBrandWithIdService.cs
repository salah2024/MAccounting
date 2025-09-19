using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandWithId;

public class GetBrandWithIdService : IGetBrandWithIdService
{
    private readonly IDataBaseContext _context;

    public GetBrandWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetBrandWithIdDto> GetBrandWithId(RequestBrandWithIdDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var qryBrand = _context.Brands.Where(x => x.ID == Request.BrandId)
            .Select(x => new ResultGetBrandWithIdDto()
            {
                Name = x.BrandTranslates.FirstOrDefault(b=>b.LanguageId == languageId)!=null?
                    x.BrandTranslates.FirstOrDefault(b=>b.LanguageId == languageId).Name:x.Name,
                Des = x.Des
            }).AsQueryable();
        if (qryBrand.Count() != 0)
        {
            ResultGetBrandWithIdDto ResultBrand = qryBrand.FirstOrDefault();
            return new ResultDto<ResultGetBrandWithIdDto>()
            {
                Data = ResultBrand,
                IsSuccess = true,
                Message = "The record found",
            };
        }
        else
        {
            return new ResultDto<ResultGetBrandWithIdDto>()
            {
                Data = new ResultGetBrandWithIdDto(),
                IsSuccess = false,
                Message = "The record was not found",
            };
        }
    }
}