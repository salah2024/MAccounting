using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllProductModelForSelFactor
{
	public class ResultGetAllProductModelForSelFactorDto
	{
		public Guid ProductModelId { get; set; }
		public bool IsExistProduct { get; set; }

		public List<ProductModelSellFactorForInsertSellFactorDto> ProductModelSellFactorForInsertSellFactorDto { get; set; }
	}
}
