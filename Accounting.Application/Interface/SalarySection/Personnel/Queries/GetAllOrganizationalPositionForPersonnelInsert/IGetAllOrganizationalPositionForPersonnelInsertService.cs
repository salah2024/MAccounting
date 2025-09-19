using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllOrganizationalPositionForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllOrganizationalPositionForPersonnelInsert;
public interface IGetAllOrganizationalPositionForPersonnelInsertService
{
    ResultDto<List<ResultGetAllOrganizationalPositionForPersonnelInsertDto>>
        GetAllOrganizationalPositionForPersonnelInsert();
}
