using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;

namespace Accounting.Application.Dtos;

public class GetDataForShowAllCustomerPlaceInfoByCustomerIdDto
{
    public List<ResultGetAllCustomerPlaceInfoWithCustomerIdDto> PlaceInfos { get; set; } = new();
    public string FullNameCustomer { get; set; } = null!;
}