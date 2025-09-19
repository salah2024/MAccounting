using Accounting.Application.Services.Application.Statistics.GetStatisticsByVisitorAndCity;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Application.Statistics.GetStatisticsByVisitorAndCity;

public interface IGetStatisticsByVisitorAndCityService
{
    Task<ResultDto<ResultGetStatisticsByVisitorAndCityDto>> GetStatisticsByVisitorAndCityAsync(RequestGetStatisticsByVisitorAndCityDto request);
}
