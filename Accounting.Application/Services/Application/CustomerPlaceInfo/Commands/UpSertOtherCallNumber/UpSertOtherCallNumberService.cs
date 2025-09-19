using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Function;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;

public class UpSertOtherCallNumberService: IUpSertOtherCallNumberService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly IHttpContextAccessor _httpContextAccessor;
    

    public UpSertOtherCallNumberService(IDataBaseContext context, IDateTimeService now, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _now = now.GetDateTimeNow();
        
    }
    public async Task<ResultDto<ResultUpSertOtherCallNumberDto>> UpSertOtherCallNumberAsync(RequestUpSertOtherCallNumberDto request)
    {
        var creatorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var resultDto = new ResultDto<ResultUpSertOtherCallNumberDto>();
        var getCustomerPlaceInfo = await _context.CustomerPlaceInfo
            .Include(i=>i.CustomerPlaceInfoOtherCallNumberses)
            .FirstOrDefaultAsync(c => c.ID == request.CustomerPlaceInfoId);

        if (getCustomerPlaceInfo == null)
        {
            resultDto.Message = "Customer Place Not Found";
            resultDto.Data = new ResultUpSertOtherCallNumberDto();
            return resultDto;
        }
        
        var getPersonnel = getCustomerPlaceInfo.CustomerPlaceInfoOtherCallNumberses.FirstOrDefault(c => c.ID == request.OtherCallNumberId);

        ResultUpSertOtherCallNumberDto resultUpSertOtherCallNumberDto = new ResultUpSertOtherCallNumberDto();
        if (getPersonnel!= null)
        {
            if (request.IsDeleted)
            {
                getPersonnel.IsDeleted = request.IsDeleted;
                getPersonnel.RemoveDateTime = _now;
            }
            else
            {
                getPersonnel.Name = request.FullName;
                getPersonnel.Number = request.MobileNumber;
                getPersonnel.PostId = request.PostId;
                getPersonnel.UpdateDateTime = _now;
            }
            await _context.SaveChangesAsync();
            var resultUpdatePersonnel = getCustomerPlaceInfo.CustomerPlaceInfoOtherCallNumberses.FirstOrDefault(c => c.ID == request.OtherCallNumberId);
           
            resultUpSertOtherCallNumberDto.CustomerPlaceInfoId = resultUpdatePersonnel.CustomerPlaceInfoId;
            resultUpSertOtherCallNumberDto.PostId = resultUpdatePersonnel.PostId;
            resultUpSertOtherCallNumberDto.UpdateTime = FunctionPublic.ConvertToPersianDate(resultUpdatePersonnel.UpdateDateTime);
            resultUpSertOtherCallNumberDto.FullName = resultUpdatePersonnel.Name;
            resultUpSertOtherCallNumberDto.MobileNumber = resultUpdatePersonnel.Number;// FunctionPublic.RemoveLeadingZeros(resultUpdatePersonnel.Number);
            resultUpSertOtherCallNumberDto.OtherCallNumberId = resultUpdatePersonnel.ID;
            resultUpSertOtherCallNumberDto.InsertDate = FunctionPublic.ConvertToPersianDate(resultUpdatePersonnel.InsertDateTime);
            resultUpSertOtherCallNumberDto.IsDeleted = resultUpdatePersonnel.IsDeleted;
            resultDto.Data = resultUpSertOtherCallNumberDto;
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.UpdateDoneSuccessfully;

           
        }
        else
        {
            clsCustomerPlaceInfoOtherCallNumbers otherCallNumbers =
                new clsCustomerPlaceInfoOtherCallNumbers()
                {
                    ID = request.OtherCallNumberId,
                    CustomerPlaceInfoId = request.CustomerPlaceInfoId,
                    Name = request.FullName,
                    PostId = request.PostId,
                    Number = request.MobileNumber,
                    InsertDateTime = _now,
                    CreatorId = creatorId
                };
            
            _context.CustomerPlaceInfoOtherCallNumbers.Add(otherCallNumbers);
            await _context.SaveChangesAsync();
            var resultInsertPersonnel = getCustomerPlaceInfo.CustomerPlaceInfoOtherCallNumberses.FirstOrDefault(c => c.ID == request.OtherCallNumberId);
            resultUpSertOtherCallNumberDto.CustomerPlaceInfoId = resultInsertPersonnel.CustomerPlaceInfoId;
            resultUpSertOtherCallNumberDto.PostId = resultInsertPersonnel.PostId;
            resultUpSertOtherCallNumberDto.FullName = resultInsertPersonnel.Name;
            resultUpSertOtherCallNumberDto.MobileNumber = resultInsertPersonnel.Number;// FunctionPublic.RemoveLeadingZeros(resultInsertPersonnel.Number);
            resultUpSertOtherCallNumberDto.OtherCallNumberId = resultInsertPersonnel.ID;
            resultUpSertOtherCallNumberDto.InsertDate = FunctionPublic.ConvertToPersianDate(resultInsertPersonnel.InsertDateTime);
            resultDto.Data = resultUpSertOtherCallNumberDto;
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.InsertDoneSuccessfully;

        }
        return resultDto;
    }
}