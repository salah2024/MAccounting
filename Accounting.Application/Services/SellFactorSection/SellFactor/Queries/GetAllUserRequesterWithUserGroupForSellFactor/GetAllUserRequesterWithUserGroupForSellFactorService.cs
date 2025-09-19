using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllUserRequesterWithUserGroupForSellFactor;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllUserRequesterWithUserGroupForSellFactor;



public class GetAllUserRequesterWithUserGroupForSellFactorService: IGetAllUserRequesterWithUserGroupForSellFactorService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllUserRequesterWithUserGroupForSellFactorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> getAllChild(List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> lstUserGroup, Guid? UserGroupId)
    {
        List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> currentUserGroup = _context.UserGroups.Where(x => x.ParentId == UserGroupId)
            .Select(item => new ResultGetAllUserRequesterWithUserGroupForSellFactorDto
            {
                Id = item.ID,
                Name = item.Name,
                ParentId = item.ParentId,
                IsUser = false
            }).ToList();

        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUserRequesterWithUserGroupForSellFactorDto item in currentUserGroup)
            {
                lstUserGroup.Add(item);
                getAllChild(lstUserGroup, item.Id);
            }
        }
        else
        {
            lstUserGroup.AddRange(GetUserInUserGroup(UserGroupId));
        }
        return lstUserGroup;
    }

    public List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> GetUserInUserGroup(Guid? UserGroupId)
    {
        List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> lstUsersInUserGroup =
            _context.UserInfoUserGroups.Include(x => x.UserInfo).Where(x => x.UserGroupId == UserGroupId)
                .Select(item => new ResultGetAllUserRequesterWithUserGroupForSellFactorDto
                {
                    Id = item.UserInfoId,
                    Name = item.UserInfo.FirstName + " " + item.UserInfo.LastName,
                    ParentId = UserGroupId,
                    IsUser = true
                }).ToList();
        return lstUsersInUserGroup;
    }

    public List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> GetUserInUserGroup(Guid UserGroupId)
    {
        List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUserRequesterWithUserGroupForSellFactorDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = UserGroupId,
                IsUser = true,
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Contains(UserGroupId)).ToList();
        return lstUsersInUserGroup;
    }
    public List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> GetUserInUserGroup2(Guid UserGroupId)
    {
        List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUserRequesterWithUserGroupForSellFactorDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = null,
                IsUser = true,
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Count == 0).ToList();
        return lstUsersInUserGroup;
    }


    public ResultDto<List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto>>
        GetAllUserRequesterWithUserGroupForSellFactor()
    {
        //List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> lstUserGroups = _context.UserInfoUserGroups
        //    .Select(item => new ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto
        //    {
        //        Id = item.UserGroup.ID,
        //        Name = item.UserGroup.Name,
        //        ParentId = null,
        //        IsUser = false
        //    }).ToList();

        List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto> lstUserGroup
            = new List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto>();

        //foreach (var item in lstUserGroups)
        //{
        //lstUserGroup.Add(item);
        lstUserGroup = getAllChild(lstUserGroup, new Guid());
        lstUserGroup.AddRange(GetUserInUserGroup2(new Guid()));
        //}

        if (lstUserGroup.Count() > 0)
        {
            return new ResultDto<List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = lstUserGroup,
                ListCount = lstUserGroup.Count()
            };
        }
        else
        {
            string strMessage = "The list is empty";
            return new ResultDto<List<ResultGetAllUserRequesterWithUserGroupForSellFactorDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = null
            };
        }
    }
}