using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.CheckUserRegisterRemainStep;
using Accounting.Application.Services.UserSection.User.Queries.CheckUserRegisterStepNum;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.PlaceManagement;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.UserSection.User.Queries.CheckUserRegisterRemainStep;

public class CheckUserRegisterRemainStepService : ICheckUserRegisterRemainStepService
{
    private readonly IDataBaseContext _context;
    public CheckUserRegisterRemainStepService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultUserRegisterRemainStepDto>> CheckUserRegisterRemainStep(RequestCheckUserRegisterRemainStepDto Request)
    {
        int intListCount = 0;
        List<ResultUserRegisterRemainStepDto> lstUserRegisterRemainStep = new List<ResultUserRegisterRemainStepDto>();
        clsUserInfo UserInfo = _context.Users.FirstOrDefault(x => x.Id == Request.UserInfoId);
        if (UserInfo != null)
        {
            List<clsUserInRole> lstUserInRole = _context.UserInRoles.Where(x => x.UserId == Request.UserInfoId).ToList();
            if (lstUserInRole.Count == 0)
            {
                intListCount++;
                lstUserRegisterRemainStep.Add(new ResultUserRegisterRemainStepDto
                {
                    StepName = "Role"
                });
            }
            List<clsUserInfoGuilds> lstUserInfoGuilds = _context.UserInfoGuildses.Where(x => x.UserInfoId == Request.UserInfoId).ToList();
            if (lstUserInfoGuilds.Count == 0)
            {
                intListCount++;
                lstUserRegisterRemainStep.Add(new ResultUserRegisterRemainStepDto
                {
                    StepName = "Guild"
                });
            }
            List<clsCustomerPlaceInfo> lstCustomerPlaceInfo = _context.CustomerPlaceInfo.Where(x => x.UserInfoId == Request.UserInfoId).ToList();
            if (lstCustomerPlaceInfo.Count == 0)
            {
                intListCount++;
                lstUserRegisterRemainStep.Add(new ResultUserRegisterRemainStepDto
                {
                    StepName = "Palce"
                });
            }
        }
        else
        {
            return new ResultDto<List<ResultUserRegisterRemainStepDto>>
            {
                IsSuccess = false,
                Message = "The user not be found",
                Data = new List<ResultUserRegisterRemainStepDto>(),
                ListCount = 0
            };
        }

        string strMessage = "The list was returned correctly";

        return new ResultDto<List<ResultUserRegisterRemainStepDto>>
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstUserRegisterRemainStep,
            ListCount = intListCount
        };
    }
}