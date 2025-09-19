using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;

public class GetAllOtherCallNumberWithCustomerPlaceInfoIdsService(IDataBaseContext context)
    : IGetAllOtherCallNumberWithCustomerPlaceInfoIdsService
{
    private IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto>> GetAllOtherCallNumberWithCustomerPlaceInfoIds(List<RequestGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto> lstRequest)
    {
        var ids = lstRequest.Select(c => c.OtherCallNumberId).ToList();
        var resultDto = new ResultDto<List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto>>();
        List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto> lstAllOtherCallNumberWithCustomerPlaceInfoIds = new List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto>();
            var getAllOtherCallNumber = _context.CustomerPlaceInfoOtherCallNumbers
                .Where(u => ids.Contains(u.ID))
                .Include(b => b.CustomerPlaceInfo)
                .Include(c => c.Post)
                .ThenInclude(d => d.BaseInfoType)
                .ThenInclude(e => e.BaseInfos)
                .Select(item => new ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto()
                {
                    CustomerPlaceInfoId = item.CustomerPlaceInfoId,
                    OtherCallNumberId = item.ID,
                    FullName = item.Name,
                    MobileNumber = FunctionPublic.RemoveLeadingZeros(item.Number),
                    PostId = item.PostId,
                    InsertDate = FunctionPublic.ConvertToPersianDate(item.InsertDateTime),
                    IsDeleted = item.IsDeleted,
                    UpdateTime = FunctionPublic.ConvertToPersianDate(item.UpdateDateTime)
                }).ToList();

            resultDto.Data = getAllOtherCallNumber;
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.ListMessageCorrectly;

        return resultDto;
    }
}