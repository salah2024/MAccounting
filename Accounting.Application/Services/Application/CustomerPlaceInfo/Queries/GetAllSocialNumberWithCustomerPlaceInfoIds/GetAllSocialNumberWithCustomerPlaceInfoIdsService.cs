using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Constants;
using Accounting.Common.Function;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
public class GetAllSocialNumberWithCustomerPlaceInfoIdsService(IDataBaseContext context): IGetAllSocialNumberWithCustomerPlaceInfoIdsService
{
    private IDataBaseContext _context= context;

    public async Task<ResultDto<List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdsDto>>> GetAllSocialNumberWithCustomerPlaceInfoIds(List<RequestGetAllSocialNumberWithCustomerPlaceInfoIdsDto> lstRequest)
    {
        var ids = lstRequest.Select(c => c.LinkId).ToList();
        var resultDto = new ResultDto<List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdsDto>>();
        List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdsDto> lsSocialNumberWithCustomerPlaceInfoIds = new List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdsDto>();
            var getAllSocialNumber = await _context.ClsCustomerPlaceInfoSocialNumbers
                .Where(u => ids.Contains(u.ID))
                .Include(b => b.CustomerPlaceInfo)
                .Include(c => c.SocialType)
                .ThenInclude(d => d.BaseInfoType)
                .ThenInclude(e => e.BaseInfos)
                .Select(item => new ResultGetAllSocialNumberWithCustomerPlaceInfoIdsDto()
                {

                    CustomerPlaceInfoId = item.CustomerPlaceInfoId,
                    LinkId = item.ID,
                    Target = FunctionPublic.RemoveLeadingZeros(item.Target),
                    SocialLinkTypeId = item.TypeId,
                    InsertDate = FunctionPublic.ConvertToPersianDate(item.InsertDateTime),
                    IsDeleted = item.IsDeleted,
                    UpdateTime = FunctionPublic.ConvertToPersianDate(item.UpdateDateTime)


                }).ToListAsync();
            resultDto.Data = getAllSocialNumber;
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.ListMessageCorrectly;

        return resultDto;
    }
}
