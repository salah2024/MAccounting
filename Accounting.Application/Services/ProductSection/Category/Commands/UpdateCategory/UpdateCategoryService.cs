using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategory;
using Accounting.Application.Services.ProductSection.Category.Forms.UpdateCategory;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Category.Commands.UpdateCategory;
public class UpdateCategoryService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IUpdateCategoryService
{
    private IDataBaseContext _context = context;
    private DateTime _now = dateTimeService.GetDateTimeNow();
    private Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public ResultDto UpdateCategory(UpdateCategoryFrm reqFrm)
    {
        var result = _context.Categories.FirstOrDefault(c => c.ID == reqFrm.Id);
        if (result != null)
        {
            if (result.Code == reqFrm.Code)
            {
                result.Name = reqFrm.Name;
                result.Description = reqFrm.Description;
                result.UpdaterId = _userId;
                result.UpdateDateTime = _now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = ConstantKeys.UpdateDoneSuccessfully //"Update was successful"
                };
            }
            else
            {
                var checkHasChild = _context.Categories.Any(x => x.ParentId == reqFrm.Id);
                if (checkHasChild)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = ConstantKeys.CanNotChangeCodeItemHasChild //"can not change code,the item has child"
                    };
                }
                else
                {
                    var checkHasDuplicateCode = _context.Categories.Any(x => x.Code == reqFrm.Code);
                    if (checkHasDuplicateCode)
                    {
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = ConstantKeys.CanNotChangeCode //"can not change code,the code was douplicate"
                        };
                    }
                    else
                    {
                        result.Name = reqFrm.Name;
                        result.Description = reqFrm.Description;
                        result.Code = reqFrm.Code;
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