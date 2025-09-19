using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;

public class GetAllUsersWithUserGroupForAllPersonsAccountService : IGetAllUsersWithUserGroupForAllPersonsAccountService
{
    private readonly IDataBaseContext _context;

    public GetAllUsersWithUserGroupForAllPersonsAccountService(IDataBaseContext context)
    {
        _context = context;
    }

    public List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> getAllChild(List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> lstUserGroup, Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> currentUserGroup =
            new List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUsersWithUserGroupForAllPersonsAccountDto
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
                .Select(item => new ResultGetAllUsersWithUserGroupForAllPersonsAccountDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }
        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUsersWithUserGroupForAllPersonsAccountDto item in currentUserGroup)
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

    public List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto>
        GetAllUsersWithUserGroupForAllPersonsAccount(List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> lstUserGroup, Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> currentUserGroup =
            new List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUsersWithUserGroupForAllPersonsAccountDto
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
                .Select(item => new ResultGetAllUsersWithUserGroupForAllPersonsAccountDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }
        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUsersWithUserGroupForAllPersonsAccountDto item in currentUserGroup)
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

    public List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> GetUserInUserGroup(Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForAllPersonsAccountDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = UserGroupId,
                IsUser = true,
                lstRoles = item.UserInRoles.Select(x => new RolesForAllUsersAllPersonsAccountDto
                {
                    RoleId = x.RoleId,
                    RoleName = x.Role.Name
                }).ToList(),
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Contains(UserGroupId)).ToList();
        return lstUsersInUserGroup;
    }
    public List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> GetUserInUserGroup2(Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForAllPersonsAccountDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = null,
                IsUser = true,
                lstRoles = item.UserInRoles.Select(x => new RolesForAllUsersAllPersonsAccountDto
                {
                    RoleId = x.RoleId,
                    RoleName = x.Role.Name
                }).ToList(),
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Count == 0).ToList();
        return lstUsersInUserGroup;
    }


    public ResultDto<List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto>>
        GetAllUsersWithUserGroupForAllPersonsAccount()
    {
        clsRole Role = _context.Roles.Where(x => x.Name.ToLower() == "customer").FirstOrDefault();
        List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto> lstUserGroup
            = new List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto>();

        lstUserGroup = getAllChild(lstUserGroup, new Guid());
        lstUserGroup.AddRange(GetUserInUserGroup2(new Guid()));

        if (lstUserGroup.Count() > 0)
        {
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto>>()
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
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForAllPersonsAccountDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = null
            };
        }
    }
}