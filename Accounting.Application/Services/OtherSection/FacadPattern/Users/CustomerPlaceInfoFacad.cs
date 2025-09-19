using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.GetCustomerPlaceInfoWithId;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.ViewCustomerPlaceInfoDetails;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceInfoWithId;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.ViewCustomerPlaceInfoDetails;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceIntoClass;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllVisitorPlaceInfoForVisitorPlan;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetMediaTypeForCustomerPlaceMedia;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetMediaTypeForCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoClass;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllVisitorPlaceInfoForVisitorConstantRoute;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class CustomerPlaceInfoFacad : ICustomerPlaceInfoFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private IDateTimeService _dateTime;
    public CustomerPlaceInfoFacad(
        IDataBaseContext context,
        IAppLogService appLogService,
        IHttpContextAccessor httpContextAccessor,
        IDateTimeService dateTime)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTime = dateTime;
    }

    private IInsertCustomerPlaceInfoService _insertCustomerPlaceInfoService;
    public IInsertCustomerPlaceInfoService insertCustomerPlaceInfoService
    {
        get
        {
            return _insertCustomerPlaceInfoService = _insertCustomerPlaceInfoService ?? new InsertCustomerPlaceInfoService(_context, _appLogService);
        }
    }

    private IGetAllCustomerPlaceInfoService _getAllCustomerPlaceInfoService;
    public IGetAllCustomerPlaceInfoService getAllCustomerPlaceInfoService
    {
        get
        {
            return _getAllCustomerPlaceInfoService = _getAllCustomerPlaceInfoService ?? new GetAllCustomerPlaceInfoService(_context, _appLogService);
        }
    }

    private IUpdateCustomerPlaceInfoService _updateCustomerPlaceInfoService;
    public IUpdateCustomerPlaceInfoService updateCustomerPlaceInfoService
    {
        get
        {
            return _updateCustomerPlaceInfoService = _updateCustomerPlaceInfoService ?? new UpdateCustomerPlaceInfoService(_context,_appLogService);
        }
    }

    private IDeleteCustomerPlaceInfoService _deleteCustomerPlaceInfoService;
    public IDeleteCustomerPlaceInfoService deleteCustomerPlaceInfoService
    {
        get
        {
            return _deleteCustomerPlaceInfoService = _deleteCustomerPlaceInfoService ?? new DeleteCustomerPlaceInfoService(_context,_appLogService);
        }
    }

    private IGetCustomerPlaceInfoWithIdService _getCustomerPlaceInfoWithIdService;
    public IGetCustomerPlaceInfoWithIdService getCustomerPlaceInfoWithIdService
    {
        get
        {
            return _getCustomerPlaceInfoWithIdService = _getCustomerPlaceInfoWithIdService ?? new GetCustomerPlaceInfoWithIdService(_context,_appLogService);
        }
    }

    private IViewCustomerPlaceInfoDetailsService _viewCustomerPlaceInfoDetailsService;
    public IViewCustomerPlaceInfoDetailsService viewCustomerPlaceInfoDetailsService
    {
        get
        {
            return _viewCustomerPlaceInfoDetailsService = _viewCustomerPlaceInfoDetailsService ?? new ViewCustomerPlaceInfoDetailsService(_context, _appLogService);
        }
    }

    private IInsertCustomerPlaceMediaService _insertCustomerPlaceMediaService;
    public IInsertCustomerPlaceMediaService insertCustomerPlaceMediaService
    {
        get
        {
            return _insertCustomerPlaceMediaService = _insertCustomerPlaceMediaService ?? new InsertCustomerPlaceMediaService(_context, _appLogService);
        }
    }

    private IDeleteCustomerPlaceMediaService _deleteCustomerPlaceMediaService;
    public IDeleteCustomerPlaceMediaService deleteCustomerPlaceMediaService
    {
        get
        {
            return _deleteCustomerPlaceMediaService = _deleteCustomerPlaceMediaService ?? new DeleteCustomerPlaceMediaService(_context, _appLogService);
        }
    }

    private IGetAllCustomerPlaceMediaService _getAllCustomerPlaceMediaService;
    public IGetAllCustomerPlaceMediaService getAllCustomerPlaceMediaService
    {
        get
        {
            return _getAllCustomerPlaceMediaService = _getAllCustomerPlaceMediaService ?? new GetAllCustomerPlaceMediaService(_context, _appLogService);
        }
    }

    private IGetMediaTypeForCustomerPlaceMediaService _getMediaTypeForCustomerPlaceMediaService;
    public IGetMediaTypeForCustomerPlaceMediaService getMediaTypeForCustomerPlaceMediaService
    {
        get
        {
            return _getMediaTypeForCustomerPlaceMediaService = _getMediaTypeForCustomerPlaceMediaService ?? new GetMediaTypeForCustomerPlaceMediaService(_context, _appLogService);
        }
    }

    private IGetCustomerPlaceMediaWithIdService _getCustomerPlaceMediaWithIdService;
    public IGetCustomerPlaceMediaWithIdService getCustomerPlaceMediaWithIdService
    {
        get
        {
            return _getCustomerPlaceMediaWithIdService = _getCustomerPlaceMediaWithIdService ?? new GetCustomerPlaceMediaWithIdService(_context, _appLogService);
        }
    }

    private IGetOwnershipTypeForCustomerPlaceService _getOwnershipTypeForCustomerPlaceService;
    public IGetOwnershipTypeForCustomerPlaceService getOwnershipTypeForCustomerPlaceService
    {
        get
        {
            return _getOwnershipTypeForCustomerPlaceService = _getOwnershipTypeForCustomerPlaceService ?? new GetOwnershipTypeForCustomerPlaceService(_context, _appLogService);
        }
    }

    private IGetAllVisitorPlaceInfoForVisitorPlanService? _getAllVisitorPlaceInfoForVisitorPlan;
    public IGetAllVisitorPlaceInfoForVisitorPlanService GetAllVisitorPlaceInfoForVisitorPlan
    {
        get
        {
            return _getAllVisitorPlaceInfoForVisitorPlan ??= new GetAllVisitorPlaceInfoForVisitorConstantRouteService(_context, _httpContextAccessor);
        }
    }

    private IGetAllCustomerPlaceInfoClassService _getAllCustomerPlaceInfoClassService;

    public IGetAllCustomerPlaceInfoClassService getAllCustomerPlaceInfoClassService
    {
        get
        {
            return _getAllCustomerPlaceInfoClassService = _getAllCustomerPlaceInfoClassService ??
                                                          new GetAllCustomerPlaceInfoClassService(_context);
        }
    }

    private IChangeConfirmCustomerPlaceInfoService _changeConfirmCustomerPlaceInfoService;
    public IChangeConfirmCustomerPlaceInfoService changeConfirmCustomerPlaceInfoService
    {
        get
        {
            return _changeConfirmCustomerPlaceInfoService = _changeConfirmCustomerPlaceInfoService ??
                                                            new ChangeConfirmCustomerPlaceInfoService(_context,
                                                                _dateTime);
        }
    }
}