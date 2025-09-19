using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;

public interface IGetSupplierCircularMediaWithIdService
{
    Task<ResultDto<ResultSupplierCircularMediaWithIdDto>> GetSupplierCircularMediaWithId(RequestSupplierCircularMediaWithIdDto Request);
}
