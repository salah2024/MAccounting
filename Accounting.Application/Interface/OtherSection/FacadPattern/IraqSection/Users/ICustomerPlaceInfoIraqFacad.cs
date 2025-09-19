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

namespace Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;

public interface ICustomerPlaceInfoIraqFacad
{
    IInsertCustomerPlaceInfoIraqService insertCustomerPlaceInfoIraqService { get; }
    IGetAllCustomerPlaceInfoIraqService getAllCustomerPlaceInfoIraqService { get; }
    IUpdateCustomerPlaceInfoIraqService updateCustomerPlaceInfoIraqService { get; }
    IDeleteCustomerPlaceInfoIraqService deleteCustomerPlaceInfoIraqService { get; }
    IGetCustomerPlaceInfoWithIdIraqService getCustomerPlaceInfoWithIdIraqService { get; }
    IViewCustomerPlaceInfoDetailsIraqService viewCustomerPlaceInfoDetailsIraqService { get; }
    IInsertCustomerPlaceMediaIraqService insertCustomerPlaceMediaIraqService { get; }
    IDeleteCustomerPlaceMediaIraqService deleteCustomerPlaceMediaIraqService { get; }
    IGetAllCustomerPlaceMediaIraqService getAllCustomerPlaceMediaIraqService { get; }
    IGetMediaTypeForCustomerPlaceMediaIraqService getMediaTypeForCustomerPlaceMediaIraqService { get; }
    IGetCustomerPlaceMediaWithIdIraqService getCustomerPlaceMediaWithIdIraqService { get; }
    IGetOwnershipTypeForCustomerPlaceIraqService getOwnershipTypeForCustomerPlaceIraqService { get; }
    IGetAllVisitorPlaceInfoForVisitorPlanIraqService GetAllVisitorPlaceInfoForVisitorPlanIraq { get; }
    IGetAllCustomerPlaceInfoClassIraqService getAllCustomerPlaceInfoClassIraqService { get; }
    IChangeConfirmCustomerPlaceInfoIraqService changeConfirmCustomerPlaceInfoIraqService { get; }
}