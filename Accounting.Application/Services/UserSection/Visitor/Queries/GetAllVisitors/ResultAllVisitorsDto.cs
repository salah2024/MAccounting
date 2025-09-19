using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.VisitorSection.Visitor.Queries.GetAllVisitors;

public class ResultAllVisitorsDto
{
    public Guid VisitorId { get; set; }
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
    public string ImagePath { get; set; }
    public bool IsActive { get; set; }
    public bool IsLoginApp { get; set; }
    public string DefaultLanguageName { get; set; }
    public string Address { get; set; }
    public string strVisitorRoles { get; set; }
    public long NumberOfRegisteredCustomer { get; set; }
    public List<AllVisitorRolesDto> lstVisitorRoles { get; set; }
    public List<AllVisitorGroupsDto> lstVisitorGroups { get; set; }
    public List<AllVisitorGuildsDto> lstVisitorGuilds { get; set; }
    public List<UserInfoSocialNumberForGetAllVisitorDto> lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetAllVisitorDto> lstUserInfoOtherCallNumber { get; set; }
}

public class AllVisitorRolesDto
{
    public string RoleName { get; set; }
}
public class UserInfoSocialNumberForGetAllVisitorDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetAllVisitorDto
{
    public string Name { get; set; }
    public string Number { get; set; }
}