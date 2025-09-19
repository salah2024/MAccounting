using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllLanguageForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllLanguageForPersonnelInsert;
public interface IGetAllLanguageForPersonnelInsertService
{
    ResultDto<List<ResultGetAllLanguageForPersonnelInsertDto>> GetAllLanguageForPersonnelInsert();
}
