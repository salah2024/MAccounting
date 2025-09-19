using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllUsersWithUserGroupForAutoDoc;

public interface IGetAllUsersWithUserGroupForAutoDocService
{
    public ResultDto<List<ResultGetAllUsersWithUserGroupForAutoDocDto>> GetAllUsersWithUserGroupForAutoDoc();
}
