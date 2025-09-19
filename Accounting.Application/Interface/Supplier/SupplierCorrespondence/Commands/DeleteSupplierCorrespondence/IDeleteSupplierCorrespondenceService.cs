using Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondence;

public interface IDeleteSupplierCorrespondenceService
{
    Task<ResultDto> DeleteSupplierCorrespondence(DeleteSupplierCorrespondenceFrm request);
}
