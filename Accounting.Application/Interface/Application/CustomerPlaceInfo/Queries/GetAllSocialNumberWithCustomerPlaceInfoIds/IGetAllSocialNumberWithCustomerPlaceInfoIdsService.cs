using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
public interface IGetAllSocialNumberWithCustomerPlaceInfoIdsService
{
    Task<ResultDto<List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdsDto>>>
        GetAllSocialNumberWithCustomerPlaceInfoIds(List<RequestGetAllSocialNumberWithCustomerPlaceInfoIdsDto> lstRequest);
}
