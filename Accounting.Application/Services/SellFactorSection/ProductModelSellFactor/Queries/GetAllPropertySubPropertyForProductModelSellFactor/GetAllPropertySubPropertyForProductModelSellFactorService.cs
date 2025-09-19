using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllPropertySubPropertyForProductModelSellFactor;



public class GetAllPropertySubPropertyForProductModelSellFactorService//: IGetAllPropertySubPropertyForProductModelSellFactorService
{
    private readonly IDataBaseContext _context;
    public GetAllPropertySubPropertyForProductModelSellFactorService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllPropertySubPropertyForProductModelSellFactorTempDto>>
        GetAllPropertySubPropertyForProductModelSellFactor(RequestGetAllPropertySubPropertyForProductModelSellFactorDto Request)
    {
        //List<ResultGetAllPropertySubPropertyForProductModelSellFactorTempDto> Result =
        //    _context.Where(x => x.ProductModelId == Request.ProductModelId)
        //    .Select(item => new ResultGetAllPropertySubPropertyForProductModelSellFactorTempDto
        //    {
        //        Property = item.PropertySubProperty.Property.Name,
        //        SubProperty = item.PropertySubProperty.SubProperty.Name,
        //        PropertyId = item.PropertySubProperty.PropertyId,
        //        SubPropertyId = item.PropertySubProperty.SubPropertyId,
        //    }).ToList();

        //List<ResultGetAllPropertySubPropertyForProductModelSellFactorDto> lstResult = new List<ResultGetAllPropertySubPropertyForProductModelSellFactorDto>();

        //foreach (var item in Result)
        //{
        //    if (!lstResult.Exists(x=>x. item.PropertyId))
        //    {
        //        lstResult.Add(new ResultGetAllPropertySubPropertyForProductModelSellFactorDto
        //        {
        //            PropertyId=item.PropertyId,
        //        })
        //    }
        //}
        return new ResultDto<List<ResultGetAllPropertySubPropertyForProductModelSellFactorTempDto>>
        {
            IsSuccess = true,
            Data = null,
        };
    }
}

public class ResultGetAllPropertySubPropertyForProductModelSellFactorDto
{
    public string Property { get; set; }
    public Guid PropertyId { get; set; }
    public List<GetAllSubPropertyForProductModelSellFactorDto> lstSubProperties { get; set; }
}
public class GetAllSubPropertyForProductModelSellFactorDto
{
    public string SubProperty { get; set; }
    public Guid? SubPropertyId { get; set; }
}
public class ResultGetAllPropertySubPropertyForProductModelSellFactorTempDto
{
    public string Property { get; set; }
    public string SubProperty { get; set; }
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
}
public class RequestGetAllPropertySubPropertyForProductModelSellFactorDto
{
    public Guid ProductModelId { get; set; }
}