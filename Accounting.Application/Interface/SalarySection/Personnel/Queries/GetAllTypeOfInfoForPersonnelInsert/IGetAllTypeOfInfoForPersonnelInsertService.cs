using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfInfoForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfInfoForPersonnelInsert;
public interface IGetAllTypeOfInfoForPersonnelInsertService
{
    ResultDto<List<ResultGetAllTypeOfInfoForPersonnelInsertDto>> GetAllTypeOfInfoForPersonnelInsert();
}
