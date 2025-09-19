using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllCountryForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllCountryForPersonnelInsert;
public interface IGetAllCountryForPersonnelInsertService
{
    ResultDto<List<ResultGetAllCountryForPersonnelInsertDto>> GetAllCountryForPersonnelInsert();
}
