using Accounting.Application.Services.Common.GetProfitRatePercentageDefault;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Common.GetProfitRatePercentageDefault;

public interface IGetProfitRatePercentageDefaultService
{
    Task<ResultDto<GetProfitRatePercentageDefaultDto>> GetProfitRatePercentageDefault();
}
