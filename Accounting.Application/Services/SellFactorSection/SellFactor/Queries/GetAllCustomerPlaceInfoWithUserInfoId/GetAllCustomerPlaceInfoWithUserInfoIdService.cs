using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;
public class GetAllCustomerPlaceInfoWithUserInfoIdService(IDataBaseContext context) : IGetAllCustomerPlaceInfoWithUserInfoIdService
{
    private readonly IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAllCustomerPlaceInfoWithUserInfoIdDto>> GetAllCustomerPlaceInfoWithUserInfoId(RequestGetAllCustomerPlaceInfoWithUserInfoIdDto request)
    {
        List<ResultGetAllCustomerPlaceInfoWithUserInfoIdDto> result = _context.CustomerPlaceInfo
            .Where(i => i.UserInfoId == request.UserInfoId).Select(item => new ResultGetAllCustomerPlaceInfoWithUserInfoIdDto()
            {
                Id = item.ID,
                Name = item.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllCustomerPlaceInfoWithUserInfoIdDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"the list was return correctly",
            Data = result
        };
    }
}
