using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetails;

public class ResultUserAllDetailsDto
{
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
    public decimal PercentOff { get; set; }
    public string ImagePath { get; set; }
    public bool IsActive { get; set; }
    public string GenderTitle { get; set; }
    public string UserGroupName { get; set; }
    public string DefaultLanguageName { get; set; }
    public List<AllUserRolesForDetailsDto> lstUserRoles { get; set; }
    public List<AllUserGuildsForDetailsDto> lstGuilds { get; set; }
    public List<CreditLimitForCustomerActiveForDetailsDto> lstCreditLimits { get; set; }
    public List<AllCustomerPlaceInfoForDetailsDto> lstCustomerPlaceInfos { get; set; }
}