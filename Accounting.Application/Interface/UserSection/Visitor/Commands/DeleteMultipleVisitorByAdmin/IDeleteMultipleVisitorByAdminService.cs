using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteMultipleVisitorByAdmin;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteMultipleVisitorByAdmin;

public interface IDeleteMultipleVisitorByAdminService
{
    Task<ResultDto> DeleteMultipleVisitorService(List<RequestDeleteMultipleVisitorByAdminDto> reqFrm);
}