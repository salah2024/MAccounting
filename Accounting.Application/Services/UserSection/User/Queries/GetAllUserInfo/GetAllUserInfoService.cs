using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserInfo;
using Accounting.Application.Interface.OtherSection.Context;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUserInfo;

public class GetAllUserInfoService: IGetAllUserInfoService
{
    private readonly IDataBaseContext _context;

    public GetAllUserInfoService(IDataBaseContext context)
    {
        _context = context;
    }
    public List<ResultGetAllUserInfoDto> GetAllUserInfo()
    {
        var result = _context.Users.Select(item => new ResultGetAllUserInfoDto()
        {
            UserId = item.Id,
            FirstName = item.FirstName,
            LastName = item.LastName,
            Mobile = item.PhoneNumber,
            Email = item.Email,
            Gender = item.Gender,
            DisplayName = item.DisplayName,
            IsActive = item.IsActive,
            BirthDate = item.BirthDate,
            NationalCode = item.NationalCode,
            lstUserInfoOtherCallNumber = item.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetAllUserDto
            {
                Name = item.Name,
                Number = item.Number
            }).ToList(),
            lstUserInfoSocialNumber = item.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetAllUserDto
            {
                TypeId = item.TypeId,
                Number = item.Number,
            }).ToList()
        }).AsQueryable();
        return result.ToList();
    }
}