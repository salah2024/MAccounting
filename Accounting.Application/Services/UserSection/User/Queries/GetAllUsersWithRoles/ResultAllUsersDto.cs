using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUsersWithRoles;

public class ResultAllUsersDto
{
    public Guid UserId { get; set; }
    [Display(Name = "نام کاربری")]
    public string UserName { get; set; }
    [Display(Name = "ایمیل")]
    public string? Email { get; set; }
    [Display(Name = "نام")]
    public string FirstName { get; set; }
    [Display(Name = "نام خانوادگی")]
    public string LastName { get; set; }
    [Display(Name = "نام نمایشی")]
    public string DisplayName { get; set; }
    public DateTime? BirthDate { get; set; }
    [Display(Name = "شماره موبایل")]
    public string Mobile { get; set; }
    public string NationalCode { get; set; }
    //public string ImagePath { get; set; }
    public bool IsActive { get; set; }
    public string UserGroupName { get; set; }
    public string DefaultLanguageName { get; set; }
    public string Address { get; set; }
    public List<AllUserRolesDto> lstUserRoles { get; set; }
    //public decimal DebtorAmount { get; set; }
    //public decimal CreditorAmount { get; set; }
    public decimal DifferenceAmount { get; set; }
    public string Diagnosis { get; set; }
    public string CurrentCurrencyName { get; set; }
    //public List<AllUserGuildsDto> lstUserGuilds { get; set; }
    //public List<AllCustomerPlaceInfoDto> lstCustomerPlaceInfos { get; set; }
    //public List<CreditLimitForCustomerActiveForUserListDto> lstCreditLimits { get; set; }
    public List<AllUserGroupsDto> lstUserGroups { get; set; }
    public List<UserInfoSocialNumberForGetAllUserWithRolesDto> lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetAllUserWithRolesDto> lstUserInfoOtherCallNumber { get; set; }
}
public class UserInfoSocialNumberForGetAllUserWithRolesDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetAllUserWithRolesDto
{
    public string Name { get; set; }
    public string Number { get; set; }
}