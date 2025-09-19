using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomers;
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
using Accounting.Application.Services.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface ICustomerFacad
{
    IInsertCustomerService InsertCustomerService { get; }
    IInsertCustomerGuildsService insertCustomerGuildsService { get; }
    IInsertCustomerInGroupService insertCustomerInGroupService { get; }
    IInsertNewCreditLimitForCustomerService insertNewCreditLimitForCustomerService { get; }
    IGetCountryForCustomerInsertService getCountryForCustomerInsertService { get; }
    IGetAllLanguageForCustomerInsertService getAllLanguageForCustomerInsertService { get; }
    IGetAllCustomerService getAllCustomerService { get; }
    IGetCustomerWithIdService getCustomerWithIdService { get; }
    IGetCustomerGuildsService getCustomerGuildsService { get; }
    IUpdateCustomerService updateCustomerService { get; }
    IDeleteCustomerService deleteCustomerService { get; }
    IConfirmCustomerService confirmCustomerService { get; }
    IGetCustomerGroupsService getCustomerGroupsService { get; }
    IGetCreditLimitForCustomerActiveService getCreditLimitForCustomerActiveService { get; }
    IGetAllGuildsForCustomerService getAllGuildsForCustomerService { get; }
    IGetAllUserGroupForCustomerService getAllUserGroupForCustomerService { get; }
    IActiveDeActiveCustomerService activeDeActiveCustomerService { get; }
    IDeleteCustomerMediaService deleteCustomerMediaService { get; }
    IInsertCustomerMediaService insertCustomerMediaService { get; }
    IGetAllCustomerMediaService getAllCustomerMediaService { get; }
    IGetAllCustomerWithCreatorIdService getAllCustomerWithCreatorIdService { get; }
    IGetMediaTypeForCustomerMediaService getMediaTypeForCustomerMediaService { get; }
    IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService { get; }
    IGetCustomerMediaWithIdService getCustomerMediaWithIdService { get; }
    IGetSocialNumberTypeForUpdateCustomerService getSocialNumberTypeForUpdateCustomerService { get; }
    IGetCustomerWithFullNameOrMobileForSiteAppService getCustomerWithFullNameOrMobileForSiteAppService { get; }
    IGetCustomerTempWithIdService getCustomerTempWithIdService { get; }
    IGetAllPostForCustomerService getAllPostForCustomerService { get; }
    IDeleteMultipleCustomerByAdminService deleteMultipleCustomerByAdminService { get; }
    IGetAllCustomersForAppService GetAllCustomersForAppService { get; }
}