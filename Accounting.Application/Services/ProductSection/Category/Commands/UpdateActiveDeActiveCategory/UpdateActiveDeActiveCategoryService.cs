using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;

public class UpdateActiveDeActiveCategoryService: IUpdateActiveDeActiveCategoryService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateActiveDeActiveCategoryService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public void UpdateActiveDeActiveCategoryAllChild(Guid CategoryId, bool ActiveDeActive)
    {
        clsCategory Category = _context.Categories.FirstOrDefault(c => c.ParentId == CategoryId);
        if (Category != null)
        {
            Category.IsActive = ActiveDeActive;
            UpdateActiveDeActiveCategoryAllChild(Category.ID, ActiveDeActive);
        }
    }
    public ResultDto UpdateActiveDeActiveCategory(UpdateActiveDeActiveCategoryFrm reqFrm)
    {
        try
        {
            clsCategory Category = _context.Categories.FirstOrDefault(c => c.ID == reqFrm.CategoryId);
            if (Category != null)
            {
                Category.IsActive = reqFrm.IsActive;
                UpdateActiveDeActiveCategoryAllChild(reqFrm.CategoryId, reqFrm.IsActive);
                _context.SaveChanges();
            }
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "the record update was successful"
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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