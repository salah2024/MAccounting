using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.DeleteVisitorTarget;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Commons.Enums;
using Accounting.Domain.Entities.Target;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Commands.DeleteVisitorTarget;

public class DeleteVisitorTargetService : IDeleteVisitorTargetService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly IApplicationUserManager _userManager;
    private readonly IMapper _mapper;

    public DeleteVisitorTargetService(
        IDataBaseContext context,
        IDateTimeService dateTimeService,
        IApplicationUserManager userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
        _now = dateTimeService.GetDateTimeNow();
    }

    /// <summary>
    /// سرویس حذف تارگت ویزیتور
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<ResultDto> ExecuteAsync(Guid id)
    {
        var result = new ResultDto();

        var visitorTarget = await _context.VisitorTargets
            .Include(x => x.Products)
            .ThenInclude(x => x.TargetDetails)
            .SingleOrDefaultAsync(x => x.Id == id);

        // اگر تارگت ویزیتور پیدا نشد
        if (visitorTarget is null)
        {
            result.Message = ConstantKeys.RecordNotFound;
            return result;
        }

        var userId = _userManager.GetLoggedInUserId();

        // Remove visitor target
        visitorTarget.IsDeleted = true;
        visitorTarget.RemoveDateTime = _now;
        visitorTarget.DeleterId = userId;

        // Add "delete history" for visitor target
        _context.VisitorTargetHistories.Add(new clsVisitorTargetHistory
        {
            VisitorTargetId = visitorTarget.Id,
            InsertDateTime = _now,
            CreatorId = userId,
            OperationType = HistoryOperationType.Delete
        });

        // Remove visitor target products
        foreach (var visitorTargetProduct in visitorTarget.Products)
        {
            visitorTargetProduct.IsDeleted = true;
            visitorTargetProduct.RemoveDateTime = _now;
            visitorTargetProduct.DeleterId = userId;

            // Add "delete history" for visitor target product
            _context.VisitorTargetProductHistories.Add(new clsVisitorTargetProductHistory
            {
                VisitorTargetProductId = visitorTargetProduct.Id,
                InsertDateTime = _now,
                CreatorId = userId,
                OperationType = HistoryOperationType.Delete
            });

            // Remove visitor target details
            foreach (var visitorTargetDetail in visitorTargetProduct.TargetDetails)
            {
                visitorTargetDetail.IsDeleted = true;
                visitorTargetDetail.RemoveDateTime = _now;
                visitorTargetDetail.DeleterId = userId;
            }
        }

        await _context.SaveChangesAsync();

        result.IsSuccess = true;
        result.Message = ConstantKeys.DeleteDoneSuccessfully;
        return result;
    }
}