using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.IraqSection.UserSection.CreditLimitForCustomer.Commands.InsertNewCreditLimitForCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ActiveDeActiveCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ConfirmEmail;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerMedia;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.UpdateCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerTempWithId;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.CreateCustomerPlaceInfoForIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ActiveDeActiveUser;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ConfirmEmail;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerMediaIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteMultipleCustomerByAdminIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerGuildsIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroupIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerMediaIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertNewRequestCreditLimitForCustomer;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.UpdateCustomerIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerIraqs;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerMediaIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorIdIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllGuildsForCustomerIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllPostForCustomerIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomerIraqIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCountryForCustomerInsertIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCreditLimitForCustomerActiveIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGroupsIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGuildsIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerMediaWithIdIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerTempWithIdIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteAppIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithIdIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerMediaIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomerIraq;
using Accounting.Application.Services.UserSection.IraqSection.UserSection.Customer.GetAllLanguageForCustomerInsertIraq;
using Accounting.Common.Helpers;
using Accounting.Common.Mvc;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Services.OtherSection.FacadPattern.IraqSection.Users;

public class CustomerIraqFacad(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IAppLogService appLogService,
    IDateTimeService dateTimeService,
    IApplicationUserManager userManager,
    IViewRendererService viewRendererService)
    : ICustomerIraqFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IApplicationUserManager _userManager = userManager;

    private IInsertCustomerIraqService? _getVisitorRegistrationStatisticsByPreviousDaysIraqService;
    public IInsertCustomerIraqService InsertCustomerIraqService => _getVisitorRegistrationStatisticsByPreviousDaysIraqService ??= new InsertCustomerIraqService(_context, _httpContextAccessor, _dateTimeService, _userManager, viewRendererService);

    private IInsertCustomerGuildsIraqService _insertCustomerGuildsIraqService;
    public IInsertCustomerGuildsIraqService insertCustomerGuildsIraqService
    {
        get { return _insertCustomerGuildsIraqService ?? new InsertCustomerGuildsIraqService(_context, _appLogService); }
    }
    private IUpdateCustomerIraqService _updateCustomerIraqService;
    public IUpdateCustomerIraqService updateCustomerIraqService
    {
        get { return _updateCustomerIraqService ?? new UpdateCustomerIraqService(_context, _dateTimeService, _httpContextAccessor); }
    }
    private IDeleteCustomerIraqService _deleteCustomerIraqService;
    public IDeleteCustomerIraqService deleteCustomerIraqService
    {
        get { return _deleteCustomerIraqService ?? new DeleteCustomerIraqService(_context, _httpContextAccessor, _dateTimeService); }
    }

    private IConfirmCustomerIraqService _confirmCustomerIraqService;

    public IConfirmCustomerIraqService confirmCustomerIraqService
    {
        get
        {
            return _confirmCustomerIraqService ?? new ConfirmCustomerIraqService(_context, _userManager);
        }
    }

    private IInsertCustomerInGroupIraqService _insertCustomerInGroupIraqService;
    public IInsertCustomerInGroupIraqService insertCustomerInGroupIraqService
    {
        get { return _insertCustomerInGroupIraqService ?? new InsertCustomerInGroupIraqService(_context, _appLogService); }
    }
    private IGetCountryForCustomerInsertIraqService _getCountryForCustomerInsertIraqService;
    public IGetCountryForCustomerInsertIraqService getCountryForCustomerInsertIraqService
    {
        get { return _getCountryForCustomerInsertIraqService ?? new GetCountryForCustomerInsertIraqService(_context); }
    }
    private IGetAllLanguageForCustomerInsertIraqService _getAllLanguageForCustomerInsertIraqService;
    public IGetAllLanguageForCustomerInsertIraqService getAllLanguageForCustomerInsertIraqService
    {
        get { return _getAllLanguageForCustomerInsertIraqService ?? new GetAllLanguageForCustomerInsertIraqService(_context); }
    }
    private IGetCustomerWithIdIraqService _getCustomerWithIdIraqService;
    public IGetCustomerWithIdIraqService getCustomerWithIdIraqService
    {
        get { return _getCustomerWithIdIraqService ?? new GetCustomerWithIdIraqService(_context); }
    }

    private IGetCustomerGuildsIraqService _getCustomerGuildsIraqService;
    public IGetCustomerGuildsIraqService getCustomerGuildsIraqService
    {
        get { return _getCustomerGuildsIraqService ?? new GetCustomerGuildsIraqService(_context, _appLogService); }
    }
    private IGetCustomerGroupsIraqService _getCustomerGroupsIraqService;
    public IGetCustomerGroupsIraqService getCustomerGroupsIraqService
    {
        get { return _getCustomerGroupsIraqService ?? new GetCustomerGroupsIraqService(_context, _appLogService); }
    }
    private IInsertNewCreditLimitForCustomerIraqService _insertNewCreditLimitForCustomerIraqService;
    public IInsertNewCreditLimitForCustomerIraqService insertNewCreditLimitForCustomerIraqService
    {
        get
        {
            return _insertNewCreditLimitForCustomerIraqService = _insertNewCreditLimitForCustomerIraqService ?? new InsertNewCreditLimitForCustomerIraqService(_context, _appLogService);
        }
    }
    private IGetCreditLimitForCustomerActiveIraqService _getCreditLimitForCustomerActiveIraqService;
    public IGetCreditLimitForCustomerActiveIraqService getCreditLimitForCustomerActiveIraqService
    {
        get
        {
            return _getCreditLimitForCustomerActiveIraqService = _getCreditLimitForCustomerActiveIraqService ?? new GetCreditLimitForCustomerActiveIraqService(_context);
        }
    }
    private IGetAllCustomerIraqService _getAllCustomerIraqService;
    public IGetAllCustomerIraqService getAllCustomerIraqService
    {
        get
        {
            return _getAllCustomerIraqService = _getAllCustomerIraqService ?? new GetAllCustomerIraqService(_context, _dateTimeService, _httpContextAccessor);
        }
    }
    private IGetAllGuildsForCustomerIraqService _getAllGuildsForCustomerIraqService;
    public IGetAllGuildsForCustomerIraqService getAllGuildsForCustomerIraqService
    {
        get
        {
            return _getAllGuildsForCustomerIraqService = _getAllGuildsForCustomerIraqService ?? new GetAllGuildsForCustomerIraqService(_context);
        }
    }
    private IGetAllUserGroupForCustomerIraqService _getAllUserGroupForCustomerIraqService;
    public IGetAllUserGroupForCustomerIraqService getAllUserGroupForCustomerIraqService
    {
        get
        {
            return _getAllUserGroupForCustomerIraqService = _getAllUserGroupForCustomerIraqService ?? new GetAllUserGroupForCustomerIraqService(_context, _httpContextAccessor);
        }
    }

    private IActiveDeActiveCustomerIraqService _activeDeActiveCustomerIraqService;
    public IActiveDeActiveCustomerIraqService activeDeActiveCustomerIraqService
    {
        get
        {
            return _activeDeActiveCustomerIraqService = _activeDeActiveCustomerIraqService ?? new ActiveDeActiveCustomerIraqService(_context);
        }
    }

    private IDeleteCustomerMediaIraqService _deleteCustomerMediaIraqService;
    public IDeleteCustomerMediaIraqService deleteCustomerMediaIraqService
    {
        get
        {
            return _deleteCustomerMediaIraqService = _deleteCustomerMediaIraqService ?? new DeleteCustomerMediaIraqService(_context, _appLogService);
        }
    }
    private IInsertCustomerMediaIraqService _insertCustomerMediaIraqService;
    public IInsertCustomerMediaIraqService insertCustomerMediaIraqService
    {
        get
        {
            return _insertCustomerMediaIraqService = _insertCustomerMediaIraqService ?? new InsertCustomerMediaIraqService(_context, _appLogService);
        }
    }
    private IGetAllCustomerMediaIraqService _getAllCustomerMediaIraqService;
    public IGetAllCustomerMediaIraqService getAllCustomerMediaIraqService
    {
        get
        {
            return _getAllCustomerMediaIraqService = _getAllCustomerMediaIraqService ?? new GetAllCustomerMediaIraqService(_context, _appLogService);
        }
    }

    private IGetAllCustomerWithCreatorIdIraqService _getAllCustomerWithCreatorIdIraqService;
    public IGetAllCustomerWithCreatorIdIraqService getAllCustomerWithCreatorIdIraqService
    {
        get
        {
            return _getAllCustomerWithCreatorIdIraqService = _getAllCustomerWithCreatorIdIraqService ??
                                                         new GetAllCustomerWithCreatorIdIraqService(_context,
                                                             _appLogService);
        }

    }

    private IGetMediaTypeForCustomerMediaIraqService _getMediaTypeForCustomerMediaIraqService;
    public IGetMediaTypeForCustomerMediaIraqService getMediaTypeForCustomerMediaIraqService
    {
        get
        {
            return _getMediaTypeForCustomerMediaIraqService = _getMediaTypeForCustomerMediaIraqService ??
                                                          new GetMediaTypeForCustomerMediaIraqService(_context);
        }

    }

    private IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService
        _insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService;
    public IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService
    {
        get
        {
            return _insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService =
                _insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService ??
                new InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService(_context, _appLogService);
        }
    }

    private IGetCustomerMediaWithIdIraqService _getCustomerMediaWithIdIraqService;
    public IGetCustomerMediaWithIdIraqService getCustomerMediaWithIdIraqService
    {
        get
        {
            return _getCustomerMediaWithIdIraqService = _getCustomerMediaWithIdIraqService ?? new GetCustomerMediaWithIdIraqService(_context, _appLogService);
        }
    }
    private IGetSocialNumberTypeForUpdateCustomerIraqService _getSocialNumberTypeForUpdateCustomerIraqService;
    public IGetSocialNumberTypeForUpdateCustomerIraqService getSocialNumberTypeForUpdateCustomerIraqService
    {
        get
        {
            return _getSocialNumberTypeForUpdateCustomerIraqService = _getSocialNumberTypeForUpdateCustomerIraqService ?? new GetSocialNumberTypeForUpdateCustomerIraqService(_context, _appLogService);
        }
    }

    private IGetCustomerWithFullNameOrMobileForSiteAppIraqService _getCustomerWithFullNameOrMobileForSiteAppIraqService;

    public IGetCustomerWithFullNameOrMobileForSiteAppIraqService getCustomerWithFullNameOrMobileForSiteAppIraqService
    {
        get
        {
            return _getCustomerWithFullNameOrMobileForSiteAppIraqService =
                _getCustomerWithFullNameOrMobileForSiteAppIraqService ??
                new GetCustomerWithFullNameOrMobileForSiteAppIraqService(_context, _appLogService);
        }
    }

    private IGetCustomerTempWithIdIraqService _getCustomerTempWithIdIraqService;
    public IGetCustomerTempWithIdIraqService getCustomerTempWithIdIraqService
    {
        get
        {
            return _getCustomerTempWithIdIraqService = _getCustomerTempWithIdIraqService ??
                                                   new GetCustomerTempWithIdIraqService(_context, _appLogService);
        }
    }

    private IGetAllPostForCustomerIraqService _getAllPostForCustomerIraqService;
    public IGetAllPostForCustomerIraqService getAllPostForCustomerIraqService
    {
        get
        {
            return _getAllPostForCustomerIraqService =
                _getAllPostForCustomerIraqService ?? new GetAllPostForCustomerIraqService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteMultipleCustomerByAdminIraqService _deleteMultipleCustomerByAdminIraqService;
    public IDeleteMultipleCustomerByAdminIraqService deleteMultipleCustomerByAdminIraqService
    {
        get
        {
            return _deleteMultipleCustomerByAdminIraqService = _deleteMultipleCustomerByAdminIraqService ??
                                                           new DeleteMultipleCustomerByAdminIraqService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IConfirmEmailIraqService _confirmEmailIraqService;
    public IConfirmEmailIraqService confirmEmailIraqService
    {
        get
        {
            return _confirmEmailIraqService = _confirmEmailIraqService ?? new ConfirmEmailIraqService(_context);
        }
    }

    private ICreateCustomerPlaceInfoForIraqService? _createCustomerPlaceInfoForIraqService;
    public ICreateCustomerPlaceInfoForIraqService CreateCustomerPlaceInfoForIraqService => _createCustomerPlaceInfoForIraqService ??= new CreateCustomerPlaceInfoForIraqService(context, httpContextAccessor, dateTimeService);
}