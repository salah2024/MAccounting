using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Category;
using Accounting.Application.Interface.ProductSection.Category.Commands.ArrangementAllCategoryCode;
using Accounting.Application.Interface.ProductSection.Category.Commands.DeleteCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.DeleteCategoryMedia;
using Accounting.Application.Interface.ProductSection.Category.Commands.GetAllCategoryMedia;
using Accounting.Application.Interface.ProductSection.Category.Commands.InsertCategoryMedia;
using Accounting.Application.Interface.ProductSection.Category.Commands.InsertNewCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategoryParent;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoriesForCombo;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoryForCombo;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryForDetails;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryMediaWithId;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryWithId;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetGenerateCodeForCategoryInsert;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetMediaTypeForCategoryMedia;
using Accounting.Application.Services.ProductSection.Category.Commands.ArrangementAllCategoryCode;
using Accounting.Application.Services.ProductSection.Category.Commands.DeleteCategory;
using Accounting.Application.Services.ProductSection.Category.Commands.DeleteCategoryMedia;
using Accounting.Application.Services.ProductSection.Category.Commands.InsertCategoryMedia;
using Accounting.Application.Services.ProductSection.Category.Commands.InsertNewCategory;
using Accounting.Application.Services.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;
using Accounting.Application.Services.ProductSection.Category.Commands.UpdateCategory;
using Accounting.Application.Services.ProductSection.Category.Commands.UpdateCategoryParent;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoriesForCombo;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryForCombo;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryMedia;
using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryForDetails;
using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryMediaWithId;
using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryWithId;
using Accounting.Application.Services.ProductSection.Category.Queries.GetGenerateCodeForCategoryInsert;
using Accounting.Application.Services.ProductSection.Category.Queries.GetMediaTypeForCategoryMedia;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.Category;

public class CategoryFacad : ICategoryFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public CategoryFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private IInsertNewCategoryService _insertNewCategoryService;
    public IInsertNewCategoryService insertNewCategoryService
    {
        get
        {
            return _insertNewCategoryService = _insertNewCategoryService ?? new InsertNewCategoryService(_context, _appLogService);
        }
    }

    private IUpdateCategoryService _updateCategoryService;
    public IUpdateCategoryService updateCategoryService
    {
        get
        {
            return _updateCategoryService = _updateCategoryService ?? new UpdateCategoryService(_context, _dateTimeService, _httpContextAccessor);
        }
    }

    private IUpdateCategoryParentService _updateCategoryParentService;
    public IUpdateCategoryParentService updateCategoryParentService
    {
        get
        {
            return _updateCategoryParentService = _updateCategoryParentService ?? new UpdateCategoryParentService(_context, _appLogService);
        }
    }

    private IUpdateActiveDeActiveCategoryService _updateActiveDeActiveCategoryService;
    public IUpdateActiveDeActiveCategoryService updateActiveDeActiveCategoryService
    {
        get
        {
            return _updateActiveDeActiveCategoryService = _updateActiveDeActiveCategoryService ?? new UpdateActiveDeActiveCategoryService(_context, _appLogService);
        }
    }


    private IDeleteCategoryService _deleteCategoryService;
    public IDeleteCategoryService deleteCategoryService
    {
        get
        {
            return _deleteCategoryService = _deleteCategoryService ?? new DeleteCategoryService(_context, _appLogService);
        }
    }

    private IGetAllCategoryService _getAllCategoryService;
    public IGetAllCategoryService getAllCategoryService
    {
        get
        {
            return _getAllCategoryService = _getAllCategoryService ?? new GetAllCategoryService(_context, _httpContextAccessor);
        }
    }

    private IGetCategoryForDetailsService _getCategoryForDetailsService;
    public IGetCategoryForDetailsService getCategoryForDetailsService
    {
        get
        {
            return _getCategoryForDetailsService = _getCategoryForDetailsService ?? new GetCategoryForDetailsService(_context, _appLogService);
        }
    }

    private IGetCategoryWithIdService _getCategoryWithIdService;
    public IGetCategoryWithIdService getCategoryWithIdService
    {
        get
        {
            return _getCategoryWithIdService = _getCategoryWithIdService ?? new GetCategoryWithIdService(_context, _appLogService);
        }
    }
    private IGetGenerateCodeForCategoryInsertService _getGenerateCodeForCategoryInsertService;
    public IGetGenerateCodeForCategoryInsertService getGenerateCodeForCategoryInsertService
    {
        get
        {
            return _getGenerateCodeForCategoryInsertService = _getGenerateCodeForCategoryInsertService ?? new GetGenerateCodeForCategoryInsertService(_context, _appLogService);
        }
    }
    private IInsertCategoryMediaService _insertCategoryMediaService;
    public IInsertCategoryMediaService insertCategoryMediaService
    {
        get
        {
            return _insertCategoryMediaService = _insertCategoryMediaService ?? new InsertCategoryMediaService(_context, _appLogService);
        }
    }

    private IDeleteCategoryMediaService _deleteCategoryMediaService;
    public IDeleteCategoryMediaService deleteCategoryMediaService
    {
        get
        {
            return _deleteCategoryMediaService = _deleteCategoryMediaService ?? new DeleteCategoryMediaService(_context, _appLogService);
        }
    }

    private IGetAllCategoryMediaService _getAllCategoryMediaService;
    public IGetAllCategoryMediaService getAllCategoryMediaService
    {
        get
        {
            return _getAllCategoryMediaService = _getAllCategoryMediaService ?? new GetAllCategoryMediaService(_context, _appLogService);
        }
    }

    private IGetMediaTypeForCategoryMediaService _getMediaTypeForCategoryMediaService;
    public IGetMediaTypeForCategoryMediaService getMediaTypeForCategoryMediaService
    {
        get
        {
            return _getMediaTypeForCategoryMediaService = _getMediaTypeForCategoryMediaService ?? new GetMediaTypeForCategoryMediaService(_context, _appLogService);
        }
    }

    private IGetCategoryMediaWithIdService _getCategoryMediaWithIdService;
    public IGetCategoryMediaWithIdService getCategoryMediaWithIdService
    {
        get
        {
            return _getCategoryMediaWithIdService = _getCategoryMediaWithIdService ?? new GetCategoryMediaWithIdService(_context, _appLogService);
        }
    }

    private IGetAllCategoryForComboService _getAllCategoryForComboService;
    public IGetAllCategoryForComboService getAllCategoryForComboService
    {
        get
        {
            return _getAllCategoryForComboService =
                _getAllCategoryForComboService ?? new GetAllCategoryForComboService(_context);
        }
    }

    private IArrangementAllCategoryCodeService _arrangementAllCategoryCodeService;
    public IArrangementAllCategoryCodeService arrangementAllCategoryCodeService
    {
        get
        {
            return _arrangementAllCategoryCodeService =
                _arrangementAllCategoryCodeService ?? new ArrangementAllCategoryCodeService(_context);
        }
    }

    private IGetAllCategoriesForComboService? _getAllCategoriesForComboService;
    public IGetAllCategoriesForComboService GetAllCategoriesForComboService
    {
        get
        {
            return _getAllCategoriesForComboService ??= new GetAllCategoriesForComboService(_context,_httpContextAccessor);
        }
    }
}