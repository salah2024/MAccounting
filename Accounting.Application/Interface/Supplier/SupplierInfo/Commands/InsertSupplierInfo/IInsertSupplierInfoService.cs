using Accounting.Application.Services.Supplier.SupplierInfo.Commands.InsertSupplierInfo;
using Accounting.Application.Services.Supplier.SupplierInfo.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Supplier.SupplierInfo.Commands.InsertSupplierInfo;

public interface IInsertSupplierInfoService
{
    ResultDto<ResultInsertSupplierInfoDto> InsertSupplierInfo(NewSupplierInfoFrm request);
}
