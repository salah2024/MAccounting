using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;
using Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;
using Accounting.Application.Services.DateTimeSection;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Services.WorkFollowSection.WorkFlow.Commands.WorkFlowConfirmReject;
using Accounting.Application.Services.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowConfirmReject;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.WorkFollow;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;

public class SellFactorReturnRejectService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : ISellFactorReturnRejectService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    public ResultDto SellFactorReturnReject(RequestSellFactorReturnRejectDto reqFrm)
    {
        clsSellFactorReturn? sellFactorReturn = _context.SellFactorReturns.FirstOrDefault(x => x.ID == reqFrm.SellFactorReturnId);
        if (sellFactorReturn != null)
        {
            ///برگشت از فروش رد میشود
            sellFactorReturn.Confirm = false;
            sellFactorReturn.UpdateDateTime = _now;
            sellFactorReturn.UpdaterId = _userId;


            //clsUserInfo currentUser = _context.Users.Where(x => x.Id == _userId).FirstOrDefault();
            //string UserFullName = currentUser.FirstName + " " + currentUser.LastName;

            //WorkFollowEventStateForConfirmRejectDto WFESCR = _context.WorkFollowEventStates.Include(x => x.WorkFollowEvent).Where(x => x.ID == reqFrm.workFlowEventStateId)
            //   .Select(item => new WorkFollowEventStateForConfirmRejectDto
            //   {
            //       RecordId = item.WorkFollowEvent.RecordId,
            //       WorkFlowId = item.WorkFollowEvent.WorkFollowId
            //   }).FirstOrDefault();

            //if (WFESCR == null)
            //{
            //    return new ResultDto
            //    {
            //        IsSuccess = false,
            //        Message = ConstantKeys.EventConfirm //"this event has been confirmed"
            //    };
            //}
            //var WorkFollow = _context.WorkFollows.Include(x => x.WorkFollowType).Where(x => x.ID == WFESCR.WorkFlowId)
            //    .Select(item => new WorkFlowEventForConfirmRejectDto
            //    {
            //        WorkFollowTypeName = item.WorkFollowType.Name
            //    }).FirstOrDefault();


            //List<clsWorkFollowLevel> lstWorkFollowLevels = _context.WorkFollowLevels.Where(x => x.WorkFollowId == WFESCR.WorkFlowId).OrderBy(x => x.Order).ToList();
            //clsWorkFollowEventState currentWorkFollowEventState = _context.WorkFollowEventStates.Where(x => x.ID == reqFrm.workFlowEventStateId).FirstOrDefault();

            //foreach (var item in lstWorkFollowLevels)
            //{
            //    if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
            //    {
            //        if (currentWorkFollowEventState.WorkFollowLevelNum - 1 < 0)
            //        {
            //            //فاکتور تایید نمیشود
            //            clsStoreHouseReceiptReturn StoreHouseReceiptReturn = _context.StoreHouseReceiptReturns.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
            //            StoreHouseReceiptReturn.Confirm = false;
            //            ///یک پیغام مبنی بر عدم تایید حواله به کاربر سازنده ارسال میگردد
            //        }
            //        if (currentWorkFollowEventState.WorkFollowLevelNum - 1 >= 0)
            //        {
            //            clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
            //            {
            //                Title = "New StoreHouseReceiptReturn",
            //                Description = " reject by " + UserFullName + ", because " + reqFrm.description,
            //                Confirm = null,
            //                WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
            //                WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum - 1,
            //                UserConfirmRejectId = null,
            //                CreatorId = _userId,
            //                InsertDateTime = _now
            //            };
            //            _context.WorkFollowEventStates.Add(workFollowEventState);
            //            break;
            //        }
            //    }
            //}


            _context.SaveChanges();

            string strMessage = ConstantKeys.ConfirmIsSuccess;// "Confirm is successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound
            };
        }
    }
}
