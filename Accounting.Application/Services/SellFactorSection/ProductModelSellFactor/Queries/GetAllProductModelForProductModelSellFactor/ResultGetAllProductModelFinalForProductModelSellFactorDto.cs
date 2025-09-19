using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelForProductModelSellFactor
{
    public class ResultGetAllProductModelFinalForProductModelSellFactorDto
    {
        public string ProductName { get; set; }
        public string ProductModelName { get; set; }
        public DateTime? ProductDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public List<PropertySubPropertyForGetAllPMSFDto> lstPropertyForGetAllPMSF { get; set; }
        public List<test> testss { get; set; }
    }
}
