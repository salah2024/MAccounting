using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;

public interface IGetAllSupplierForInsertSCService
{
    Task<ResultDto<List<ResultGetAllSupplierForInsertSCDto>>> GetAllSupplierForInsertSC();
}
