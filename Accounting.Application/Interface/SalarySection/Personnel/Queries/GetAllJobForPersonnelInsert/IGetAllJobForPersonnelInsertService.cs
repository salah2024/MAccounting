using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllJobForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllJobForPersonnelInsert;
public interface IGetAllJobForPersonnelInsertService
{
    ResultDto<List<ResultGetAllJobForPersonnelInsertDto>> GetAllJobForPersonnelInsert();
}
