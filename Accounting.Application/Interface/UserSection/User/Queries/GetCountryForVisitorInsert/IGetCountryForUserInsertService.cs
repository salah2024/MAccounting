using Accounting.Application.Services.UserSection.User.Queries.GetCountryForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetCountryForUserInsert;

public interface IGetCountryForUserInsertService
{
    ResultDto<List<ResultAllCountryForUserInsertDto>> GetCountryForUserInsert();
}