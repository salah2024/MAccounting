using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetAllLanguageForUserInsert;

public interface IGetAllLanguageForUserInsertService
{
    ResultDto<List<ResultGetAllLanguageForUserDto>> GetAllLanguageForUserInsert();
}