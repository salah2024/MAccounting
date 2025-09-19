using Accounting.Application.Interface.Application.Users.Commands.UpSertSocialNumber;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.UserManager;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Users.Commands.UpSertSocialNumber;

public class UpSertSocialNumberService: IUpSertSocialNumberService
{
    private readonly IDataBaseContext _context;

    public UpSertSocialNumberService(IDataBaseContext context)
    {
            _context = context;
        }
    public async Task<ResultDto<List<ResultUpSertSocialNumberDto>>> UpSertSocialNumbersAsync(List<RequestUpSertSocialNumberDto> request)
    {
            var resultDto = new ResultDto<List<ResultUpSertSocialNumberDto>>();
            List<ResultUpSertSocialNumberDto> lstResultUpSertSocialNumber = new List<ResultUpSertSocialNumberDto>();
            bool isExistUser = false;
            try
            {
                foreach (var item in request)
                {
                    ResultUpSertSocialNumberDto resultUpSertSocialNumber =new ResultUpSertSocialNumberDto();
                    isExistUser = _context.Users.Any(u => u.Id == item.UserInfoId);
                    if (!isExistUser)
                    {
                        resultDto.Message = "User not found";
                        return resultDto;
                    }
                    var getUserInfo = _context.Users.Include(us => us.UserInfoSocialNumbers).FirstOrDefault(u => u.Id == item.UserInfoId);
                    var getUserSocialMedia = getUserInfo.UserInfoSocialNumbers.FirstOrDefault(u => u.ID == item.UserSocialMediaId);
                    if (getUserSocialMedia == null)
                    {
                        clsUserInfoSocialNumber userInfoSocialNumber = new clsUserInfoSocialNumber()
                        {
                            ID = item.UserSocialMediaId,
                            Number = item.MobileNumber,
                            TypeId = item.TypeId,
                            UserInfoId = item.UserInfoId,
                            InsertDateTime = DateTime.Now,
                        };
                        _context.UserInfoSocialNumbers.Add(userInfoSocialNumber);
                        resultUpSertSocialNumber.UserInfoId = item.UserInfoId;
                        resultUpSertSocialNumber.SocialMediaId = item.UserSocialMediaId;
                        resultUpSertSocialNumber.TypeId = item.TypeId;
                        resultUpSertSocialNumber.Type = Type.Insert;
                        resultUpSertSocialNumber.Message = "insert was done correctly";
                        lstResultUpSertSocialNumber.Add(resultUpSertSocialNumber);
                        resultDto.Data = lstResultUpSertSocialNumber;
                    }
                    else 
                    {
                        getUserSocialMedia.Number = item.MobileNumber;
                        getUserSocialMedia.TypeId = item.TypeId;
                        resultUpSertSocialNumber.UserInfoId = item.UserInfoId;
                        resultUpSertSocialNumber.SocialMediaId = item.UserSocialMediaId;
                        resultUpSertSocialNumber.TypeId = item.TypeId;
                        resultUpSertSocialNumber.Type = Type.Update;
                        resultUpSertSocialNumber.Message = "update was done correctly";
                        lstResultUpSertSocialNumber.Add(resultUpSertSocialNumber);
                        resultDto.Data = lstResultUpSertSocialNumber;
                    }
                }
            }
            catch (Exception e)
            {
                resultDto.Message = "An error occurred while Inserting Or Updating";
                resultDto.Data = new List<ResultUpSertSocialNumberDto>();
                return resultDto;
            }
            await _context.SaveChangesAsync();
            resultDto.IsSuccess = true;
            return resultDto;
        }
}