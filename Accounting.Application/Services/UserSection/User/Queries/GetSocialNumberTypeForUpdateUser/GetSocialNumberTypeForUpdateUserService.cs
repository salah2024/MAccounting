using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetSocialNumberTypeForUpdateUser;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetSocialNumberTypeForUpdateUser;

public class GetSocialNumberTypeForUpdateUserService: IGetSocialNumberTypeForUpdateUserService
{
    private IDataBaseContext _context;

    public GetSocialNumberTypeForUpdateUserService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetSocialNumberTypeForUpdateUserDto>> GetSocialNumberTypeForUpdateUser()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "socialnumbertype")
            .Select(x => new ResultGetSocialNumberTypeForUpdateUserDto()
            {
                Id = x.ID,
                Name = x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetSocialNumberTypeForUpdateUserDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}