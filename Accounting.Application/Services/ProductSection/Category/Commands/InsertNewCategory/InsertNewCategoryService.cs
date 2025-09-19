using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Commands.InsertNewCategory;
using Accounting.Application.Services.ProductSection.Category.Forms.InsertNewCategory;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Commands.InsertNewCategory;

public class InsertNewCategoryService: IInsertNewCategoryService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewCategoryService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewCategoryDto> InsertNewCategory(NewCategoryFrm reqFrm)
    {
        try
        {
            var checkExistCode = _context.Categories.Any(c => c.Code == reqFrm.Code);
            if (!checkExistCode)
            {
                var checkHasProductInCategory = _context.Products.Any(x => x.CategoryId == reqFrm.ParentId);
                if (!checkHasProductInCategory)
                {
                    clsCategory Category = new clsCategory()
                    {
                        Name = reqFrm.Name,
                        Description = reqFrm.Description,
                        ParentId = reqFrm.ParentId,
                        Code = reqFrm.Code,
                        IsActive = true

                    };
                    _context.Categories.Add(Category);
                    _context.SaveChanges();

                    return new ResultDto<ResultInsertNewCategoryDto>()
                    {
                        IsSuccess = true,
                        Message = "insert was done correctly",
                        Data = new ResultInsertNewCategoryDto()
                        {
                            Id = Category.ID
                        }
                    };
                }
                else
                {
                    return new ResultDto<ResultInsertNewCategoryDto>()
                    {
                        IsSuccess = false,
                        Message = "not possible to insert a subcategory,because the categeroy has products",
                        Data = new ResultInsertNewCategoryDto()
                    };
                }
            }
            else
            {
                return new ResultDto<ResultInsertNewCategoryDto>()
                {
                    IsSuccess = false,
                    Message = "code is duplicated",
                    Data = new ResultInsertNewCategoryDto()
                };
            }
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
            return new ResultDto<ResultInsertNewCategoryDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewCategoryDto()
            };
        }
    }
}