using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands;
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

namespace Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;

public interface ICustomerIraqFacad
{
    IInsertCustomerIraqService InsertCustomerIraqService { get; }
    IInsertCustomerGuildsIraqService insertCustomerGuildsIraqService { get; }
    IInsertCustomerInGroupIraqService insertCustomerInGroupIraqService { get; }
    IInsertNewCreditLimitForCustomerIraqService insertNewCreditLimitForCustomerIraqService { get; }
    IGetCountryForCustomerInsertIraqService getCountryForCustomerInsertIraqService { get; }
    IGetAllLanguageForCustomerInsertIraqService getAllLanguageForCustomerInsertIraqService { get; }
    IGetAllCustomerIraqService getAllCustomerIraqService { get; }
    IGetCustomerWithIdIraqService getCustomerWithIdIraqService { get; }
    IGetCustomerGuildsIraqService getCustomerGuildsIraqService { get; }
    IUpdateCustomerIraqService updateCustomerIraqService { get; }
    IDeleteCustomerIraqService deleteCustomerIraqService { get; }
    IConfirmCustomerIraqService confirmCustomerIraqService { get; }
    IGetCustomerGroupsIraqService getCustomerGroupsIraqService { get; }
    IGetCreditLimitForCustomerActiveIraqService getCreditLimitForCustomerActiveIraqService { get; }
    IGetAllGuildsForCustomerIraqService getAllGuildsForCustomerIraqService { get; }
    IGetAllUserGroupForCustomerIraqService getAllUserGroupForCustomerIraqService { get; }
    IActiveDeActiveCustomerIraqService activeDeActiveCustomerIraqService { get; }
    IDeleteCustomerMediaIraqService deleteCustomerMediaIraqService { get; }
    IInsertCustomerMediaIraqService insertCustomerMediaIraqService { get; }
    IGetAllCustomerMediaIraqService getAllCustomerMediaIraqService { get; }
    IGetAllCustomerWithCreatorIdIraqService getAllCustomerWithCreatorIdIraqService { get; }
    IGetMediaTypeForCustomerMediaIraqService getMediaTypeForCustomerMediaIraqService { get; }
    IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService insertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService { get; }
    IGetCustomerMediaWithIdIraqService getCustomerMediaWithIdIraqService { get; }
    IGetSocialNumberTypeForUpdateCustomerIraqService getSocialNumberTypeForUpdateCustomerIraqService { get; }
    IGetCustomerWithFullNameOrMobileForSiteAppIraqService getCustomerWithFullNameOrMobileForSiteAppIraqService { get; }
    IGetCustomerTempWithIdIraqService getCustomerTempWithIdIraqService { get; }
    IGetAllPostForCustomerIraqService getAllPostForCustomerIraqService { get; }
    IDeleteMultipleCustomerByAdminIraqService deleteMultipleCustomerByAdminIraqService { get; }
    IConfirmEmailIraqService confirmEmailIraqService { get; }
    ICreateCustomerPlaceInfoForIraqService CreateCustomerPlaceInfoForIraqService { get; }
}