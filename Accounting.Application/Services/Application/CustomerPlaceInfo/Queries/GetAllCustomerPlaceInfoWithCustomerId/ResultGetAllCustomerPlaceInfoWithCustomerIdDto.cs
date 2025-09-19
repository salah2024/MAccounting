
namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;

public class ResultGetAllCustomerPlaceInfoWithCustomerIdDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public string Name { get; set; }
    public int PersonnelCount { get; set; }
    public int SocialCount { get; set; }
    public int PhotoCount { get; set; }
    public int VideoCount { get; set; }
    public int FactorCount { get; set; }
    public bool IsConfirm { get; set; }
    /// <summary>
    /// صنف مغازه
    /// </summary>
    public string GuildTitle { get; set; }
}