using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfContractForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfContractForPersonnelInsert;
public interface IGetAllTypeOfContractForPersonnelInsertService
{
    ResultDto<List<ResultGetAllTypeOfContractForPersonnelInsertDto>> GetAllTypeOfContractForPersonnelInsert();
}
