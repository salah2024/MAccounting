using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Commands.DeleteCategory;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Commands.DeleteCategory;

public class DeleteCategoryService:IDeleteCategoryService
{
    private IDataBaseContext _context;
    private IAppLogService   _appLogService;

    public DeleteCategoryService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteCategory(RequestDeleteCategoryDto request)
    {
        try
        {
            var Category = _context.Categories.FirstOrDefault(c => c.ID == request.Id);
            if (Category != null)
            {
                var checkHasChild = _context.Categories.Any(c => c.ParentId == Category.ID);
                if (!checkHasChild)
                {
                    var checkCategoryInProduct =
                        _context.Products.Any(a => a.CategoryId == request.Id && a.IsDeleted == false);

                    if (!checkCategoryInProduct)
                    {
                        Category.IsDeleted = true;
                        Category.RemoveDateTime = DateTime.Now;
                        _context.SaveChanges();
                        return new ResultDto()
                        {
                            IsSuccess = true,
                            Message = "Delete was successful"
                        };
                    }
                    else
                    {
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = "category Used In product deletion is not possible"
                        };
                    }
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "category has child deletion is not possible"
                    };
                }
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "No record found"
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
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
                Message = strMessage
            };
        }

    }
}