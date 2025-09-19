using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllUsersWithUserGroupForStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllUsersWithUserGroupForStoreHouseReceipt;

public class GetAllUsersWithUserGroupForStoreHouseReceiptService(IDataBaseContext context) : IGetAllUsersWithUserGroupForStoreHouseReceiptService
{
    private readonly IDataBaseContext _context = context;

    public List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> getAllChild(List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> lstUserGroup, Guid UserGroupId, Guid RoleId)
    {
        List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> currentUserGroup =
            new List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto>();
        if (UserGroupId == new Guid())
        {
            currentUserGroup = _context.UserGroups.Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto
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
                .Select(item => new ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto
                {
                    Id = item.ID,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    IsUser = false
                }).ToList();
        }
        if (currentUserGroup.Count != 0)
        {
            foreach (ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto item in currentUserGroup)
            {
                lstUserGroup.Add(item);
                getAllChild(lstUserGroup, item.Id, RoleId);
            }
        }
        else
        {
            lstUserGroup.AddRange(GetUserInUserGroup(UserGroupId, RoleId));
        }
        return lstUserGroup;
    }

    public List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> GetUserInUserGroup(Guid UserGroupId, Guid RoleId)
    {
        List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto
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
    public List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> GetUserInUserGroup2(Guid UserGroupId, Guid RoleId)
    {
        List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> lstUsersInUserGroup =
            _context.Users.Select(item => new ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto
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

    public ResultDto<List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto>>
        GetAllUsersWithUserGroupForStoreHouseReceipt()
    {
        //List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> lstUserGroups = _context.UserInfoUserGroups
        //    .Select(item => new ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto
        //    {
        //        Id = item.UserGroup.ID,
        //        Name = item.UserGroup.Name,
        //        ParentId = null,
        //        IsUser = false
        //    }).ToList();

        clsRole? Role = _context.Roles.Where(x => x.Name.ToLower() == "supplier").FirstOrDefault();

        List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto> lstUserGroup
            = new List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto>();

        //foreach (var item in lstUserGroups)
        //{
        //    lstUserGroup.Add(item);
        lstUserGroup = getAllChild(lstUserGroup, new Guid(), Role.Id);
        lstUserGroup.AddRange(GetUserInUserGroup2(new Guid(), Role.Id));
        //}

        if (lstUserGroup.Count() > 0)
        {
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto>>()
            {
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
                Data = lstUserGroup,
                ListCount = lstUserGroup.Count()
            };
        }
        else
        {
            string strMessage = ConstantKeys.ListEmpty;// "The list is empty";
            return new ResultDto<List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = null
            };
        }
    }
}