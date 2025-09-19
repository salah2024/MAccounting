using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetMaxMinOrderPointForSHWithPMSHId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetMaxMinOrderPointForSHWithPMSHId;

public class GetMaxMinOrderPointForSHWithPMSHIdService : IGetMaxMinOrderPointForSHWithPMSHIdService
{
    private readonly IDataBaseContext _context;
    public GetMaxMinOrderPointForSHWithPMSHIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultMaxMinOrderPointForSHDto> GetMaxMinOrderPointForSHWithPMSHId(RequestMaxMinOrderPointForSHDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var MaxMinOrderPoint =
            _context.ProductModelStorehouseMaxMinAndOrderPoints
                .Where(x => x.ProductModelStorehouseId == Request.ProductModelStorehouseId && x.IsActive == true)
                .Select(p => new ResultMaxMinOrderPointForSHDto
                {
                    MaxValue = p.MaxValue,
                    MinValue = p.MinValue,
                    OrderPointValue = p.OrderPointValue,
                    UnitId = p.UnitId
                }).FirstOrDefault();

        string strMessage = "The data was returned correctly";
        return new ResultDto<ResultMaxMinOrderPointForSHDto>()
        {
            Data = MaxMinOrderPoint,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}
