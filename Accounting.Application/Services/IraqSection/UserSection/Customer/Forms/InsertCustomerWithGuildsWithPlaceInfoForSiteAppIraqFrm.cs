using System.ComponentModel.DataAnnotations;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;

public class InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqFrm
{
    public Guid NationalityId { get; set; }
    public Guid LanguageId { get; set; }
    [Display(Name = "FirstName")]
    [Required(ErrorMessage = "The firstname cannot be empty")]
    public string FirstName { get; set; }
    [Display(Name = "LastName")]
    public string LastName { get; set; }
    public bool Gender { get; set; }
    [Display(Name = "MobileNumber")]
    //[MaxLength(11)]
    //[Required(ErrorMessage = "The mobile number cannot be empty")]
    //[RegularExpression("[0]{1}[9]{1}[0-9]{9}", ErrorMessage = "The mobile number is not valid")]
    [RegularExpression("^[0-9]*$", ErrorMessage = "The mobile number is not valid")]
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public Guid? CreatorId { get; set; }
    [MaxLength(10)]
    [Display(Name = "NationalCode")]
    public string? NationalCode { get; set; }
    public List<Guid> GuildId { get; set; }
    //public List<RequestCustomerGuildListForInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto> lstCustomerGuild { get; set; }
    public RequestPlaceinfoListForInsertCustomerWithGuildsWithPlaceinfoWithMediaForSiteAppIraqDto PlaceInfo { get; set; }
    // public RequestCustomerPlaceMediaForInsertCustomerDto PlaceMedia { get; set; }
    public bool IsLegal { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    //public List<Guid> lstSocialId { get; set; }
    // public List<string> lstSocialNumber { get; set; }
    public List<RequestSocialNumberForInsertCustomerIraqDto> lstSocial { get; set; }
    public List<IFormFile> File { get; set; }

}