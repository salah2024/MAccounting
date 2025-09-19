using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Forms;

public class InsertNewCustomerPlaceInfoFrm
{
    [Required]
    public Guid CustomerPlaceInfoId { get; set; }
    [Required]
    public Guid CustomerId { get; set; }
    [Required]
    public Guid CreatorId { get; set; }
    [Required]
    public Guid CityId { get; set; }
    [Required]
    public Guid AreaId { get; set; }
    [Required]
    public Guid RouteId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    [Required]
    public string PostalCode { get; set; }
    [Required]
    public decimal Lng { get; set; }
    [Required]
    public decimal Lat { get; set; }
    [Required]
    public Guid GuildId { get; set; }
    [Required]
    public Guid ClassId { get; set; }
    public bool IsLegalCustomer { get; set; }
    public string? RegisterCode { get; set; }
    public string? NationalCode { get; set; }
    public string? EconomicCode { get; set; }
    [Required]
    public string Phone { get; set; }
    [Required]
    public bool IsHasLicense { get; set; }
    public Guid? IsOwnerShipId { get; set; }
    [Required]
    public bool IsWholeSeller { get; set; }
    [Required]
    public decimal Metrazh { get; set; }
    [Required]
    public bool IsOwnerShip { get; set; }
    public List<string>? Keywords { get; set; }
    public int? personnelCount { get; set; }
    public bool? isAnyPhoto { get; set; }
    public bool? isAnyVideo { get; set; }
    public List<string>? lstAllSocialMediaTypeIds { get; set; }
    public double? MaxOrderSize { get; set; }
    public string? AreaTitle { get; set; }
    public string? RouteTitle { get; set; }
    public string? GuildTitle { get; set; }
    public string? ClassTitle { get; set; }
    public string? OwnerShipTitle { get; set; }
       


        
        
        
       
   //public RequestCompanyUpSertCustomerPlaceInfoDto CompanyInfo { get; set; }

        
}