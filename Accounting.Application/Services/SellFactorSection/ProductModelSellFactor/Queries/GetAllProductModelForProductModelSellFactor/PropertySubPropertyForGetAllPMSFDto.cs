using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelForProductModelSellFactor
{
    public class PropertySubPropertyForGetAllPMSFDto
    {
        public Guid PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public string? SubPropertyName { get; set; }
    }
}
