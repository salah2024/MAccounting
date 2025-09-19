using Accounting.Application.Services.OtherSection.DBBackUp.Queries.GetBackUpYears;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetBackUpYears;

public interface IGetBackUpYearsService
{
    ResultDto<List<BackUpYearsDto>> GetBackUpYears();

}