using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Forms;
using Accounting.Application.Services.Application.CustomerPlaceInfo;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Function;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.PlaceManagement;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber;
public class UpSertSocialNumberService: IUpSertSocialNumberService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;

    public UpSertSocialNumberService(IDataBaseContext context, DateTime now)
    {
        _context = context;
        _now = DateTime.Now;
    }
    public async Task<ResultDto<ResultUpSertSocialNumberDto>> UpSertSocialNumberAsync(InsertNewSocialNumberFrm request)
    {
        try
        {
            var resultDto = new ResultDto<ResultUpSertSocialNumberDto>();
            var getCustomerPlaceInfo = await _context.CustomerPlaceInfo
                .Include(i => i.CustomerPlaceInfoSocialNumber)
                .FirstOrDefaultAsync(c => c.ID == request.CustomerPlaceInfoId);
            if (getCustomerPlaceInfo == null)
            {
                resultDto.Message = "Customer Place Not Found";
                resultDto.Data = new ResultUpSertSocialNumberDto();
                return resultDto;
            }

            var getSocial = getCustomerPlaceInfo.CustomerPlaceInfoSocialNumber
                .FirstOrDefault(c => c.ID == request.LinkId);
            ResultUpSertSocialNumberDto resultUpSertOtherSocialNumberDto = new ResultUpSertSocialNumberDto();
            if (getSocial != null)
            {
                //getSocial.ID = request.LinkId;
                if (request.IsDeleted)
                {
                    getSocial.IsDeleted = request.IsDeleted;
                    getSocial.RemoveDateTime = _now;
                }
                else
                {
                    getSocial.Target = request.Target;
                    getSocial.TypeId = request.SocialLinkTypeId;
                    getSocial.UpdateDateTime = _now;
                }
                
                await _context.SaveChangesAsync();

                var getSocialAfterUpdate = getCustomerPlaceInfo.CustomerPlaceInfoSocialNumber.FirstOrDefault(c => c.ID == request.LinkId);
                resultUpSertOtherSocialNumberDto.CustomerPlaceInfoId = getSocialAfterUpdate.CustomerPlaceInfoId;
                resultUpSertOtherSocialNumberDto.LinkId = getSocialAfterUpdate.ID;
                resultUpSertOtherSocialNumberDto.UpdateTime = FunctionPublic.ConvertToPersianDate(getSocialAfterUpdate.UpdateDateTime);
                resultUpSertOtherSocialNumberDto.Target = getSocialAfterUpdate.Target; //FunctionPublic.RemoveLeadingZeros(getSocialAfterUpdate.Target);


                resultUpSertOtherSocialNumberDto.SocialLinkTypeId = getSocialAfterUpdate.TypeId;
                resultUpSertOtherSocialNumberDto.InsertDate = FunctionPublic.ConvertToPersianDate(getSocialAfterUpdate.InsertDateTime);
                resultUpSertOtherSocialNumberDto.IsDeleted = getSocialAfterUpdate.IsDeleted;
                

                resultDto.Data = resultUpSertOtherSocialNumberDto;
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.UpdateDoneSuccessfully;
            }
            else
            {
                clsCustomerPlaceInfoSocialNumber customerPlaceInfoSocial = new clsCustomerPlaceInfoSocialNumber()
                {
                    ID = request.LinkId,
                    CustomerPlaceInfoId = request.CustomerPlaceInfoId,
                    Target = request.Target,
                    TypeId = request.SocialLinkTypeId,
                    InsertDateTime = _now,
                    Number = ""
                };
                _context.ClsCustomerPlaceInfoSocialNumbers.Add(customerPlaceInfoSocial);
                await _context.SaveChangesAsync();

                var getSocialAfterInsert = getCustomerPlaceInfo.CustomerPlaceInfoSocialNumber.FirstOrDefault(c => c.ID == request.LinkId);
                resultUpSertOtherSocialNumberDto.CustomerPlaceInfoId = getSocialAfterInsert.CustomerPlaceInfoId;
                resultUpSertOtherSocialNumberDto.LinkId = getSocialAfterInsert.ID;
                resultUpSertOtherSocialNumberDto.UpdateTime = FunctionPublic.ConvertToPersianDate(getSocialAfterInsert.UpdateDateTime);
                resultUpSertOtherSocialNumberDto.Target = getSocialAfterInsert.Target; //FunctionPublic.RemoveLeadingZeros(getSocialAfterInsert.Target);

                resultUpSertOtherSocialNumberDto.SocialLinkTypeId = getSocialAfterInsert.TypeId;
                resultUpSertOtherSocialNumberDto.InsertDate = FunctionPublic.ConvertToPersianDate(getSocialAfterInsert.InsertDateTime);
                resultUpSertOtherSocialNumberDto.IsDeleted = getSocialAfterInsert.IsDeleted;
                resultDto.Data = resultUpSertOtherSocialNumberDto;
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.InsertDoneSuccessfully;

            }
            return resultDto;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        
    }
}
