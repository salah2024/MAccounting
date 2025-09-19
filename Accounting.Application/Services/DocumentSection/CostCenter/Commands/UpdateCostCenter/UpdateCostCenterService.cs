using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Forms;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.CostCenter;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.UpdateCostCenter;

public class UpdateCostCenterService : IUpdateCostCenterService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly Guid _userId;

    public UpdateCostCenterService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        _now = dateTimeService.GetDateTimeNow();
    }
    public ResultDto UpdateCostCenter(UpdateCostCenterFrm reqFrm)
    {
        var result = _context.CostCenters.FirstOrDefault(c => c.ID == reqFrm.Id);
        if (result != null)
        {
            clsCostCenterHistory costCenterHistory = new clsCostCenterHistory
            {
                CostCenterId = result.ID,
                Name = result.Name,
                Description = result.Description,
                Code = result.Code,
                ParentId = result.ParentId,
                review = result.Review,
                InsertDateTime = _now,
                CreatorId = _userId
            };

            if (result.Code == reqFrm.Code)
            {
                _context.CostCenterHistories.Add(costCenterHistory);

                result.Name = reqFrm.Name;
                result.Description = reqFrm.Description;
                result.UpdateDateTime = _now;
                result.UpdaterId = _userId;
                result.Review += 1;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = ConstantKeys.UpdateDoneSuccessfully //"Update was successful"
                };
            }
            else
            {
                var checkHasChild = _context.CostCenters.Any(x => x.ParentId == reqFrm.Id);
                if (checkHasChild)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "can not change code,the item has child"
                    };
                }
                else
                {
                    var checkHasDuplicateCode = _context.CostCenters.Any(x => x.Code == reqFrm.Code);
                    if (checkHasDuplicateCode)
                    {
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = "can not change code,the code was douplicate"
                        };
                    }
                    else
                    {
                        _context.CostCenterHistories.Add(costCenterHistory);

                        result.Name = reqFrm.Name;
                        result.Description = reqFrm.Description;
                        result.Code = reqFrm.Code;
                        result.Review += 1;
                        result.UpdateDateTime = _now;
                        result.UpdaterId = _userId;
                        _context.SaveChanges();
                        return new ResultDto()
                        {
                            IsSuccess = true,
                            Message = ConstantKeys.UpdateDoneSuccessfully //"Update was successful"
                        };
                    }
                }
            }
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound //"The record was not found"
            };
        }
    }
}