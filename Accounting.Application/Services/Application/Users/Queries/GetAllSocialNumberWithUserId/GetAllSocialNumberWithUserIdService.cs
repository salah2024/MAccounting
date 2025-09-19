using Accounting.Application.Interface.Application.Users.Queries.GetAllSocialNumberWithUserId;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.Application.Users.Queries.GetAllSocialNumberWithUserId;

public class GetAllSocialNumberWithUserIdService(IDataBaseContext context) : IGetAllSocialNumberWithUserIdService
{
    private readonly IDataBaseContext _context= context;

    public ResultDto<List<ResultGetAllSocialNumberWithUserIdDto>> GetAllSocialNumberWithUserId(
        List<RequestGetAllSocialNumberWithUserIdDto> lstRequest)
    {
        var resultDto = new ResultDto<List<ResultGetAllSocialNumberWithUserIdDto>>()
        {
            Data = new List<ResultGetAllSocialNumberWithUserIdDto>()
        };

        var userIds = lstRequest.Select(r => r.UserId).ToList();
        var users = _context.Users
            .Where(u => userIds.Contains(u.Id))
            .Include(c => c.UserInfoSocialNumbers)
            .ThenInclude(c => c.SocialType)
            .ThenInclude(c => c.BaseInfoType)
            .ThenInclude(c => c.BaseInfos)
            .ToList();

        if (users.Count == 0)
        {
            resultDto.Message = "User Not Found";
            return resultDto;
        }

        foreach (var item in users)
        {
            var socialNumbers = item.UserInfoSocialNumbers.Select(userInfoSocialNumber => new SocialNumberDto
            {
                SocialMediaId = userInfoSocialNumber.ID,
                TypeId = userInfoSocialNumber.TypeId,
                TypeName = userInfoSocialNumber.SocialType.BaseInfoType.BaseInfos
                    .FirstOrDefault(bi => bi.ID == userInfoSocialNumber.TypeId).Name
            }).ToList();

            var userDto = new ResultGetAllSocialNumberWithUserIdDto
            {
                UserInfoId = item.Id,
                SocialNumbers = socialNumbers
            };

            resultDto.Data.Add(userDto);

        }
        resultDto.IsSuccess = true;
        resultDto.Message = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return resultDto;
    }

}