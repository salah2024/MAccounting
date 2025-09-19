using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.InsertSupplierInfo;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.UpdateSupplierInfo;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetPostInPlaceTypeForSupplierTask;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierInfo;

public interface ISupplierInfoFacad
{
    IGetPostInPlaceTypeForSupplierTaskService getPostInPlaceTypeForSupplierTaskService { get; }
    IGetCustomerPlaceInfoForSupplierTaskService getCustomerPlaceInfoForSupplierTaskService { get; }
    IInsertSupplierInfoService insertSupplierInfoService { get; }
    IUpdateSupplierInfoService updateSupplierInfoService { get; }
    IDeleteSupplierInfoService deleteSupplierInfoService { get; }
    IGetUserFromOtherCallNumbersForInsertService getUserFromOtherCallNumbersForInsertService { get; }
    IGetSupplierInfoWithUserInfoIdService getSupplierInfoWithUserInfoIdService { get; }
}
