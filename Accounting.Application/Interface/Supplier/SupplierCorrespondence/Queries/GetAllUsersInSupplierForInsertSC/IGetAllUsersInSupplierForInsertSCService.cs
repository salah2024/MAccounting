using Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;

public interface IGetAllUsersInSupplierForInsertSCService
{
    Task<ResultDto<List<ResultGetAllUsersInSupplierForInsertSCDto>>> GetAllUsersInSupplierForInsertSC(RequestGetAllUsersInSupplierForInsertSCFrm request);
}
