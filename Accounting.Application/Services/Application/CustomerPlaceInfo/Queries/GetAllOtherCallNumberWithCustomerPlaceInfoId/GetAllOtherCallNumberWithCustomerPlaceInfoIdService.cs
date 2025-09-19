using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;

public class GetAllOtherCallNumberWithCustomerPlaceInfoIdService : IGetAllOtherCallNumberWithCustomerPlaceInfoIdService
{
    private readonly IDataBaseContext _context;
    public GetAllOtherCallNumberWithCustomerPlaceInfoIdService(IDataBaseContext context)
    {
            _context = context;
    }
    public async Task<ResultDto<List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdDto>>> GetAllOtherCallNumberWithCustomerPlaceInfoId(
        RequestGetAllOtherCallNumberWithCustomerPlaceInfoIdDto request)
    {
            var resultDto = new ResultDto<List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdDto>>();
            try
            {
                var getAllOtherCallNumber = await _context.CustomerPlaceInfoOtherCallNumbers
                    .Where(u => u.CustomerPlaceInfoId == request.CustomerPlaceInfoId)
                    .OrderByDescending(o=>o.InsertDateTime)
                    .Include(b => b.CustomerPlaceInfo)
                    .Include(c => c.Post)
                    .ThenInclude(d => d.BaseInfoType)
                    .ThenInclude(e => e.BaseInfos)
                    .Select(item => new ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdDto()
                    {
                        CustomerPlaceInfoId = item.CustomerPlaceInfoId,
                        OtherCallNumberId = item.ID,
                        FullName = item.Name,
                        MobileNumber = item.Number,//FunctionPublic.RemoveLeadingZeros(item.Number),
                        PostId = item.PostId,
                        //ConfirmedTime = FunctionPublic.ConvertToPersianDate(item.CustomerPlaceInfo.ConfirmTime),
                        InsertDate = FunctionPublic.ConvertToPersianDate(item.InsertDateTime),
                        //IsConfirmed = item.CustomerPlaceInfo.Confirm,
                        IsDeleted = item.IsDeleted,
                        UpdateTime = FunctionPublic.ConvertToPersianDate(item.UpdateDateTime)
                    }).ToListAsync();

                resultDto.Data = getAllOtherCallNumber;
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