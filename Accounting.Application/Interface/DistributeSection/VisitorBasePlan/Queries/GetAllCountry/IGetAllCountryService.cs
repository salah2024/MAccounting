using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Queries.GetAllCountry;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.VisitorBasePlan.Queries.GetAllCountry
{
    public interface IGetAllCountryService
    {
        ResultDto<List<ResultGetAllCountryDto>> GetAllCountry();
    }
}
