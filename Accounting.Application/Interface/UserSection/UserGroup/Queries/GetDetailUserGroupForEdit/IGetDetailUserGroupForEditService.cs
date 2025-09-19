using Accounting.Application.Services.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;

public interface IGetDetailUserGroupForEditService
{
    ResultDto<ResultGetDetailUserGroupForEditDto> DetailUserGroupForEdit(RequestGetDetailUserGroupForEditDto requestGetDetailUserGroupForEdit);
}