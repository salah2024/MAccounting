using Accounting.Application.Services.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;

public interface IGetAllBackUpWithYearService
{
    ResultDto<List<ResultAllBackUpWithYearDro>> GetAllBackUpWithYear(RequestAllBackUpWithYearDto request);
}