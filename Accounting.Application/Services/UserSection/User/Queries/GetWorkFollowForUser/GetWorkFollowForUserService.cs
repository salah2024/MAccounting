using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetWorkFollowForUser;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;

public class GetWorkFollowForUserService : IGetWorkFollowForUserService
{
    private readonly IDataBaseContext _context;
    public GetWorkFollowForUserService(IDataBaseContext context)
    {
        _context = context;
    }

    //private List<CheckConfirmLevelWorkFollowLevelsForUserTempDto> 
    //    CheckConfirmLevel(List<WorkFollowLevelsForUserTempDto> lstLevels, List<WorkFollowEventStateForUserTempDto> lstEventState)
    //{
    //    List<CheckConfirmLevelWorkFollowLevelsForUserTempDto> lst = new List<CheckConfirmLevelWorkFollowLevelsForUserTempDto>();
    //    foreach (var item in lstLevels)
    //    {
    //        bool blnFind = false;
    //        foreach (var item1 in lstEventState)
    //        {
    //            if (item.Order == item1.Level)
    //            {
    //                blnFind = true;
    //                lst.Add(new CheckConfirmLevelWorkFollowLevelsForUserTempDto
    //                {
    //                    Level = item.Order,
    //                    Confirm = item1.Confirm,
    //                    NextLevel = item1.NextLevel,
    //                    RoleReceiverId = item.RoleReceiverId,
    //                    UserReceiverId = item.UserReceiverId,
    //                });
    //                break;
    //            }
    //        }
    //        if (!blnFind)
    //        {
    //            lst.Add(new CheckConfirmLevelWorkFollowLevelsForUserTempDto
    //            {
    //                Level = item.Order,
    //                Confirm = null,
    //                NextLevel = null,
    //                RoleReceiverId = item.RoleReceiverId,
    //                UserReceiverId = item.UserReceiverId,
    //            });
    //        }
    //    }
    //    return lst;
    //}

    public ResultDto<List<ResultWorkFollowForUserDto>> GetWorkFollowForUser(RequestWorkFollowForUserDto Request)
    {
        List<WorkFollowsForUserDto> workFollowsForUser = new List<WorkFollowsForUserDto>();
        List<WorkFollowsForUserDto> lstWorkFollowsForUser = _context.WorkFollows
            .Where(x => x.WorkFollowActiveDeActiveDates.Where(xx => xx.EndDate == null && xx.Status == true)
                .FirstOrDefault().WorkFollowId == x.ID).Select(item => new WorkFollowsForUserDto
                {
                    WorkFollowId = item.ID,
                    WorkFollowTypeName = item.WorkFollowType.Name,
                    lstWorkFollowLevels = item.WorkFollowLevels.Select(WFL => new WorkFollowLevelsForUserTempDto
                    {
                        RoleReceiverId = WFL.RoleReceiverId,
                        UserReceiverId = WFL.UserReceiverId,
                        Order = WFL.Order
                    }).ToList()
                }).ToList();
        var UserRoles = _context.UserInRoles.Where(x => x.UserId == Request.UserId).ToList();
        foreach (var WFFU in lstWorkFollowsForUser)
        {
            foreach (var Level in WFFU.lstWorkFollowLevels)
            {
                foreach (var item in UserRoles)
                {
                    if (Level.RoleReceiverId != null)
                    {
                        if (item.RoleId == Level.RoleReceiverId)
                        {
                            workFollowsForUser.Add(new WorkFollowsForUserDto
                            {
                                WorkFollowId = WFFU.WorkFollowId,
                                WorkFollowTypeName = WFFU.WorkFollowTypeName,
                                lstWorkFollowLevels = WFFU.lstWorkFollowLevels
                            });
                        }
                    }
                    else
                    {
                        if (Request.UserId == Level.UserReceiverId)
                        {
                            workFollowsForUser.Add(new WorkFollowsForUserDto
                            {
                                WorkFollowId = WFFU.WorkFollowId,
                                WorkFollowTypeName = WFFU.WorkFollowTypeName,
                                lstWorkFollowLevels = WFFU.lstWorkFollowLevels
                            });
                        }
                    }
                }
            }
        }
        var lstWorkFollowEventStates = _context.WorkFollowEventStates
            .Where(x => x.Confirm == false).Select(item => new WorkFollowEventStatesForUserDto
            {
                Id=item.ID,
                LevelNum = item.WorkFollowLevelNum,
                WorkFollowId = item.WorkFollowEvent.WorkFollowId,
                RecordId = item.WorkFollowEvent.RecordId,
                Title = item.Title,
                Description = item.Description
            }).ToList();

        List<ResultWorkFollowForUserDto> result = new List<ResultWorkFollowForUserDto>();
        foreach (var item in lstWorkFollowEventStates)
        {
            foreach (var WFFU in workFollowsForUser)
            {
                result.Add(new ResultWorkFollowForUserDto
                {
                    WorkFollowEventStateId=item.Id,
                    WorkFollowId = WFFU.WorkFollowId,
                    WorkFollowTypeName = WFFU.WorkFollowTypeName,
                    RecordId = item.RecordId,
                    Title = item.Title,
                    Description = item.Description,
                });
            }
        }
        return new ResultDto<List<ResultWorkFollowForUserDto>>
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = result,
            ListCount = 0
        };
    }
}