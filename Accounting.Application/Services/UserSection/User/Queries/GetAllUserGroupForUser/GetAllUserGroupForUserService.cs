using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserGroupForUser;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUserGroupForUser;

public class GetAllUserGroupForUserService: IGetAllUserGroupForUserService
{
    private IDataBaseContext _context;
    public GetAllUserGroupForUserService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllUserGroupForUserDto>> GetAllUserGroupForUser(ResultGetTokenDto resultGetTokenDto)
    {
        Guid LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        List<ResultGetAllUserGroupForUserDto> lstResultGetAllUserGroupForComboDto = _context.UserGroups.Select(x =>
            new ResultGetAllUserGroupForUserDto()
            {
                UserGroupId = x.ID,
                Name = x.UserGroupTranslates.FirstOrDefault(u => u.LanguageId == LanguageId)!=null ?
                    x.UserGroupTranslates.FirstOrDefault(u => u.LanguageId == LanguageId).Name : x.Name,
                ParentId=x.ParentId,
                IsNode= !_context.UserGroups.Any(xx => xx.ParentId == x.ID),
            }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllUserGroupForUserDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllUserGroupForComboDto
        };
    }
}