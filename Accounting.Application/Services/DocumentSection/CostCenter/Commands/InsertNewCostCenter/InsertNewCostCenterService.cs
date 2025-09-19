using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.InsertNewCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Forms;

using Accounting.Common.Dto;
using Accounting.Domain.Entities.Cost;
using Accounting.Common.Constants;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.InsertNewCostCenter;

public class InsertNewCostCenterService : IInsertNewCostCenterService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly Guid _userId;

    public InsertNewCostCenterService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _now = dateTimeService.GetDateTimeNow();
        _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    }

    public ResultDto<ResultInsertNewCostCenterDto> InsertNewCostCenter(NewCostCenterFrm reqFrm)
    {
        var checkExistCode = _context.CostCenters.Any(c => c.Code == reqFrm.Code);
        if (!checkExistCode)
        {
            if (reqFrm.ParentId == null)
            {
                ResultInsertNewCostCenterDto result = InsertCostCenter(reqFrm);
                return new ResultDto<ResultInsertNewCostCenterDto>()
                {
                    IsSuccess = true,
                    Message = ConstantKeys.InsertDoneSuccessfully, //"insert was Success",
                    Data = new ResultInsertNewCostCenterDto()
                    {
                        Id = result.Id
                    }
                };

            }
            else
            {
                var checkParentId = _context.CostCenters.Any(c => c.ID == reqFrm.ParentId);
                if (checkParentId)
                {
                    var checkUsedParentIdInDocumentDetailsCostCenter = _context.DocumentDetailsCostCenters.Any(d => d.CostCenterId == reqFrm.ParentId);
                    if (!checkUsedParentIdInDocumentDetailsCostCenter)
                    {
                        ResultInsertNewCostCenterDto result = InsertCostCenter(reqFrm);
                        return new ResultDto<ResultInsertNewCostCenterDto>()
                        {
                            IsSuccess = true,
                            Message = ConstantKeys.InsertDoneSuccessfully, //"insert was success",
                            Data = new ResultInsertNewCostCenterDto()
                            {
                                Id = result.Id
                            }
                        };
                    }
                    else
                    {
                        return new ResultDto<ResultInsertNewCostCenterDto>()
                        {
                            IsSuccess = false,
                            Message = "item parent used in Document Section",   
                            Data = new ResultInsertNewCostCenterDto()

                        };
                    }

                }
                else
                {
                    return new ResultDto<ResultInsertNewCostCenterDto>()
                    {
                        IsSuccess = false,
                        Message = "parent id is invalid",
                        Data = new ResultInsertNewCostCenterDto()

                    };
                }
            }
        }
        else
        {
            return new ResultDto<ResultInsertNewCostCenterDto>()
            {
                IsSuccess = false,
                Message = "code is duplicated",
                Data = new ResultInsertNewCostCenterDto()

            };
        }
    }

    private ResultInsertNewCostCenterDto InsertCostCenter(NewCostCenterFrm reqFrm)
    {
        clsCostCenter clsCostCenter = new clsCostCenter()
        {
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            ParentId = reqFrm.ParentId,
            Code = reqFrm.Code,
            Review=1,
            InsertDateTime = _now,
            CreatorId = _userId

        };
        _context.CostCenters.Add(clsCostCenter);
        _context.SaveChanges();
        return new ResultInsertNewCostCenterDto()
        {
            Id = clsCostCenter.ID
        };
    }

}