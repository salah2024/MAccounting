using System.ComponentModel.DataAnnotations;
using Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;

public class ResultGetAllCustomerWithCreatorIdIraqDto
{
    public Guid CustomerId { get; set; }
    [Display(Name = "نام کاربری")]
    public string CustomerName { get; set; }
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
    public string DefaultLanguageName { get; set; }
    public string Address { get; set; }
    public List<AllCustomerGroupsDto> lstCustomerGroups { get; set; }
    public List<AllCustomerGuildsDto> lstCustomerGuilds { get; set; }
    public List<AllCustomerPlaceInfoDto> lstCustomerPlaceInfos { get; set; }
    public List<CreditLimitForCustomerActiveForCustomerListDto> lstCreditLimits { get; set; }
}