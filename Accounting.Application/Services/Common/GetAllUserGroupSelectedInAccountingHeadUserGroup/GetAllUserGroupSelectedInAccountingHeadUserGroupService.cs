using Accounting.Application.Interface.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using RacoSoft.Common.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;

public class GetAllUserGroupSelectedInAccountingHeadUserGroupService(IDataBaseContext context) : IGetAllUserGroupSelectedInAccountingHeadUserGroupService
{
    private readonly IDataBaseContext _context = context;

    public List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>
        getAllChild(List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> lstUserGroup, Guid UserGroupId)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> currentUserGroup =
            new List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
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
                .Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }

        //if (currentUserGroup.Count != 0)
        //{
        //    foreach (ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto item in currentUserGroup)
        //    {
        //        lstUserGroup.Add(item);
        //        getAllChild(lstUserGroup, item.Id);
        //    }
        //}
        //else
        //{
        //    lstUserGroup.AddRange(GetUserInUserGroup(UserGroupId));
        //}
        return lstUserGroup;
    }
    public List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> GetUserInUserGroup(Guid UserGroupId)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = UserGroupId,
                IsUser = true,
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Contains(UserGroupId)).ToList();
        return lstUsersInUserGroup;
    }
    public List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> GetUserInUserGroup2(Guid UserGroupId)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = null,
                IsUser = true,
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Count == 0).ToList();
        return lstUsersInUserGroup;
    }

    public ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>>
        GetAllUserGroupSelectedInAccountingHeadUserGroup(RequestGetAllUserGroupSelectedInAccountingHeadUserGroupDto Request)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> lstAccountingHeadUserGroups = _context.AccountingHeadUserGroups.Include(x => x.UserGroup)
            .Where(x => x.AccountingHeadId == Request.AccountingHeadId).Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
            {
                Id = item.UserGroup.ID,
                Name = item.UserGroup.Name,
                ParentId = null,
                IsUser = false
            }).ToList();

        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> lstUserGroup
                 = new List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>();
        foreach (var item in lstAccountingHeadUserGroups)
        {
            lstUserGroup.Add(item);
            lstUserGroup = getAllChild(lstUserGroup, item.Id);
        }

        List<Guid> lstUserGroupIds = lstUserGroup.Select(x => x.Id).ToList();

        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> userInfoUserGroups = _context.UserInfoUserGroups.Include(x => x.UserInfo)
            .Where(x => lstUserGroupIds.Contains(x.UserGroupId))
            .Where(x => x.UserInfo.FirstName.Contains(Request.Filter) || x.UserInfo.LastName.Contains(Request.Filter))
             .Select(z => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
             {
                 Id = z.UserInfoId,
                 Name = z.UserInfo.FirstName + " " + z.UserInfo.LastName,
                 ParentId = z.UserGroupId,
                 IsUser = true,
             }).ToList();
        lstUserGroup.AddRange(userInfoUserGroups);


        //List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> lstAccountingHeadUserGroups = _context.AccountingHeadUserGroups.Include(x => x.UserGroup)
        //    .Where(x => lstAHUserGroupIds.Contains(x.AccountingHeadId)).Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
        //    {
        //        Id = item.UserGroup.ID,
        //        Name = item.UserGroup.Name,
        //        ParentId = null,
        //        IsUser = false
        //    }).ToList();

        //List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto> lstUserGroup
        //    = new List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>();

        //foreach (var item in lstAccountingHeadUserGroups)
        //{
        //    lstUserGroup.Add(item);
        //    lstUserGroup = getAllChild(lstUserGroup, item.Id);
        //    lstUserGroup.AddRange(GetUserInUserGroup2(new Guid()));
        //}

        if (lstUserGroup.Count() > 0)
        {
            return new ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>>()
            {
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
                Data = lstUserGroup,
                ListCount = lstUserGroup.Count()
            };
        }
        else
        {
            string strMessage = "The list is empty";
            return new ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>()
            };
        }
    }
}
