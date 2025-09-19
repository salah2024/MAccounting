using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomers;

public class ResultAllCustomersIraqDto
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
    public List<AllCustomerRolesIraqDto>? lstCustomerRoles { get; set; }
    public List<AllCustomerGroupsIraqDto>? lstCustomerGroups { get; set; }
    public List<AllCustomerGuildsIraqDto>? lstCustomerGuilds { get; set; }
    public List<AllCustomerPlaceInfoIraqDto>? lstCustomerPlaceInfos { get; set; }
    public List<CreditLimitForCustomerActiveForCustomerListIraqDto>? lstCreditLimits { get; set; }
    public List<UserInfoSocialNumberForGetAllCustomerIraqDto>? lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetAllCustomerIraqDto>? lstUserInfoOtherCallNumber { get; set; }
}

public class UserInfoSocialNumberForGetAllCustomerIraqDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetAllCustomerIraqDto
{
    public string Name { get; set; }
    public string Number { get; set; }
}