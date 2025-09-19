using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.GetCustomerPlaceInfoWithId;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceIntoClass;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllVisitorPlaceInfoForVisitorPlan;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetMediaTypeForCustomerPlaceMedia;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.ViewCustomerPlaceInfoDetails;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ChangeConfirmCustomerPlaceInfoIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.CustomerPlaceMedia;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerPlaceInfoIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerPlaceMediaIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerPlaceInfoIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.UpdateCustomerPlaceInfoIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfoClassIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfoIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllVisitorPlaceInfoForVisitorConstantRouteIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerPlaceInfoWithIdIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerPlaceMediaWithIdIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerPlaceMediaIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetOwnershipTypeForCustomerPlaceIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.ViewCustomerPlaceInfoDetailsIraq;
using Accounting.Application.Services.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.IraqSection.Users;

public class CustomerPlaceInfoIraqFacad(
        IDataBaseContext context,
        IAppLogService appLogService,
        IHttpContextAccessor httpContextAccessor,
        IDateTimeService dateTime) : ICustomerPlaceInfoIraqFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private IDateTimeService _dateTime = dateTime;

    private IInsertCustomerPlaceInfoIraqService _insertCustomerPlaceInfoIraqService;
    public IInsertCustomerPlaceInfoIraqService insertCustomerPlaceInfoIraqService
    {
        get
        {
            return _insertCustomerPlaceInfoIraqService = _insertCustomerPlaceInfoIraqService ?? new InsertCustomerPlaceInfoIraqService(_context, _appLogService);
        }
    }

    private IGetAllCustomerPlaceInfoIraqService _getAllCustomerPlaceInfoIraqService;
    public IGetAllCustomerPlaceInfoIraqService getAllCustomerPlaceInfoIraqService
    {
        get
        {
            return _getAllCustomerPlaceInfoIraqService = _getAllCustomerPlaceInfoIraqService ?? new GetAllCustomerPlaceInfoIraqService(_context, _appLogService);
        }
    }

    private IUpdateCustomerPlaceInfoIraqService _updateCustomerPlaceInfoIraqService;
    public IUpdateCustomerPlaceInfoIraqService updateCustomerPlaceInfoIraqService
    {
        get
        {
            return _updateCustomerPlaceInfoIraqService = _updateCustomerPlaceInfoIraqService ?? new UpdateCustomerPlaceInfoIraqService(_context, _appLogService);
        }
    }

    private IDeleteCustomerPlaceInfoIraqService _deleteCustomerPlaceInfoIraqService;
    public IDeleteCustomerPlaceInfoIraqService deleteCustomerPlaceInfoIraqService
    {
        get
        {
            return _deleteCustomerPlaceInfoIraqService = _deleteCustomerPlaceInfoIraqService ?? new DeleteCustomerPlaceInfoIraqService(_context, _appLogService);
        }
    }

    private IGetCustomerPlaceInfoWithIdIraqService _getCustomerPlaceInfoWithIdIraqService;
    public IGetCustomerPlaceInfoWithIdIraqService getCustomerPlaceInfoWithIdIraqService
    {
        get
        {
            return _getCustomerPlaceInfoWithIdIraqService = _getCustomerPlaceInfoWithIdIraqService ?? new GetCustomerPlaceInfoWithIdIraqService(_context);
        }
    }

    private IViewCustomerPlaceInfoDetailsIraqService _viewCustomerPlaceInfoDetailsIraqService;
    public IViewCustomerPlaceInfoDetailsIraqService viewCustomerPlaceInfoDetailsIraqService
    {
        get
        {
            return _viewCustomerPlaceInfoDetailsIraqService = _viewCustomerPlaceInfoDetailsIraqService ?? new ViewCustomerPlaceInfoDetailsIraqService(_context, _appLogService);
        }
    }

    private IInsertCustomerPlaceMediaIraqService _insertCustomerPlaceMediaIraqService;
    public IInsertCustomerPlaceMediaIraqService insertCustomerPlaceMediaIraqService
    {
        get
        {
            return _insertCustomerPlaceMediaIraqService = _insertCustomerPlaceMediaIraqService ?? new InsertCustomerPlaceMediaIraqService(_context, _appLogService);
        }
    }

    private IDeleteCustomerPlaceMediaIraqService _deleteCustomerPlaceMediaIraqService;
    public IDeleteCustomerPlaceMediaIraqService deleteCustomerPlaceMediaIraqService
    {
        get
        {
            return _deleteCustomerPlaceMediaIraqService = _deleteCustomerPlaceMediaIraqService ?? new DeleteCustomerPlaceMediaIraqService(_context, _appLogService);
        }
    }

    private IGetAllCustomerPlaceMediaIraqService _getAllCustomerPlaceMediaIraqService;
    public IGetAllCustomerPlaceMediaIraqService getAllCustomerPlaceMediaIraqService
    {
        get
        {
            return _getAllCustomerPlaceMediaIraqService = _getAllCustomerPlaceMediaIraqService ?? new GetAllCustomerPlaceMediaIraqService(_context);
        }
    }

    private IGetMediaTypeForCustomerPlaceMediaIraqService _getMediaTypeForCustomerPlaceMediaIraqService;
    public IGetMediaTypeForCustomerPlaceMediaIraqService getMediaTypeForCustomerPlaceMediaIraqService
    {
        get
        {
            return _getMediaTypeForCustomerPlaceMediaIraqService = _getMediaTypeForCustomerPlaceMediaIraqService ?? new GetMediaTypeForCustomerPlaceMediaIraqService(_context, _appLogService);
        }
    }

    private IGetCustomerPlaceMediaWithIdIraqService _getCustomerPlaceMediaWithIdIraqService;
    public IGetCustomerPlaceMediaWithIdIraqService getCustomerPlaceMediaWithIdIraqService
    {
        get
        {
            return _getCustomerPlaceMediaWithIdIraqService = _getCustomerPlaceMediaWithIdIraqService ?? new GetCustomerPlaceMediaWithIdIraqService(_context);
        }
    }

    private IGetOwnershipTypeForCustomerPlaceIraqService _getOwnershipTypeForCustomerPlaceIraqService;
    public IGetOwnershipTypeForCustomerPlaceIraqService getOwnershipTypeForCustomerPlaceIraqService
    {
        get
        {
            return _getOwnershipTypeForCustomerPlaceIraqService = _getOwnershipTypeForCustomerPlaceIraqService ?? new GetOwnershipTypeForCustomerPlaceIraqService(_context);
        }
    }

    private IGetAllVisitorPlaceInfoForVisitorPlanIraqService? _getAllVisitorPlaceInfoForVisitorPlanIraq;
    public IGetAllVisitorPlaceInfoForVisitorPlanIraqService GetAllVisitorPlaceInfoForVisitorPlanIraq
    {
        get
        {
            return _getAllVisitorPlaceInfoForVisitorPlanIraq ??= new GetAllVisitorPlaceInfoForVisitorConstantRouteIraqService(_context, _httpContextAccessor);
        }
    }

    private IGetAllCustomerPlaceInfoClassIraqService _getAllCustomerPlaceInfoClassIraqService;

    public IGetAllCustomerPlaceInfoClassIraqService getAllCustomerPlaceInfoClassIraqService
    {
        get
        {
            return _getAllCustomerPlaceInfoClassIraqService = _getAllCustomerPlaceInfoClassIraqService ??
                                                          new GetAllCustomerPlaceInfoClassIraqService(_context);
        }
    }

    private IChangeConfirmCustomerPlaceInfoIraqService _changeConfirmCustomerPlaceInfoIraqService;
    public IChangeConfirmCustomerPlaceInfoIraqService changeConfirmCustomerPlaceInfoIraqService
    {
        get
        {
            return _changeConfirmCustomerPlaceInfoIraqService = _changeConfirmCustomerPlaceInfoIraqService ??
                                                            new ChangeConfirmCustomerPlaceInfoIraqService(_context,
                                                                _dateTime);
        }
    }
}