using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllUsersWithUserGroupForAutoDoc;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllUsersWithUserGroupForAutoDoc;

public class GetAllUsersWithUserGroupForAutoDocService : IGetAllUsersWithUserGroupForAutoDocService
{
    private readonly IDataBaseContext _context;

    public GetAllUsersWithUserGroupForAutoDocService(IDataBaseContext context)
    {
        _context = context;
    }

    public List<ResultGetAllUsersWithUserGroupForAutoDocDto> getAllChild(List<ResultGetAllUsersWithUserGroupForAutoDocDto> lstUserGroup, Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAutoDocDto> currentUserGroup =
            new List<ResultGetAllUsersWithUserGroupForAutoDocDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUsersWithUserGroupForAutoDocDto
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
                .Select(item => new ResultGetAllUsersWithUserGroupForAutoDocDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }
        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUsersWithUserGroupForAutoDocDto item in currentUserGroup)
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

    public List<ResultGetAllUsersWithUserGroupForAutoDocDto>
        GetAllUsersWithUserGroupForAutoDoc(List<ResultGetAllUsersWithUserGroupForAutoDocDto> lstUserGroup, Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAutoDocDto> currentUserGroup =
            new List<ResultGetAllUsersWithUserGroupForAutoDocDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUsersWithUserGroupForAutoDocDto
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
                .Select(item => new ResultGetAllUsersWithUserGroupForAutoDocDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }
        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUsersWithUserGroupForAutoDocDto item in currentUserGroup)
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

    public List<ResultGetAllUsersWithUserGroupForAutoDocDto> GetUserInUserGroup(Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAutoDocDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForAutoDocDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = UserGroupId,
                IsUser = true,
                lstRoles = item.UserInRoles.Select(x => new RolesForAllUsersAutoDocDto
                {
                    RoleId = x.RoleId,
                    RoleName = x.Role.Name
                }).ToList(),
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Contains(UserGroupId)).ToList();
        return lstUsersInUserGroup;
    }
    public List<ResultGetAllUsersWithUserGroupForAutoDocDto> GetUserInUserGroup2(Guid UserGroupId)
    {
        List<ResultGetAllUsersWithUserGroupForAutoDocDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForAutoDocDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = null,
                IsUser = true,
                lstRoles = item.UserInRoles.Select(x => new RolesForAllUsersAutoDocDto
                {
                    RoleId = x.RoleId,
                    RoleName = x.Role.Name
                }).ToList(),
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Count == 0).ToList();
        return lstUsersInUserGroup;
    }


    public ResultDto<List<ResultGetAllUsersWithUserGroupForAutoDocDto>>
        GetAllUsersWithUserGroupForAutoDoc()
    {
        clsRole Role = _context.Roles.Where(x => x.Name.ToLower() == "customer").FirstOrDefault();
        List<ResultGetAllUsersWithUserGroupForAutoDocDto> lstUserGroup
            = new List<ResultGetAllUsersWithUserGroupForAutoDocDto>();

        lstUserGroup = getAllChild(lstUserGroup, new Guid());
        lstUserGroup.AddRange(GetUserInUserGroup2(new Guid()));

        if (lstUserGroup.Count() > 0)
        {
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForAutoDocDto>>()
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
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForAutoDocDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = null
            };
        }
    }
}