using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Common.Constants;
using Accounting.Common.Function;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
public class GetAllSocialNumberWithCustomerPlaceInfoIdService: IGetAllSocialNumberWithCustomerPlaceInfoIdService
{
    private readonly IDataBaseContext _context;

    public GetAllSocialNumberWithCustomerPlaceInfoIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public async Task<ResultDto<List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdDto>>> GetAllSocialNumberWithCustomerPlaceInfoId(RequestGetAllSocialNumberWithCustomerPlaceInfoIdDto request)
    {
        var resultDto = new ResultDto<List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdDto>>();
        try
        {
            var getAllSocialNumber = await _context.ClsCustomerPlaceInfoSocialNumbers
                .Where(u => u.CustomerPlaceInfoId == request.CustomerPlaceInfoId)
                .OrderByDescending(o => o.InsertDateTime)
                .Include(b => b.CustomerPlaceInfo)
                .Include(c => c.SocialType)
                .ThenInclude(d => d.BaseInfoType)
                .ThenInclude(e => e.BaseInfos)
                .Select(item => new ResultGetAllSocialNumberWithCustomerPlaceInfoIdDto()
                {
                    CustomerPlaceInfoId = item.CustomerPlaceInfoId,
                    LinkId = item.ID,
                    Target = item.Target,//FunctionPublic.RemoveLeadingZeros(item.Target),
                    SocialLinkTypeId = item.TypeId,
                    InsertDate = FunctionPublic.ConvertToPersianDate(item.InsertDateTime),
                    IsDeleted = item.IsDeleted,
                    UpdateTime = FunctionPublic.ConvertToPersianDate(item.UpdateDateTime)
                }).ToListAsync();

            resultDto.Data = getAllSocialNumber;
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.ListMessageCorrectly;

        }
        catch (Exception e)
        {
            resultDto.Message = ConstantKeys.ListErrorMessageOccurred;
        }
        return resultDto;
    }
}
