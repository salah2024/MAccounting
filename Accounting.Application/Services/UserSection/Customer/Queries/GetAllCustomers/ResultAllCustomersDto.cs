using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;

public class ResultAllCustomersDto
{
    public Guid CustomerId { get; set; }
    public string? VisitorName { get; set; }
    [Display(Name = "نام کاربری")]
    public string? UserName { get; set; }
    [Display(Name = "ایمیل")]
    public string? Email { get; set; }
    [Display(Name = "نام")]
    public string? FirstName { get; set; }
    [Display(Name = "نام خانوادگی")]
    public string? LastName { get; set; }
    [Display(Name = "نام نمایشی")]
    public string? DisplayName { get; set; }
    public DateTime? BirthDate { get; set; }
    [Display(Name = "شماره موبایل")]
    public string? Mobile { get; set; }
    public string? NationalCode { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; }
    public bool IsConfirm { get; set; }
    public string? DefaultLanguageName { get; set; }
    public string? Address { get; set; }
    public string? strCustomerRoles { get; set; }
    public Guid? CreatorId { get; set; }
    public string? CurrentCurrencyName { get; set; }
    public DateTime InsertDateTime { get; set; }
    public List<AllCustomerRolesDto>? lstCustomerRoles { get; set; }
    public List<AllCustomerGroupsDto>? lstCustomerGroups { get; set; }
    public List<AllCustomerGuildsDto>? lstCustomerGuilds { get; set; }
    public List<AllCustomerPlaceInfoDto>? lstCustomerPlaceInfos { get; set; }
    public List<CreditLimitForCustomerActiveForCustomerListDto>? lstCreditLimits { get; set; }
    public List<UserInfoSocialNumberForGetAllCustomerDto>? lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetAllCustomerDto>? lstUserInfoOtherCallNumber { get; set; }
}

public class UserInfoSocialNumberForGetAllCustomerDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetAllCustomerDto
{
    public string Name { get; set; }
    public string Number { get; set; }
}