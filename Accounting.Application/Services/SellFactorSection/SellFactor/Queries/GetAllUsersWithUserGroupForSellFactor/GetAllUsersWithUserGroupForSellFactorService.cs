using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllUsersWithUserGroupForSellFactor;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllUsersWithUserGroupForSellFactor;

public class GetAllUsersWithUserGroupForSellFactorService: IGetAllUsersWithUserGroupForSellFactorService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllUsersWithUserGroupForSellFactorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public List<ResultGetAllUsersWithUserGroupForSellFactorDto> getAllChild(List<ResultGetAllUsersWithUserGroupForSellFactorDto> lstUserGroup, Guid UserGroupId,Guid RoleId)
    {
        List<ResultGetAllUsersWithUserGroupForSellFactorDto> currentUserGroup =
            new List<ResultGetAllUsersWithUserGroupForSellFactorDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUsersWithUserGroupForSellFactorDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }
        else
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == UserGroupId)
                .Select(item => new ResultGetAllUsersWithUserGroupForSellFactorDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }
        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUsersWithUserGroupForSellFactorDto item in currentUserGroup)
            {
                lstUserGroup.Add(item);
                getAllChild(lstUserGroup, item.Id,RoleId);
            }
        }
        else
        {
            lstUserGroup.AddRange(GetUserInUserGroup(UserGroupId,RoleId));
        }
        return lstUserGroup;
    }

    public List<ResultGetAllUsersWithUserGroupForSellFactorDto> GetUserInUserGroup(Guid UserGroupId, Guid RoleId)
    {
        List<ResultGetAllUsersWithUserGroupForSellFactorDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForSellFactorDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = UserGroupId,
                IsUser = true,
                lstRoles = item.UserInRoles.Select(x => x.RoleId).ToList(),
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Contains(UserGroupId) && x.lstRoles.Contains(RoleId)).ToList();
        return lstUsersInUserGroup;
    }
    public List<ResultGetAllUsersWithUserGroupForSellFactorDto> GetUserInUserGroup2(Guid UserGroupId, Guid RoleId)
    {
        List<ResultGetAllUsersWithUserGroupForSellFactorDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForSellFactorDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = null,
                IsUser = true,
                lstRoles = item.UserInRoles.Select(x => x.RoleId).ToList(),
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Count == 0 && x.lstRoles.Contains(RoleId)).ToList();
        return lstUsersInUserGroup;
    }


    public ResultDto<List<ResultGetAllUsersWithUserGroupForSellFactorDto>>
        GetAllUsersWithUserGroupForSellFactor()
    {
        //List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> lstUserGroups = _context.UserInfoUserGroups
        //    .Select(item => new ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto
        //    {
        //        Id = item.UserGroup.ID,
        //        Name = item.UserGroup.Name,
        //        ParentId = null,
        //        IsUser = false
        //    }).ToList();

        clsRole Role = _context.Roles.Where(x => x.Name.ToLower() == "customer").FirstOrDefault();
        List<ResultGetAllUsersWithUserGroupForSellFactorDto> lstUserGroup
            = new List<ResultGetAllUsersWithUserGroupForSellFactorDto>();

        //foreach (var item in lstUserGroups)
        //{
        //    lstUserGroup.Add(item);
        lstUserGroup = getAllChild(lstUserGroup, new Guid(),Role.Id);
        lstUserGroup.AddRange(GetUserInUserGroup2(new Guid(), Role.Id));
        //}

        if (lstUserGroup.Count() > 0)
        {
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForSellFactorDto>>()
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
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForSellFactorDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = null
            };
        }
    }
}