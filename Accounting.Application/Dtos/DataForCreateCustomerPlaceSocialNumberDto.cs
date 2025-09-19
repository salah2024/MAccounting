using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
using Accounting.Application.Services.UserSection.User.Queries.GetSocialTypeForInsertUser;

namespace Accounting.Application.Dtos;

public class DataForCreateCustomerPlaceSocialNumberDto
{
    public string CustomerFullName { get; set; }
    public string CustomerPlaceName { get; set; }
    public List<ResultGetSocialTypeForInsertUserDto> SocialTypes { get; set; }
    public List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdDto> SocialNumbers { get; set; }
}