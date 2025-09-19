using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails;



public class GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService: IGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService
{
    private readonly IDataBaseContext _context;
    public GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService(IDataBaseContext context)
    {
        _context = context;
    }
    public List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>
        getAllChild(List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> lstUserGroup, Guid UserGroupId)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> currentUserGroup =
            new List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto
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
                .Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }

        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto item in currentUserGroup)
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
    public List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> GetUserInUserGroup(Guid UserGroupId)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = UserGroupId,
                IsUser = true,
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Contains(UserGroupId)).ToList();
        return lstUsersInUserGroup;
    }
    public List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> GetUserInUserGroup2(Guid UserGroupId)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto
            {
                Id = item.Id,
                Name = item.FirstName + " " + item.LastName,
                ParentId = null,
                IsUser = true,
                lstGroups = item.UserInfoUserGroups.Select(x => x.UserGroupId).ToList(),
            }).Where(x => x.lstGroups.Count == 0).ToList();
        return lstUsersInUserGroup;
    }

    public ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>>
        GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails(RequestGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto Request)
    {
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> lstAccountingHeadUserGroups = _context.AccountingHeadUserGroups.Include(x=>x.UserGroup)
            .Where(x => x.AccountingHeadId == Request.AccountingHeadId).Select(item => new ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto
            {
                Id = item.UserGroup.ID,
                Name = item.UserGroup.Name,
                ParentId = null,
                IsUser = false
            }).ToList();
            
        List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto> lstUserGroup
            = new List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>();

        foreach (var item in lstAccountingHeadUserGroups)
        {
            lstUserGroup.Add(item);
            lstUserGroup = getAllChild(lstUserGroup, item.Id);
            lstUserGroup.AddRange(GetUserInUserGroup2(new Guid()));
        }

        if (lstUserGroup.Count() > 0)
        {
            return new ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>>()
            {
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
                Data = lstUserGroup,
                ListCount= lstUserGroup.Count()
            };
        }
        else
        {
            string strMessage = "The list is empty";
            return new ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>()
            };
        }
    }
}