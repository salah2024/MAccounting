using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId
{
    public interface IGetAllMediaWithCustomerPlaceInfoIdService
    {
        ResultDto<List<ResultGetAllMediaWithCustomerPlaceInfoIdDto>> GetAllMediaWithCustomerPlaceInfoId(
            RequestGetAllMediaWithCustomerPlaceInfoIdDto request);
    }
}
