using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllEmployeeStatusForPersonnelInsert;
public interface IGetAllEmployeeStatusForPersonnelInsertService
{
    ResultDto<List<ResultGetAllEmployeeStatusForPersonnelInsertDto>> GetAllEmployeeStatusForPersonnelInsert();
}
