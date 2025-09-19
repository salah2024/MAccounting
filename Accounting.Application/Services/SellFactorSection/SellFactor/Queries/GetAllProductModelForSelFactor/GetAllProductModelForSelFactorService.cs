using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllProductModelForSelFactor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.StorehouseSection.Product.Queries.GetAllPricingTypeForInsertProduct;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllProductModelForSelFactor
{
	public class GetAllProductModelForSelFactorService:IGetAllProductModelForSelFactorService
	{
		private IDataBaseContext _context;

		public GetAllProductModelForSelFactorService(IDataBaseContext context)
		{
			_context = context;
		}
		public ResultDto<ResultGetAllProductModelForSelFactorDto> GetAllProductModelForSelFactor(RequestGetAllProductModelForSelFactorDto request)
		{
			List<ResultGetAllProductModelForSelFactorDto>  result = _context.ProductModels.Include(p => p.ProductModelStockSellFactors)
				.Where(p => p.ID == request.ProductModelId).AsEnumerable()
				.Select(p => new ResultGetAllProductModelForSelFactorDto()
				{
					IsExistProduct = true,
					ProductModelId = request.ProductModelId,
					ProductModelSellFactorForInsertSellFactorDto = p.ProductModelSellFactors.Select(pp=>new ProductModelSellFactorForInsertSellFactorDto()
					{
						Count = pp.Count,
						StorehouseId = pp.StorehouseId
					}).ToList()
				}).ToList();
			//foreach (var item in result)
			//{
			//	foreach (var item1 in item.ProductModelSellFactorForInsertSellFactorDto)
			//	{
			//		item1.Count;
			//	}
			//}
			

			
			





			/*var result = _context.ProductModelSellFactors.Include(p => p.ProductModel)
				.Where(p => p.ProductModel.ID == request.ProductModelId).ToList();*/





			return new ResultDto<ResultGetAllProductModelForSelFactorDto>()
			{
				IsSuccess = true,
				Message = "true",
				Data = new ResultGetAllProductModelForSelFactorDto()
				{
					IsExistProduct = true,
					ProductModelId = request.ProductModelId
				}
			};
		}
	}
}
