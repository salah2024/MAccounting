using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds
{
    public interface IGetAllOtherCallNumberWithCustomerPlaceInfoIdsService
    {
        ResultDto<List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto>>
            GetAllOtherCallNumberWithCustomerPlaceInfoIds(List<RequestGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto> lstRequest);
    }
}
