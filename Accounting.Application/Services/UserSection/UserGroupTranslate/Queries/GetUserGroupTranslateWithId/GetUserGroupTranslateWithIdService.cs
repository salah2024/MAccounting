using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;

public class GetUserGroupTranslateWithIdService: IGetUserGroupTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetUserGroupTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetUserGroupTranslateWithIdDto> GetUserGroupTranslateWithId(RequestGetUserGroupTranslateWithIdDto reqFrm)
    {
        ResultGetUserGroupTranslateWithIdDto GetUserGroup = _context.UserGroupTranslates
            .Where(u => u.ID == reqFrm.UserGroupTranslateId)
            .Select(item => new ResultGetUserGroupTranslateWithIdDto()
            {
                Name = item.Name,
                Description = item.Description,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetUserGroupTranslateWithIdDto>()
        {
            IsSuccess = true,
            Message = "The record found",
            Data = GetUserGroup
        };
    }
}