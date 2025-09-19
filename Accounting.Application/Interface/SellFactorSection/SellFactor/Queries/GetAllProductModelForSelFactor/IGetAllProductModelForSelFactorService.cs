using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllProductModelForSelFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllProductModelForSelFactor
{
	public interface IGetAllProductModelForSelFactorService
	{
		ResultDto<ResultGetAllProductModelForSelFactorDto> GetAllProductModelForSelFactor(RequestGetAllProductModelForSelFactorDto request);
	}
}
