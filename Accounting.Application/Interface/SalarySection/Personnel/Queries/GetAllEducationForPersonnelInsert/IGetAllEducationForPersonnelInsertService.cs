using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllEducationForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllEducationForPersonnelInsert;
public interface IGetAllEducationForPersonnelInsertService
{
    ResultDto<List<ResultGetAllEducationForPersonnelInsertDto>> GetAllEducationForPersonnelInsert();
}
