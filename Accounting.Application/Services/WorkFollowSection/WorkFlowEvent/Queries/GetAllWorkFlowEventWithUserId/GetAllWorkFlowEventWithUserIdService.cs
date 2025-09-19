using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Queries.GetAllWorkFlowEventWithUserId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Queries.GetAllWorkFlowEventWithUserId;

public class GetAllWorkFlowEventWithUserIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllWorkFlowEventWithUserIdService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public bool CheckIsUserInRole(Guid? RoleId)
    {
        List<clsUserInRole> lstUserInRole = _context.UserInRoles.Where(x => x.UserId == gCurrentUserId).ToList();
        bool blnUserInRole = lstUserInRole.Any(x => x.RoleId == RoleId);
        return blnUserInRole;
    }
    public ResultDto<List<ResultGetAllWorkFlowWithUserIdDto>> GetAllWorkFlowEventWithUserId()
    {
        List<WorkFlowWithUserIdDto> lstWorkFlowWithUserId = _context.WorkFollows.Select(item => new WorkFlowWithUserIdDto
        {
            Status = item.WorkFollowActiveDeActiveDates.Where(x => x.EndDate == null).FirstOrDefault().Status,
            lstWorkFlowLevelWithUserIds = item.WorkFollowLevels.Select(x => new WorkFlowLevelWithUserId
            {
                ReceiverTitle = x.ReceiverType == 1 ? "Role" : "User",
                Receiver = x.ReceiverType,
                UserId = x.UserReceiverId,
                RoleId = x.RoleReceiverId,
                Order = x.Order
            }).ToList(),
        }).Where(x => x.Status == true).ToList();

        List<ResultGetAllWorkFlowWithUserIdDto> lstWorkFlow = _context.WorkFollowEventStates.Where(x => x.Confirm == null)
            .Select(item => new ResultGetAllWorkFlowWithUserIdDto
            {
                Description = item.Description,
                Title = item.Title,
                WorkFlowLevelNum = item.WorkFollowLevelNum,
                WorkFlowName = item.WorkFollowEvent.WorkFollow.WorkFollowType.Name,
                WorkFlowTypeId = item.WorkFollowEvent.WorkFollow.WorkFollowTypeId
            }).ToList();


        List<WorkFlowLevelWithUserId> lstNewWorkFlowWithUserId = new List<WorkFlowLevelWithUserId>();
        if (lstWorkFlowWithUserId.Count != 0)
        {
            foreach (var item in lstWorkFlowWithUserId)
            {
                if (item.lstWorkFlowLevelWithUserIds.Count != 0)
                {
                    foreach (var item1 in item.lstWorkFlowLevelWithUserIds)
                    {
                        if (item1.Receiver == 1)
                        {
                            bool blnCheckIsUserInRole = CheckIsUserInRole(item1.RoleId);
                            if (blnCheckIsUserInRole)
                            {
                                WorkFlowLevelWithUserId workFlowLevelWithUserId = new WorkFlowLevelWithUserId
                                {
                                    Order = item1.Order,
                                    Receiver = item1.Receiver,
                                    ReceiverTitle = item1.ReceiverTitle,
                                    RoleId = item1.RoleId,
                                    UserId = item1.UserId
                                };
                                lstNewWorkFlowWithUserId.Add(workFlowLevelWithUserId);
                            }
                        }
                        else
                        {
                            if (item1.UserId == gCurrentUserId)
                            {
                                WorkFlowLevelWithUserId workFlowLevelWithUserId = new WorkFlowLevelWithUserId
                                {
                                    Order = item1.Order,
                                    Receiver = item1.Receiver,
                                    ReceiverTitle = item1.ReceiverTitle,
                                    RoleId = item1.RoleId,
                                    UserId = item1.UserId
                                };
                                lstNewWorkFlowWithUserId.Add(workFlowLevelWithUserId);
                            }
                        }
                    }
                }
            }
        }

        List<WorkFlowLevelWithUserId> lstNewNewWorkFlowWithUserId = new List<WorkFlowLevelWithUserId>();
        foreach (var item in lstNewWorkFlowWithUserId)
        {
            foreach (var WF in lstWorkFlow)
            {
                if (WF.WorkFlowLevelNum == item.Order)
                {
                    WorkFlowLevelWithUserId workFlowLevelWithUserId = new WorkFlowLevelWithUserId
                    {
                        Order = item.Order,
                        Receiver = item.Receiver,
                        ReceiverTitle = item.ReceiverTitle,
                        RoleId = item.RoleId,
                        UserId = item.UserId
                    };
                    lstNewNewWorkFlowWithUserId.Add(workFlowLevelWithUserId);
                    break;
                }
            }
        }

        string strMessage = ConstantKeys.ListMessageCorrectly; //"the list was return correct";
        return new ResultDto<List<ResultGetAllWorkFlowWithUserIdDto>>()
        {
            Data = lstWorkFlow,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstWorkFlow.Count
        };
    }
}