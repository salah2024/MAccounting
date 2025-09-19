using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomers;
using Accounting.Application.Interface.Application.Users.Commands;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Commands.InsertNewCreditLimitForCustomer;
using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Application.Interface.UserSection.Customer.Commands.ActiveDeActiveCustomer;
using Accounting.Application.Interface.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Application.Interface.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Application.Interface.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Application.Interface.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerMedia;
using Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Interface.UserSection.Customer.Commands.UpdateCustomer;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomer;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerTempWithId;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomers;
using Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;
using Accounting.Application.Services.CustomerSection.Customer.Commands.UpdateCustomer;
using Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;
using Accounting.Application.Services.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Application.Services.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertNewRequestCreditLimitForCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.UpdateCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerTempWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class CustomerFacad(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IAppLogService appLogService,
    IDateTimeService dateTimeService,
    UserManager<clsUserInfo> userManager)
    : ICustomerFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly UserManager<clsUserInfo> _userManager = userManager;

    private IInsertCustomerService? _getVisitorRegistrationStatisticsByPreviousDaysService;
    public IInsertCustomerService InsertCustomerService => _getVisitorRegistrationStatisticsByPreviousDaysService ??= new InsertCustomerService(_context, _httpContextAccessor, _dateTimeService);

    private IInsertCustomerGuildsService _insertCustomerGuildsService;
    public IInsertCustomerGuildsService insertCustomerGuildsService
    {
        get { return _insertCustomerGuildsService ?? new InsertCustomerGuildsService(_context, _appLogService); }
    }
    private IUpdateCustomerService _updateCustomerService;
    public IUpdateCustomerService updateCustomerService
    {
        get { return _updateCustomerService ?? new UpdateCustomerService(_context, _dateTimeService, _httpContextAccessor); }
    }
    private IDeleteCustomerService _deleteCustomerService;
    public IDeleteCustomerService deleteCustomerService
    {
        get { return _deleteCustomerService ?? new DeleteCustomerService(_context, _httpContextAccessor, _dateTimeService); }
    }

    private IConfirmCustomerService _confirmCustomerService;

    public IConfirmCustomerService confirmCustomerService
    {
        get
        {
            return _confirmCustomerService ?? new ConfirmCustomerService(_context, _userManager);
        }
    }

    private IInsertCustomerInGroupService _insertCustomerInGroupService;
    public IInsertCustomerInGroupService insertCustomerInGroupService
    {
        get { return _insertCustomerInGroupService ?? new InsertCustomerInGroupService(_context, _appLogService); }
    }
    private IGetCountryForCustomerInsertService _getCountryForCustomerInsertService;
    public IGetCountryForCustomerInsertService getCountryForCustomerInsertService
    {
        get { return _getCountryForCustomerInsertService ?? new GetCountryForCustomerInsertService(_context, _appLogService); }
    }
    private IGetAllLanguageForCustomerInsertService _getAllLanguageForCustomerInsertService;
    public IGetAllLanguageForCustomerInsertService getAllLanguageForCustomerInsertService
    {
        get { return _getAllLanguageForCustomerInsertService ?? new GetAllLanguageForCustomerInsertService(_context, _appLogService); }
    }
    private IGetCustomerWithIdService _getCustomerWithIdService;
    public IGetCustomerWithIdService getCustomerWithIdService
    {
        get { return _getCustomerWithIdService ?? new GetCustomerWithIdService(_context, _appLogService); }
    }

    private IGetCustomerGuildsService _getCustomerGuildsService;
    public IGetCustomerGuildsService getCustomerGuildsService
    {
        get { return _getCustomerGuildsService ?? new GetCustomerGuildsService(_context, _appLogService); }
    }
    private IGetCustomerGroupsService _getCustomerGroupsService;
    public IGetCustomerGroupsService getCustomerGroupsService
    {
        get { return _getCustomerGroupsService ?? new GetCustomerGroupsService(_context, _appLogService); }
    }
    private IInsertNewCreditLimitForCustomerService _insertNewCreditLimitForCustomerService;
    public IInsertNewCreditLimitForCustomerService insertNewCreditLimitForCustomerService
    {
        get
        {
            return _insertNewCreditLimitForCustomerService = _insertNewCreditLimitForCustomerService ?? new InsertNewCreditLimitForCustomerService(_context, _appLogService);
        }
    }
    private IGetCreditLimitForCustomerActiveService _getCreditLimitForCustomerActiveService;
    public IGetCreditLimitForCustomerActiveService getCreditLimitForCustomerActiveService
    {
        get
        {
            return _getCreditLimitForCustomerActiveService = _getCreditLimitForCustomerActiveService ?? new GetCreditLimitForCustomerActiveService(_context, _appLogService);
        }
    }
    private IGetAllCustomerService _getAllCustomerService;
    public IGetAllCustomerService getAllCustomerService
    {
        get
        {
            return _getAllCustomerService = _getAllCustomerService ?? new GetAllCustomerService(_context, _dateTimeService, _httpContextAccessor);
        }
    }
    private IGetAllGuildsForCustomerService _getAllGuildsForCustomerService;
    public IGetAllGuildsForCustomerService getAllGuildsForCustomerService
    {
        get
        {
            return _getAllGuildsForCustomerService = _getAllGuildsForCustomerService ?? new GetAllGuildsForCustomerService(_context, _appLogService);
        }
    }
    private IGetAllUserGroupForCustomerService _getAllUserGroupForCustomerService;
    public IGetAllUserGroupForCustomerService getAllUserGroupForCustomerService
    {
        get
        {
            return _getAllUserGroupForCustomerService = _getAllUserGroupForCustomerService ?? new GetAllUserGroupForCustomerService(_context, _appLogService);
        }
    }

    private IActiveDeActiveCustomerService _activeDeActiveCustomerService;
    public IActiveDeActiveCustomerService activeDeActiveCustomerService
    {
        get
        {
            return _activeDeActiveCustomerService = _activeDeActiveCustomerService ?? new ActiveDeActiveCustomerService(_context, _appLogService);
        }
    }

    private IDeleteCustomerMediaService _deleteCustomerMediaService;
    public IDeleteCustomerMediaService deleteCustomerMediaService
    {
        get
        {
            return _deleteCustomerMediaService = _deleteCustomerMediaService ?? new DeleteCustomerMediaService(_context, _appLogService);
        }
    }
    private IInsertCustomerMediaService _insertCustomerMediaService;
    public IInsertCustomerMediaService insertCustomerMediaService
    {
        get
        {
            return _insertCustomerMediaService = _insertCustomerMediaService ?? new InsertCustomerMediaService(_context, _appLogService);
        }
    }
    private IGetAllCustomerMediaService _getAllCustomerMediaService;
    public IGetAllCustomerMediaService getAllCustomerMediaService
    {
        get
        {
            return _getAllCustomerMediaService = _getAllCustomerMediaService ?? new GetAllCustomerMediaService(_context, _appLogService);
        }
    }

    private IGetAllCustomerWithCreatorIdService _getAllCustomerWithCreatorIdService;
    public IGetAllCustomerWithCreatorIdService getAllCustomerWithCreatorIdService
    {
        get
        {
            return _getAllCustomerWithCreatorIdService = _getAllCustomerWithCreatorIdService ??
                                                         new GetAllCustomerWithCreatorIdService(_context,
                                                             _appLogService);
        }

    }

    private IGetMediaTypeForCustomerMediaService _getMediaTypeForCustomerMediaService;
    public IGetMediaTypeForCustomerMediaService getMediaTypeForCustomerMediaService
    {
        get
        {
            return _getMediaTypeForCustomerMediaService = _getMediaTypeForCustomerMediaService ??
                                                          new GetMediaTypeForCustomerMediaService(_context,
                                                              _appLogService);
        }

    }

    private IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService
        _insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService;
    public IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService
    {
        get
        {
            return _insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService =
                _insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService ??
                new InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService(_context, _appLogService);
        }
    }

    private IGetCustomerMediaWithIdService _getCustomerMediaWithIdService;
    public IGetCustomerMediaWithIdService getCustomerMediaWithIdService
    {
        get
        {
            return _getCustomerMediaWithIdService = _getCustomerMediaWithIdService ?? new GetCustomerMediaWithIdService(_context, _appLogService);
        }
    }
    private IGetSocialNumberTypeForUpdateCustomerService _getSocialNumberTypeForUpdateCustomerService;
    public IGetSocialNumberTypeForUpdateCustomerService getSocialNumberTypeForUpdateCustomerService
    {
        get
        {
            return _getSocialNumberTypeForUpdateCustomerService = _getSocialNumberTypeForUpdateCustomerService ?? new GetSocialNumberTypeForUpdateCustomerService(_context, _appLogService);
        }
    }

    private IGetCustomerWithFullNameOrMobileForSiteAppService _getCustomerWithFullNameOrMobileForSiteAppService;

    public IGetCustomerWithFullNameOrMobileForSiteAppService getCustomerWithFullNameOrMobileForSiteAppService
    {
        get
        {
            return _getCustomerWithFullNameOrMobileForSiteAppService =
                _getCustomerWithFullNameOrMobileForSiteAppService ??
                new GetCustomerWithFullNameOrMobileForSiteAppService(_context, _appLogService);
        }
    }

    private IGetCustomerTempWithIdService _getCustomerTempWithIdService;
    public IGetCustomerTempWithIdService getCustomerTempWithIdService
    {
        get
        {
            return _getCustomerTempWithIdService = _getCustomerTempWithIdService ??
                                                   new GetCustomerTempWithIdService(_context, _appLogService);
        }
    }

    private IGetAllPostForCustomerService _getAllPostForCustomerService;
    public IGetAllPostForCustomerService getAllPostForCustomerService
    {
        get
        {
            return _getAllPostForCustomerService =
                _getAllPostForCustomerService ?? new GetAllPostForCustomerService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteMultipleCustomerByAdminService _deleteMultipleCustomerByAdminService;
    public IDeleteMultipleCustomerByAdminService deleteMultipleCustomerByAdminService
    {
        get
        {
            return _deleteMultipleCustomerByAdminService = _deleteMultipleCustomerByAdminService ??
                                                           new DeleteMultipleCustomerByAdminService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllCustomersForAppService? _getAllCustomersForAppService;
    public IGetAllCustomersForAppService GetAllCustomersForAppService => _getAllCustomersForAppService ??= new GetAllCustomersForAppService(_context);
}