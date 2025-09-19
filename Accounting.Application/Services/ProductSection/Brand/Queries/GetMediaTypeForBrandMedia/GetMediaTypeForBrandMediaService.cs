using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;

public class GetMediaTypeForBrandMediaService: IGetMediaTypeForBrandMediaService
{
    private IDataBaseContext _context;

    public GetMediaTypeForBrandMediaService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultMediaTypeForBrandMediaDto>> GetMediaTypeForBrandMedia()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "mediatype").Select(x => new ResultMediaTypeForBrandMediaDto()
        {
            Id = x.ID,
            Name = x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultMediaTypeForBrandMediaDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
           
    }
}