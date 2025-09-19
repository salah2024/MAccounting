using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.ActiveDeActiveWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.WorkFollow;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.ActiveDeActiveWorkFollow;

public class ActiveDeActiveWorkFollowService : IActiveDeActiveWorkFollowService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public ActiveDeActiveWorkFollowService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto WorkFollowActiveDeActiveDate(WorkFollowForActiveDeActiveFrm reqFrm)
    {
        try
        {
            string strMessage = "";
            var WorkFollowActiveDeActiveDate = _context.WorkFollowActiveDeActiveDates
                .Where(x => x.WorkFollowId == reqFrm.WorkFollowId && x.EndDate == null).FirstOrDefault();
            if (WorkFollowActiveDeActiveDate != null)
            {
                //گردش کار وجود دارد
                //بایستی غیر فعال شود
                if (WorkFollowActiveDeActiveDate.Status)
                {
                    strMessage = "the DeActivate was done correctly";
                    WorkFollowActiveDeActiveDate.Status = false;
                    WorkFollowActiveDeActiveDate.EndDate = DateTime.Now;
                    WorkFollowActiveDeActiveDate.UpdateDateTime = DateTime.Now;
                    //var GetActiveWorkFollow = _context.WorkFollows
                    //    .Select(item => new GetActiveWorkFollowDto
                    //    {
                    //        IsActive = _context.WorkFollowActiveDeActiveDates
                    //            .Where(x => x.EndDate == null && x.WorkFollowId == item.ID).FirstOrDefault().Status
                    //    }).ToList();
                    //bool blnCheck = false;
                    //foreach (var item in GetActiveWorkFollow)
                    //{
                    //    if (item.IsActive == true)
                    //    {
                    //        blnCheck = true;
                    //        break;
                    //    }
                    //}
                    //if (blnCheck)
                    //{
                    //    string strMessage1 = "Each workflow Type can only have one active workflow";
                    //    return new ResultDto()
                    //    {
                    //        IsSuccess = false,
                    //        Message = strMessage1,
                    //    };
                    //}
                }
                else
                {
                    strMessage = "the Activate was done correctly";
                    clsWorkFollowActiveDeActiveDate workFollowActiveDeActiveDate = new clsWorkFollowActiveDeActiveDate()
                    {
                        WorkFollowId = reqFrm.WorkFollowId,
                        Status = true,
                        StartDate = DateTime.Now
                    };
                    _context.WorkFollowActiveDeActiveDates.Add(workFollowActiveDeActiveDate);
                }
            }
            //گردش کار فعالی وجود ندارد
            //گردش کار جدید درج میگردد
            else if (WorkFollowActiveDeActiveDate == null)
            {
                strMessage = "the Activate was done correctly";
                clsWorkFollowActiveDeActiveDate workFollowActiveDeActiveDate = new clsWorkFollowActiveDeActiveDate()
                {
                    WorkFollowId = reqFrm.WorkFollowId,
                    Status = true,
                    StartDate = DateTime.Now
                };
                _context.WorkFollowActiveDeActiveDates.Add(workFollowActiveDeActiveDate);
            }
            _context.SaveChanges();

            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage,
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}