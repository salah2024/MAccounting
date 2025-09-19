using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaByIds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithIds
{
    public interface IGetAllMediaWithIdsService
    {
        ResultDto<List<ResultGetAllMediaWithIdsDto>> GetAllMediaWithIds(List<RequestGetAllMediaWithIdsDto> lstRequest);
    }
}
