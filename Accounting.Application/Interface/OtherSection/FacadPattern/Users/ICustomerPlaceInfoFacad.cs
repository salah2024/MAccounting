using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.GetCustomerPlaceInfoWithId;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceIntoClass;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllVisitorPlaceInfoForVisitorPlan;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetMediaTypeForCustomerPlaceMedia;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.ViewCustomerPlaceInfoDetails;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface ICustomerPlaceInfoFacad
{
    IInsertCustomerPlaceInfoService insertCustomerPlaceInfoService { get; }
    IGetAllCustomerPlaceInfoService getAllCustomerPlaceInfoService { get; }
    IUpdateCustomerPlaceInfoService updateCustomerPlaceInfoService { get; }
    IDeleteCustomerPlaceInfoService deleteCustomerPlaceInfoService { get; }
    IGetCustomerPlaceInfoWithIdService getCustomerPlaceInfoWithIdService { get; }
    IViewCustomerPlaceInfoDetailsService viewCustomerPlaceInfoDetailsService { get; }
    IInsertCustomerPlaceMediaService insertCustomerPlaceMediaService { get; }
    IDeleteCustomerPlaceMediaService deleteCustomerPlaceMediaService { get; }
    IGetAllCustomerPlaceMediaService getAllCustomerPlaceMediaService { get; }
    IGetMediaTypeForCustomerPlaceMediaService getMediaTypeForCustomerPlaceMediaService { get; }
    IGetCustomerPlaceMediaWithIdService getCustomerPlaceMediaWithIdService { get; }
    IGetOwnershipTypeForCustomerPlaceService getOwnershipTypeForCustomerPlaceService { get; }
    IGetAllVisitorPlaceInfoForVisitorPlanService GetAllVisitorPlaceInfoForVisitorPlan { get; }

    IGetAllCustomerPlaceInfoClassService getAllCustomerPlaceInfoClassService { get; }
    IChangeConfirmCustomerPlaceInfoService changeConfirmCustomerPlaceInfoService { get; }
}