using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelForProductModelSellFactor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelForProductModelSellFactor
{
    public class GetAllProductModelForProductModelSellFactorService: IGetAllProductModelForProductModelSellFactorService
    {
        private IDataBaseContext _context;

        public GetAllProductModelForProductModelSellFactorService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<List<ResultGetAllProductModelFinalForProductModelSellFactorDto>> GetAllProductModelForProductModelSellFactor(RequestGetAllProductModelForProductModelSellFactorDto request)
        {
            var result = _context.ProductModelStocks
                .Include(p => p.ProductModel)
                .Include(p => p.ProductModelStockPropertySubProperties)
                .ThenInclude(p=>p.PropertySubProperty)
                .ThenInclude(p=>p.Property)
                .Include(p => p.ProductModelStockPropertySubProperties)
                .ThenInclude(p => p.PropertySubProperty)
                .ThenInclude(p => p.SubProperty)
                .Where(p => p.ProductModel.Product.Category.ID == request.CategoryId)
                .Select(item => new ResultGetAllProductModelFinalForProductModelSellFactorDto()
                {
                    ProductName = item.ProductModel.Product.Name,
                    ProductModelName = item.ProductModel.Name,
                    ProductDate = item.ProductDate,
                    ExpireDate = item.ExpireDate,
                    lstPropertyForGetAllPMSF = item.ProductModelStockPropertySubProperties.Select(item1=>new PropertySubPropertyForGetAllPMSFDto()
                    {
                        PropertyId = item1.PropertySubProperty.PropertyId,
                        PropertyName = item1.PropertySubProperty.Property.Name,
                        SubPropertyName = item1.PropertySubProperty.SubProperty.Name
                    }).ToList()
                    
                }).ToList();
            
            

            foreach (var item in result)
            {
                List<test> tests = new List<test>();
                test test = new test();
                foreach (var item1 in item.lstPropertyForGetAllPMSF)
                {
                    if (!tests.Any(x=>x.PropertyId == item1.PropertyId))
                    {
                        string subPropertyName = "";
                        foreach (var item2 in item.lstPropertyForGetAllPMSF)
                        {
                            if (item1.PropertyId == item2.PropertyId)
                            {

                            } 
                        }
                        test.PropertyId = item1.PropertyId;
                        test.PropertyName = item1.PropertyName;
                        test.SubPropertyName = item1.SubPropertyName;
                        tests.Add(test);
                    }
                    
                }

                
            }
            return new ResultDto<List<ResultGetAllProductModelFinalForProductModelSellFactorDto>>()
            {
                IsSuccess = true,
                Message = "yyy",
                Data = result   
            };
        }
    }

    public class test
    {
        public Guid PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public string? SubPropertyName { get; set; }
    }
}
