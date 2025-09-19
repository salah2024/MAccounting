using Accounting.Application.Services.Common.GetAllOffType;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllOffTypeForProductModelSellFactorInsert;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Common.GetAllOffType;

public interface IGetAllOffTypeService
{
    Task<ResultDto<List<ResultGetAllOffTypeDto>>> GetAllOffType();
}
