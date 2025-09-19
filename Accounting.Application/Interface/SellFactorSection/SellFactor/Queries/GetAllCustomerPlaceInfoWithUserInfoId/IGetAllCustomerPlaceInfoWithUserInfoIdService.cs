using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;

public interface IGetAllCustomerPlaceInfoWithUserInfoIdService
{
    ResultDto<List<ResultGetAllCustomerPlaceInfoWithUserInfoIdDto>> GetAllCustomerPlaceInfoWithUserInfoId(RequestGetAllCustomerPlaceInfoWithUserInfoIdDto request);
}
