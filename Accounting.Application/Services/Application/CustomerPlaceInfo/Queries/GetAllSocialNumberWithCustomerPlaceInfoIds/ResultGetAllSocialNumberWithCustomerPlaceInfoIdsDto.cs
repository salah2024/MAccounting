using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
public class ResultGetAllSocialNumberWithCustomerPlaceInfoIdsDto
{
    public Guid LinkId { get; set; }
    public Guid CustomerPlaceInfoId { get; set; }
    public Guid SocialLinkTypeId { get; set; }
    public string Target { get; set; }
    public string InsertDate { get; set; }
    public string UpdateTime { get; set; }
    public bool IsDeleted { get; set; }
}
